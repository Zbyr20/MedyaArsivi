using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public class Etiket
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;

        public ICollection<MedyaEtiket> Medyalar { get; set; } = new List<MedyaEtiket>();
    }
}
