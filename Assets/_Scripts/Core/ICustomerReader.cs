namespace WarungMadura.Core
{
    /// <summary>
    /// Data kontinu pembeli (dibaca tiap frame), untuk yang tidak cocok lewat event.
    /// Ada di Core supaya FX/Audio bisa membacanya tanpa mereferensikan Gameplay.
    /// </summary>
    public interface ICustomerReader
    {
        CustomerData Current { get; }   // null jika tidak ada pembeli
        float Patience01 { get; }       // 1 = penuh, 0 = pergi
    }
}
