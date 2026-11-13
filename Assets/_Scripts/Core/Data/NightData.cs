using UnityEngine;

namespace WarungMadura.Core
{
    [CreateAssetMenu(fileName = "NGT_", menuName = "Warung Madura/Night")]
    public class NightData : ScriptableObject
    {
        public int NightNumber;
        public CustomerData[] Customers;           // urutan tetap
        public int DepositTarget;
    }
}
