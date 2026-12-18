using System;
using System.Collections.Generic;
using System.Text;

namespace Arsiv.Entities
{
    public abstract class MedyaOgesi
    {
        private string _baslik = string.Empty;

        public int Id { get; set; }

        public string Baslik
        {
            get => _baslik;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Başlık boş olamaz");
                _baslik = value.Trim();
            }
        }

        public string DosyaYolu { get; set; } = string.Empty;
        public long Boyut { get; set; }
        public DateTime EklenmeTarihi { get; set; } = DateTime.Now;
        public string? Aciklama { get; set; }
        
        public int? KoleksiyonId { get; set; }
        public Koleksiyon? Koleksiyon { get; set; }
        public ICollection<MedyaEtiket> Etiketler { get; set; } = new List<MedyaEtiket>();
        // Her alt sınıf kendi türünü söyler (Fotoğraf, Video...)
        public abstract MedyaTuru Tur{ get; }
        // abstract: gövdesi yok, alt sınıf yazmak zorunda
        public abstract string BilgiOzeti();

        //virtual: gövdesi var, alt sınıf isterse değiştirir
        public virtual string BoyutMetni()
        {
            if (Boyut >= 1024 * 1024) return $"{Boyut /( 1024.0 * 1024.0):F1} MB";
            if (Boyut >= 1024) return $"{Boyut / 1024.0:F1)} KB";
            return $"{Boyut} B";
        }
    }
}
