using UnityEngine;
using WarungMadura.Core;

namespace WarungMadura.FX
{
    /// <summary>
    /// Alat tes sandbox: memanggil GameEvents.RaiseXxx() dengan data dummy supaya efek dan audio
    /// bisa diuji tanpa gameplay. Hanya untuk _Sandbox_TechArt, jangan dipasang di Main.unity.
    /// Pakai saat Play Mode: pendengar baru subscribe di OnEnable.
    /// </summary>
    public class FxTestRaiser : MonoBehaviour
    {
        [Header("Data dummy (kosong = dibuat otomatis)")]
        [SerializeField] private CustomerData _customer;
        [SerializeField] private CutsceneData _cutscene;
        [SerializeField, Range(1, 3)] private int _night = 1;
        [SerializeField] private int _money = 50000;
        [SerializeField] private int _depositTarget = 150000;
        [SerializeField] private EndingId _ending = EndingId.WarungBerkah;

        [Header("Tampilan")]
        [SerializeField] private bool _showButtons = true;
        [SerializeField] private bool _log = true;

        private CustomerData Customer
        {
            get
            {
                if (_customer == null)
                {
                    _customer = ScriptableObject.CreateInstance<CustomerData>();
                    _customer.name = "DUMMY_Customer";
                    _customer.Id = "DUMMY";
                    _customer.RequestText = "Rokok sebungkus, Mas.";
                    _customer.Price = 25000;
                }
                return _customer;
            }
        }

        private CutsceneData Cutscene
        {
            get
            {
                if (_cutscene == null)
                {
                    _cutscene = ScriptableObject.CreateInstance<CutsceneData>();
                    _cutscene.name = "DUMMY_Cutscene";
                    _cutscene.Caption = "(cutscene dummy)";
                    _cutscene.Duration = 3f;
                    _cutscene.IsBad = true;
                }
                return _cutscene;
            }
        }

        // ---------- Tombol (klik kanan komponen di Inspector, atau tombol di layar saat Play) ----------
        [ContextMenu("Night Started")] public void NightStarted() { Log("NightStarted " + _night); GameEvents.RaiseNightStarted(_night); }
        [ContextMenu("Customer Arrived")] public void Arrived() { Log("CustomerArrived"); GameEvents.RaiseCustomerArrived(Customer); }
        [ContextMenu("Inspect KTP")] public void InspectKtp() { Log("Inspected KTP"); GameEvents.RaiseCustomerInspected(Customer, InspectTool.KTP); }
        [ContextMenu("Inspect Phone")] public void InspectPhone() { Log("Inspected Phone"); GameEvents.RaiseCustomerInspected(Customer, InspectTool.Phone); }
        [ContextMenu("Phone App Opened")] public void AppOpened()
        {
            var app = Customer != null && Customer.PhoneApps != null && Customer.PhoneApps.Length > 0
                ? Customer.PhoneApps[0] : new PhoneApp { Label = "TEST" };
            Log("PhoneAppOpened " + app.Label);
            GameEvents.RaisePhoneAppOpened(Customer, app);
        }
        [ContextMenu("Serve")] public void Serve() { Log("Decision Serve"); GameEvents.RaiseDecisionMade(Customer, Decision.Serve); }
        [ContextMenu("Refuse")] public void Refuse() { Log("Decision Refuse"); GameEvents.RaiseDecisionMade(Customer, Decision.Refuse); }
        [ContextMenu("Left Impatient")] public void LeftImpatient() { Log("LeftImpatient"); GameEvents.RaiseCustomerLeftImpatient(Customer); }
        [ContextMenu("Money Changed")] public void MoneyChanged() { Log("MoneyChanged " + _money); GameEvents.RaiseMoneyChanged(_money); }
        [ContextMenu("Shift Ended")] public void ShiftEnded() { Log("ShiftEnded"); GameEvents.RaiseShiftEnded(); }
        [ContextMenu("Deposit OK")] public void DepositOk() { Log("Deposit OK"); GameEvents.RaiseDepositResolved(_depositTarget, _depositTarget, true); }
        [ContextMenu("Deposit Fail")] public void DepositFail() { Log("Deposit Fail"); GameEvents.RaiseDepositResolved(_money, _depositTarget, false); }
        [ContextMenu("Cutscene Started")] public void CutStarted() { Log("CutsceneStarted"); GameEvents.RaiseCutsceneStarted(Cutscene); }
        [ContextMenu("Cutscene Ended")] public void CutEnded() { Log("CutsceneEnded"); GameEvents.RaiseCutsceneEnded(Cutscene); }
        [ContextMenu("Game Ended")] public void GameEnded() { Log("GameEnded " + _ending); GameEvents.RaiseGameEnded(_ending); }

        private void Log(string msg)
        {
            if (_log) Debug.Log("[FxTestRaiser] " + msg, this);
        }

        private void OnGUI()
        {
            if (!_showButtons) return;
            GUILayout.BeginArea(new Rect(10, 10, 170, Screen.height - 20), GUI.skin.box);
            if (GUILayout.Button("Night Started")) NightStarted();
            if (GUILayout.Button("Customer Arrived")) Arrived();
            if (GUILayout.Button("Inspect KTP")) InspectKtp();
            if (GUILayout.Button("Inspect Phone")) InspectPhone();
            if (GUILayout.Button("Phone App Opened")) AppOpened();
            if (GUILayout.Button("Serve")) Serve();
            if (GUILayout.Button("Refuse")) Refuse();
            if (GUILayout.Button("Left Impatient")) LeftImpatient();
            if (GUILayout.Button("Money Changed")) MoneyChanged();
            if (GUILayout.Button("Shift Ended")) ShiftEnded();
            if (GUILayout.Button("Deposit OK")) DepositOk();
            if (GUILayout.Button("Deposit Fail")) DepositFail();
            if (GUILayout.Button("Cutscene Started")) CutStarted();
            if (GUILayout.Button("Cutscene Ended")) CutEnded();
            if (GUILayout.Button("Game Ended")) GameEnded();
            GUILayout.EndArea();
        }
    }
}