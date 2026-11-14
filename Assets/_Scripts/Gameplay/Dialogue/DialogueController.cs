using System.Collections.Generic;
using WarungMadura.Core;

namespace WarungMadura.Gameplay.Dialogue
{
    /// <summary>
    /// Tanya-jawab dengan satu pembeli. Simpul [0] adalah akar (pilihan awal). Memilih balasan
    /// membawa ke simpul jawaban; simpul tanpa pilihan = ujung cabang, percakapan kembali ke akar.
    /// Pilihan ber-syarat baru muncul setelah pemain menemukan sesuatu (KTP, HP, aplikasi mencurigakan).
    /// </summary>
    public sealed class DialogueController
    {
        private readonly HashSet<DialogueCondition> _met = new();
        private readonly List<DialogueChoice> _choices = new();
        private DialogueNode[] _nodes;
        private DialogueNode _node;

        /// <summary>Pilihan yang boleh diklik saat ini. Kosong jika pembeli tanpa dialog.</summary>
        public IReadOnlyList<DialogueChoice> Choices => _choices;

        /// <summary>Mulai untuk pembeli baru; null = tidak ada pembeli.</summary>
        public void Start(CustomerData c)
        {
            _nodes = c != null ? c.Dialogue : null;
            _met.Clear();
            _node = Root;
            Refresh();
        }

        public void Meet(DialogueCondition condition)
        {
            _met.Add(condition);
            Refresh();
        }

        /// <summary>Mengembalikan simpul jawaban pembeli, atau null jika pilihan tidak sah.</summary>
        public DialogueNode Choose(DialogueChoice choice)
        {
            if (choice == null || !_choices.Contains(choice)) return null;
            var answer = Find(choice.NextNodeId);
            if (answer == null) return null;
            _node = answer;
            Refresh();
            return answer;
        }

        private DialogueNode Root => _nodes != null && _nodes.Length > 0 ? _nodes[0] : null;

        private DialogueNode Find(string id)
        {
            if (_nodes == null || string.IsNullOrEmpty(id)) return null;
            foreach (var n in _nodes)
                if (n != null && n.Id == id) return n;
            return null;
        }

        private void Refresh()
        {
            Collect(_node);
            // Ujung cabang, atau semua pilihannya masih terkunci: kembali ke akar supaya pemain
            // tidak terjebak tanpa pilihan.
            if (_choices.Count == 0 && _node != Root)
            {
                _node = Root;
                Collect(_node);
            }
        }

        private void Collect(DialogueNode node)
        {
            _choices.Clear();
            if (node == null || node.Choices == null) return;
            foreach (var ch in node.Choices)
                if (ch != null && (ch.Requires == DialogueCondition.None || _met.Contains(ch.Requires)))
                    _choices.Add(ch);
        }
    }
}
