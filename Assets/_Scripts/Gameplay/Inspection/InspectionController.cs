using System.Collections.Generic;
using WarungMadura.Core;
using WarungMadura.Gameplay.Customers;

namespace WarungMadura.Gameplay.Inspection
{
    /// <summary>
    /// Tiap alat hanya sekali per pembeli: kartu tetap di meja, jadi periksa ulang tidak berguna.
    /// HP hanya untuk permintaan top-up (= PhoneScreen terisi). Pembeli tanpa KTP tetap bisa
    /// ditanya; biaya kesabaran tetap jalan dan UI yang menampilkan jawaban "nggak bawa".
    /// </summary>
    public sealed class InspectionController
    {
        private readonly HashSet<InspectTool> _used = new();

        public void Reset() => _used.Clear();

        public bool Used(InspectTool t) => _used.Contains(t);

        public bool CanInspect(CustomerData c, InspectTool t) =>
            c != null && !_used.Contains(t) && (t != InspectTool.Phone || c.PhoneScreen != null);

        public bool TryInspect(CustomerData c, InspectTool t, PatienceTimer patience, float cost)
        {
            if (!CanInspect(c, t)) return false;
            _used.Add(t);
            patience.Spend(cost);
            return true;
        }
    }
}
