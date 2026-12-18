using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public class Koleksiyon
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }

        public ICollection<MedyaOgesi> Medyalar { get; set; } = new List<MedyaOgesi>();
    }
}
