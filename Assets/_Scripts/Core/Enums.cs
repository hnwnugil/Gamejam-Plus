namespace WarungMadura.Core
{
    // Urutan nilai tersimpan di .asset sebagai angka: hanya tambah di akhir, jangan sisipkan.
    public enum Decision { Serve, Refuse }
    public enum InspectTool { KTP, Phone }
    public enum EndingId { WarungBerkah, LarisTapiRusak, DipecatJuragan }
    public enum UniformType { None, SD, SMP, SMA }

    // Syarat sebuah pilihan dialog muncul: pemain harus menemukan sesuatu dulu.
    public enum DialogueCondition { None, KtpInspected, PhoneInspected, SuspiciousAppOpened }

    // Pilihan dialog yang sekaligus memeriksa ("Boleh lihat KTP-nya?"). Sama dengan menekan tombol alat.
    public enum DialogueInspect { None, KTP, Phone }
}
