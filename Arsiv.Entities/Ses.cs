using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public class Ses : MedyaOgesi
    {
        public TimeSpan Sure { get; set; }
        public override MedyaTuru Tur => MedyaTuru.Ses;

        public override string BilgiOzeti()
            => $"Ses: {Baslik} ({Sure:mm\\:ss}, {BoyutMetni()})";

    }
}
