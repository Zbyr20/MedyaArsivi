using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public class Belge : MedyaOgesi
    {
        public int SayfaSayisi { get; set;  }
        public override MedyaTuru Tur => MedyaTuru.Belge;
        public override string BilgiOzeti() => $"Belge: {Baslik} ({SayfaSayisi} sayfa, {BoyutMetni()})";
        
        
    }
}
