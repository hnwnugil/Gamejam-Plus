using WarungMadura.Core;
using WarungMadura.Gameplay.Flow;

namespace WarungMadura.Gameplay.Rules
{
    public static class EndingResolver
    {
        // Dicek setelah setoran, sebelum cutscene: dipecat mengalahkan ending akhir.
        public static bool IsFired(GameState s, GameConfig c) =>
            s.DepositFailures >= c.MaxDepositFailures;

        public static EndingId Final(GameState s, GameConfig c) =>
            s.BadCutsceneCount <= c.BadCutsceneThreshold ? EndingId.WarungBerkah : EndingId.LarisTapiRusak;
    }
}
