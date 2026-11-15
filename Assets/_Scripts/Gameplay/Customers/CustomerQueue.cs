using System.Collections.Generic;
using WarungMadura.Core;

namespace WarungMadura.Gameplay.Customers
{
    /// <summary>
    /// Mengambil pembeli berurutan. Flag dicek saat giliran pembeli itu tiba, jadi flag yang
    /// didapat di malam yang sama sudah berlaku. Pembeli yang dilewati tidak kembali.
    /// </summary>
    public sealed class CustomerQueue
    {
        private readonly CustomerData[] _list;
        private int _index;

        public CustomerQueue(CustomerData[] list) => _list = list ?? new CustomerData[0];

        public CustomerData Next(ICollection<string> flags)
        {
            while (_index < _list.Length)
            {
                var c = _list[_index++];
                if (c != null && HasAll(flags, c.RequiredFlags) && !HasAny(flags, c.ForbiddenFlags)) return c;
            }
            return null;
        }

        private static bool HasAny(ICollection<string> flags, string[] forbidden)
        {
            if (forbidden == null) return false;
            foreach (var f in forbidden)
                if (!string.IsNullOrEmpty(f) && flags.Contains(f)) return true;
            return false;
        }

        private static bool HasAll(ICollection<string> flags, string[] required)
        {
            if (required == null) return true;
            foreach (var f in required)
                if (!string.IsNullOrEmpty(f) && !flags.Contains(f)) return false;
            return true;
        }
    }
}
