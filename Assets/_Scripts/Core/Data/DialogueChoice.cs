using System;
using UnityEngine;

namespace WarungMadura.Core
{
    [Serializable]
    public class DialogueChoice
    {
        [TextArea(1, 3)] public string PlayerLine;
        public string NextNodeId;                  // Id simpul jawaban pembeli
        public DialogueCondition Requires;         // muncul hanya setelah pemain menemukan sesuatu
        public DialogueInspect Inspects;           // memilihnya sekaligus meminta KTP / HP
    }
}
