using System.Collections.Generic;
using WarungMadura.Core;

namespace WarungMadura.Gameplay.Flow
{
    /// <summary>Data satu sesi main. Dibuat baru tiap scene Main dimuat, jadi restart = reload scene.</summary>
    public sealed class GameState
    {
        public int NightIndex;                                      // 0-based; nomor malam = NightIndex + 1
        public int Money;                                           // uang malam ini
        public readonly HashSet<string> Flags = new();
        public readonly List<CutsceneData> PendingCutscenes = new();
        public int BadCutsceneCount;
        public int DepositFailures;
    }
}
