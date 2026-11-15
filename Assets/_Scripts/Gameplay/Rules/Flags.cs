namespace WarungMadura.Gameplay.Rules
{
    /// <summary>
    /// Daftar flag yang boleh dipakai di CustomerData. Nama const PascalCase, nilai snake_case.
    /// JANGAN ganti nilai string setelah dipakai di .asset: asset menyimpan string-nya, bukan nama const.
    /// </summary>
    public static class Flags
    {
        public const string SoldCigaretteToKid = "sold_cigarette_to_kid";   // hanya dipakai data sandbox

        // Naskah dialog (Dialogue.md)
        public const string OjolDitolak = "ojol_ditolak";
        public const string IbuDihutangi = "ibu_dihutangi";
        public const string IbuDitolak = "ibu_ditolak";
        public const string RokokAnakSd = "rokok_anak_sd";
        public const string TopupJudol = "topup_judol";
        public const string JudolDitolak = "judol_ditolak";
        public const string RokokRemaja = "rokok_remaja";
        public const string TopupMahasiswa = "topup_mahasiswa";
        public const string MahasiswaDitolak = "mahasiswa_ditolak";
    }
}
