using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.Gameplay.Rules
{
    /// <summary>
    /// Efek Layani/Tolak. Sengaja tidak membaca CorrectDecision: pemain hanya dinilai lewat
    /// cutscene (IsBad) di akhir shift, bukan saat memutuskan.
    /// </summary>
    public static class DecisionResolver
    {
        public static void Apply(GameState s, CustomerData c, Decision d)
        {
            bool serve = d == Decision.Serve;
            if (serve) s.Money += c.Price;

            var flags = serve ? c.FlagsOnServe : c.FlagsOnRefuse;
            if (flags != null)
                foreach (var f in flags)
                    if (!string.IsNullOrEmpty(f)) s.Flags.Add(f);

            var cut = serve ? c.CutsceneOnServe : c.CutsceneOnRefuse;
            if (cut != null) s.PendingCutscenes.Add(cut);
        }
    }
}
