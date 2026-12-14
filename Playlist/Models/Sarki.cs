using System;

namespace Playlist.Models
{
    public class Sarki : SesIcerigi
    {
        private string _albumAdi;
        private string _muzikTuru;

        public string AlbumAdi
        {
            get { return _albumAdi; }
            set { _albumAdi = string.IsNullOrWhiteSpace(value) ? "Single" : value.Trim(); }
        }

        public string MuzikTuru
        {
            get { return _muzikTuru; }
            set { _muzikTuru = string.IsNullOrWhiteSpace(value) ? "Pop" : value.Trim(); }
        }

        public override string TurAdi { get { return "Şarkı"; } }

        public Sarki(string baslik, string sanatci, int sureSaniye, string albumAdi, string muzikTuru, int dinlenmeSayisi = 0)
            : base(baslik, sanatci, sureSaniye, dinlenmeSayisi)
        {
            AlbumAdi = albumAdi;
            MuzikTuru = muzikTuru;
        }

        public override double TelifGeliriHesapla()
        {
            double temel = DinlenmeSayisi * 0.04;
            return DinlenmeSayisi >= 1000 ? temel * 1.20 : temel;
        }

        public override double CevrimdisiBoyutMBHesapla()
        {
            return Math.Round((SureSaniye / 60.0) * 2.4, 2);
        }

        public override string OzetBilgiGetir()
        {
            return base.OzetBilgiGetir() + $"\nAlbüm: {AlbumAdi} | Tür: {MuzikTuru}";
        }
    }
}