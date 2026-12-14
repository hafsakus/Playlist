using System;
using Playlist.interfaces;

namespace Playlist.Models
{
    public abstract class SesIcerigi : Oynatilabilir, Indirilebilir
    {
        private static int _sayac = 1;
        private int _id;
        private string _baslik;
        private string _sanatci;
        private int _sureSaniye;
        private int _dinlenmeSayisi;

        public int Id { get { return _id; } }

        public string Baslik
        {
            get { return _baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("İçerik başlığı boş bırakılamaz.");
                _baslik = value.Trim();
            }
        }

        public string Sanatci
        {
            get { return _sanatci; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Sanatçı / Üretici adı boş bırakılamaz.");
                _sanatci = value.Trim();
            }
        }

        public int SureSaniye
        {
            get { return _sureSaniye; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Süre 0 saniyeden büyük olmalıdır.");
                _sureSaniye = value;
            }
        }

        public int DinlenmeSayisi
        {
            get { return _dinlenmeSayisi; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Dinlenme sayısı negatif olamaz.");
                _dinlenmeSayisi = value;
            }
        }

        public string SureFormatli
        {
            get
            {
                TimeSpan ts = TimeSpan.FromSeconds(_sureSaniye);
                return ts.TotalHours >= 1 ? ts.ToString(@"hh\:mm\:ss") : ts.ToString(@"mm\:ss");
            }
        }

        public double TelifGeliri { get { return Math.Round(TelifGeliriHesapla(), 2); } }
        public double CevrimdisiBoyutMB { get { return CevrimdisiBoyutMBHesapla(); } }

        public abstract string TurAdi { get; }

        protected SesIcerigi(string baslik, string sanatci, int sureSaniye, int dinlenmeSayisi = 0)
        {
            _id = _sayac++;
            Baslik = baslik;
            Sanatci = sanatci;
            SureSaniye = sureSaniye;
            DinlenmeSayisi = dinlenmeSayisi;
        }

        public abstract double TelifGeliriHesapla();
        public abstract double CevrimdisiBoyutMBHesapla();

        public virtual bool IndirilebilirMi(bool premiumUyelik)
        {
            return premiumUyelik;
        }

        public virtual string Oynat()
        {
            DinlenmeSayisi++;
            return $"▶ Çalınıyor [{TurAdi}]: {Sanatci} - {Baslik} ({SureFormatli})";
        }

        public string Duraklat()
        {
            return $"⏸ Duraklatıldı: {Sanatci} - {Baslik}";
        }

        public virtual string OzetBilgiGetir()
        {
            return $"[{TurAdi}] {Baslik} - {Sanatci}\nSüre: {SureFormatli} | Dinlenme: {DinlenmeSayisi}\nTelif Geliri: {TelifGeliri:N2} ₺ | Çevrimdışı Boyut: {CevrimdisiBoyutMB:N2} MB";
        }

        public override string ToString()
        {
            return $"{Baslik} - {Sanatci} ({TurAdi} • {SureFormatli})";
        }
    }
}