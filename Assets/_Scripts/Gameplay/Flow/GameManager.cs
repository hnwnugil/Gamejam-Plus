using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WarungMadura.Core;
using WarungMadura.Gameplay.Customers;
using WarungMadura.Gameplay.Cutscenes;
using WarungMadura.Gameplay.Dialogue;
using WarungMadura.Gameplay.Inspection;
using WarungMadura.Gameplay.Rules;

namespace WarungMadura.Gameplay.Flow
{
    /// <summary>
    /// State machine game (AGENTS §6.1). Satu-satunya pemanggil RaiseXxx() untuk alur.
    /// Semua API publik dijaga state, jadi klik ganda / klik di state yang salah diabaikan.
    /// </summary>
    public class GameManager : MonoBehaviour, ICustomerReader
    {
        private enum State { Menu, NightStart, Customer, ShiftEnd, Deposit, Cutscenes, Ending }

        [SerializeField] private GameConfig _config;
        [SerializeField] private NightData[] _nights;          // urutan = malam 1..n
        [SerializeField] private CutscenePlayer _cutscenePlayer;
        [Tooltip("Kesabaran pembeli baru berkurang setelah ReleasePatience() dipanggil (mis. oleh animasi " +
                 "pembeli saat ia terlihat), paling lama sekian detik. 0 = langsung berkurang seperti biasa.")]
        [SerializeField] private float _patienceHoldMax = 0f;

        private readonly GameState _state = new();
        private readonly PatienceTimer _patience = new();
        private readonly InspectionController _inspection = new();
        private readonly DialogueController _dialogue = new();
        private CustomerQueue _queue;
        private State _current = State.Menu;
        private float _patienceHoldUntil;   // Time.time; selama belum lewat, kesabaran tidak berkurang

        public CustomerData Current { get; private set; }
        public float Patience01 => Current != null ? _patience.Value01 : 0f;
        public IReadOnlyList<DialogueChoice> Choices => _dialogue.Choices;   // pilihan tanya-jawab saat ini

        private void Awake()
        {
            if (_config == null || _nights == null || _nights.Length == 0 || _cutscenePlayer == null)
            {
                Debug.LogError("GameManager: Config, Nights, atau CutscenePlayer belum diisi.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            if (enabled) Enter(State.NightStart);
        }

        private void Update()
        {
            if (_current != State.Customer || Current == null) return;

            // Dicek sebelum Tick: jika pemeriksaan menghabiskan kesabaran, pembeli pergi di frame
            // berikutnya, jadi urutan event selalu CustomerInspected → CustomerLeftImpatient.
            if (_patience.IsEmpty)
            {
                var c = ReleaseCustomer();
                GameEvents.RaiseCustomerLeftImpatient(c);
                return;
            }
            if (Time.time < _patienceHoldUntil) return;   // pembeli belum terlihat
            _patience.Tick(Time.deltaTime);
        }

        /// <summary>Mulai mengurangi kesabaran pembeli sekarang (dipanggil saat pembeli sudah terlihat).</summary>
        public void ReleasePatience() => _patienceHoldUntil = 0f;

        // ---------- API untuk UI ----------

        public void Inspect(InspectTool tool)
        {
            if (_current != State.Customer || Current == null) return;
            if (!_inspection.TryInspect(Current, tool, _patience, _config.InspectPatienceCost)) return;
            _dialogue.Meet(tool == InspectTool.KTP ? DialogueCondition.KtpInspected : DialogueCondition.PhoneInspected);
            GameEvents.RaiseCustomerInspected(Current, tool);
        }

        public void Ask(DialogueChoice choice)
        {
            if (_current != State.Customer || Current == null) return;
            var answer = _dialogue.Choose(choice);
            if (answer == null) return;
            _patience.Spend(_config.AskPatienceCost);
            GameEvents.RaiseCustomerAnswered(Current, answer);
            // Setelah jawaban, supaya urutannya: pembeli menjawab → kartu muncul.
            if (choice.Inspects != DialogueInspect.None)
                Inspect(choice.Inspects == DialogueInspect.KTP ? InspectTool.KTP : InspectTool.Phone);
        }

        public void OpenPhoneApp(PhoneApp app)
        {
            if (_current != State.Customer || Current == null) return;
            // HP harus sudah diminta dulu, dan aplikasinya memang milik pembeli ini.
            if (!_inspection.Used(InspectTool.Phone) || Current.PhoneApps == null) return;
            if (app == null || Array.IndexOf(Current.PhoneApps, app) < 0) return;
            if (app.IsSuspicious) _dialogue.Meet(DialogueCondition.SuspiciousAppOpened);
            GameEvents.RaisePhoneAppOpened(Current, app);
        }

        public void Serve() => Decide(Decision.Serve);
        public void Refuse() => Decide(Decision.Refuse);

        public void ContinueFromDeposit()
        {
            if (_current != State.Deposit) return;
            if (EndingResolver.IsFired(_state, _config)) EndGame(EndingId.DipecatJuragan);
            else Enter(State.Cutscenes);
        }

        // ---------- Alur ----------

        private void Enter(State next)
        {
            _current = next;
            switch (next)
            {
                case State.NightStart:
                    _state.Money = 0;   // setoran diambil juragan tiap malam
                    _queue = new CustomerQueue(_nights[_state.NightIndex].Customers);
                    GameEvents.RaiseNightStarted(_state.NightIndex + 1);
                    GameEvents.RaiseMoneyChanged(0);
                    StartCoroutine(After(_config.NightIntroSeconds, () => Enter(State.Customer)));
                    break;

                case State.Customer:
                    NextCustomer();
                    break;

                case State.ShiftEnd:
                    GameEvents.RaiseShiftEnded();
                    Enter(State.Deposit);
                    break;

                case State.Deposit:
                    int target = _nights[_state.NightIndex].DepositTarget;
                    bool ok = _state.Money >= target;
                    if (!ok) _state.DepositFailures++;
                    GameEvents.RaiseDepositResolved(_state.Money, target, ok);
                    break;   // menunggu ContinueFromDeposit()

                case State.Cutscenes:
                    // Dihitung di sini, bukan dari callback player: semua yang antre pasti diputar,
                    // jadi bug tampilan tidak bisa mengubah ending.
                    _state.BadCutsceneCount += _state.PendingCutscenes.Count(c => c.IsBad);
                    if (_state.PendingCutscenes.Count == 0) OnCutscenesDone();
                    else _cutscenePlayer.Play(_state.PendingCutscenes, OnCutscenesDone);
                    break;
            }
        }

        private void NextCustomer()
        {
            var c = _queue.Next(_state.Flags);
            if (c == null)
            {
                Enter(State.ShiftEnd);
                return;
            }
            Current = c;
            _patience.Start(c.HasPatienceTimer ? _config.PatienceSeconds : 0f);   // 0 = sabar tanpa batas
            _patienceHoldUntil = Time.time + Mathf.Max(0f, _patienceHoldMax);
            _inspection.Reset();
            _dialogue.Start(c);
            GameEvents.RaiseCustomerArrived(c);
        }

        private void Decide(Decision d)
        {
            if (_current != State.Customer || Current == null) return;
            var c = ReleaseCustomer();
            DecisionResolver.Apply(_state, c, d);
            GameEvents.RaiseDecisionMade(c, d);
            if (d == Decision.Serve) GameEvents.RaiseMoneyChanged(_state.Money);
        }

        // Current dikosongkan SEBELUM event dikirim, supaya pendengar yang memanggil Serve()/Refuse()
        // lagi (atau klik ganda) tidak memproses pembeli yang sama dua kali.
        private CustomerData ReleaseCustomer()
        {
            var c = Current;
            Current = null;
            _dialogue.Start(null);
            StartCoroutine(After(_config.CustomerGapSeconds, NextCustomer));
            return c;
        }

        private void OnCutscenesDone()
        {
            _state.PendingCutscenes.Clear();
            if (_state.NightIndex >= _nights.Length - 1)
            {
                EndGame(EndingResolver.Final(_state, _config));
                return;
            }
            _state.NightIndex++;
            Enter(State.NightStart);
        }

        private void EndGame(EndingId id)
        {
            _current = State.Ending;
            GameEvents.RaiseGameEnded(id);
        }

        // Selalu menunggu minimal satu frame, walau seconds <= 0: kalau langsung jalan, pembeli
        // berikutnya bisa datang SEBELUM DecisionMade/LeftImpatient pembeli sebelumnya terkirim.
        private static IEnumerator After(float seconds, Action then)
        {
            yield return seconds > 0f ? new WaitForSeconds(seconds) : null;
            then();
        }
    }
}
