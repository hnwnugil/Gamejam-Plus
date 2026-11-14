using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "NGT_", menuName = "Warung Madura/Night")]
    public class NightData : ScriptableObject
    {
        public int NightNumber;
        public string DateText;                    // tanggal "hari ini" di HUD, acuan menghitung umur dari KTP
        public CustomerData[] Customers;           // urutan tetap
        public int DepositTarget;
    }
}
