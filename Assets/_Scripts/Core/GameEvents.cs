using System;
using UnityEngine;

namespace WarungMadura.Core
{
    /// <summary>
    /// Kontrak event antara Gameplay (pengirim) dan UI/FX/Audio (pendengar).
    /// Nama dan signature event tidak boleh diubah; menambah event baru boleh (kabari Tech Art).
    /// Selalu panggil lewat RaiseXxx(), bukan ?.Invoke dari luar.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<int> NightStarted;                          // nomor malam (1–3)
        public static event Action<CustomerData> CustomerArrived;
        public static event Action<CustomerData, InspectTool> CustomerInspected;
        public static event Action<CustomerData, Decision> DecisionMade;
        public static event Action<CustomerData> CustomerLeftImpatient;
        public static event Action<int> MoneyChanged;                          // uang malam ini
        public static event Action ShiftEnded;
        public static event Action<int, int, bool> DepositResolved;            // uang, target, berhasil
        public static event Action<CutsceneData> CutsceneStarted;
        public static event Action<CutsceneData> CutsceneEnded;
        public static event Action<EndingId> GameEnded;
        public static event Action<CustomerData, DialogueNode> CustomerAnswered;   // pembeli menjawab pertanyaan
        public static event Action<CustomerData, PhoneApp> PhoneAppOpened;

        public static void RaiseNightStarted(int night) => NightStarted?.Invoke(night);
        public static void RaiseCustomerArrived(CustomerData c) => CustomerArrived?.Invoke(c);
        public static void RaiseCustomerInspected(CustomerData c, InspectTool tool) => CustomerInspected?.Invoke(c, tool);
        public static void RaiseDecisionMade(CustomerData c, Decision d) => DecisionMade?.Invoke(c, d);
        public static void RaiseCustomerLeftImpatient(CustomerData c) => CustomerLeftImpatient?.Invoke(c);
        public static void RaiseMoneyChanged(int money) => MoneyChanged?.Invoke(money);
        public static void RaiseShiftEnded() => ShiftEnded?.Invoke();
        public static void RaiseDepositResolved(int money, int target, bool success) => DepositResolved?.Invoke(money, target, success);
        public static void RaiseCutsceneStarted(CutsceneData c) => CutsceneStarted?.Invoke(c);
        public static void RaiseCutsceneEnded(CutsceneData c) => CutsceneEnded?.Invoke(c);
        public static void RaiseGameEnded(EndingId id) => GameEnded?.Invoke(id);
        public static void RaiseCustomerAnswered(CustomerData c, DialogueNode answer) => CustomerAnswered?.Invoke(c, answer);
        public static void RaisePhoneAppOpened(CustomerData c, PhoneApp app) => PhoneAppOpened?.Invoke(c, app);

        // Domain reload dimatikan (EnterPlayModeOptions), jadi field static tidak ter-reset
        // antar Play. Tanpa ini, pendengar dari sesi Play sebelumnya ikut terpanggil.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAll()
        {
            NightStarted = null;
            CustomerArrived = null;
            CustomerInspected = null;
            DecisionMade = null;
            CustomerLeftImpatient = null;
            MoneyChanged = null;
            ShiftEnded = null;
            DepositResolved = null;
            CutsceneStarted = null;
            CutsceneEnded = null;
            GameEnded = null;
            CustomerAnswered = null;
            PhoneAppOpened = null;
        }
    }
}
