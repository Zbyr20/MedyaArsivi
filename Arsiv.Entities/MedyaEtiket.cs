using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public class MedyaEtiket
    {
        public int MedyaId { get; set; }
        public MedyaOgesi Medya { get; set; } = null!;

        public int EtiketId { get; set; }
        public Etiket Etiket { get; set; } = null!;

        public bool YapayZekaMi { get; set; }
    }
}
