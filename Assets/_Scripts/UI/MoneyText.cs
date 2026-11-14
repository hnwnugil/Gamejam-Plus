using System.Globalization;

namespace WarungMadura.UI
{
    public static class MoneyText
    {
        // Pemisah ribuan titik tanpa CultureInfo("id-ID"): WebGL tidak menjamin data kultur ada.
        public static string Format(int money) =>
            money.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
    }
}
