using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    internal class YapayZekaKaydi
    {
        public int Id { get; set; }
        public int MedyaId { get; set; }
        public MedyaOgesi Medya { get; set; } = null!;
        public string IstekTuru { get; set; } = string.Empty;
        public string Yanit { get; set; } = string.Empty;
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
