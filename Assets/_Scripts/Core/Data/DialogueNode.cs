using System;
using UnityEngine;

namespace WarungMadura.Core
{
    /// <summary>
    /// Satu simpul percakapan: ucapan pembeli + pilihan balasan pemain.
    /// Simpul pertama di CustomerData.Dialogue adalah akar (pilihan awal; ucapannya tidak dipakai,
    /// pembuka tetap RequestText). Simpul tanpa pilihan = ujung cabang, percakapan kembali ke akar.
    /// </summary>
    [Serializable]
    public class DialogueNode
    {
        public string Id;                          // unik dalam satu pembeli
        [TextArea] public string CustomerLine;
        public DialogueChoice[] Choices;
    }
}
