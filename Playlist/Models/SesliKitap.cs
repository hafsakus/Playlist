using System;

namespace Playlist.Models
{
    public class SesliKitap : SesIcerigi
    {
        private string _seslendiren;
        private int _bolumSayisi;

        public string Seslendiren
        {
            get { return _seslendiren; }
            set { _seslendiren = string.IsNullOrWhiteSpace(value) ? Sanatci : value.Trim(); }
        }

        public int BolumSayisi
        {
            get { return _bolumSayisi; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Bölüm sayısı en az 1 olmalıdır.");
                _bolumSayisi = value;
            }
        }

        public override string TurAdi { get { return "Sesli Kitap"; } }

        public SesliKitap(string kitapAdi, string yazar, int sureSaniye, string seslendiren, int bolumSayisi, int dinlenmeSayisi = 0)
            : base(kitapAdi, yazar, sureSaniye, dinlenmeSayisi)
        {
            Seslendiren = seslendiren;
            BolumSayisi = bolumSayisi;
        }

        public override double TelifGeliriHesapla()
        {
            return Math.Round((SureSaniye / 60.0) * 0.50 + (DinlenmeSayisi * 0.06), 2);
        }

        public override double CevrimdisiBoyutMBHesapla()
        {
            return Math.Round((SureSaniye / 60.0) * 1.1, 2);
        }

        public override string OzetBilgiGetir()
        {
            return base.OzetBilgiGetir() + $"\nSeslendiren: {Seslendiren} | Bölüm Sayısı: {BolumSayisi}";
        }
    }
}