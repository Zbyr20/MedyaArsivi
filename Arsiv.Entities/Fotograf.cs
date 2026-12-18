using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public class Fotograf : MedyaOgesi
    {
        public int Genislik { get; set; }
        public int Yukseklik { get; set; }
        public override MedyaTuru Tur => MedyaTuru.Fotograf;
        public override string BilgiOzeti() => $"Fotoğraf: {Baslik} ({Genislik}x{Yukseklik}, {BoyutMetni()})";
    }
}
