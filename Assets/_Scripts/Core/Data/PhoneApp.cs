using System;
using UnityEngine;

namespace WarungMadura.Core
{
    [Serializable]
    public class PhoneApp
    {
        public string Label;                       // boleh menyamar ("Kalkulator")
        public Sprite Icon;
        public Sprite Screen;                      // tampilan saat aplikasi dibuka
        [TextArea] public string ScreenText;       // teks di atas Screen (chat, saldo); boleh kosong
        public bool IsSuspicious;                  // membukanya memenuhi DialogueCondition.SuspiciousAppOpened
    }
}
