using System;

namespace Playlist.Models
{
    public class PodcastBolumu : SesIcerigi
    {
        private string _programAdi;
        private int _bolumNo;
        private bool _sponsorluMu;

        public string ProgramAdi
        {
            get { return _programAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podcast program adı boş olamaz.");
                _programAdi = value.Trim();
            }
        }

        public int BolumNo
        {
            get { return _bolumNo; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Bölüm numarası 1 veya daha büyük olmalıdır.");
                _bolumNo = value;
            }
        }

        public bool SponsorluMu
        {
            get { return _sponsorluMu; }
            set { _sponsorluMu = value; }
        }

        public override string TurAdi { get { return "Podcast"; } }

        public PodcastBolumu(string baslik, string yayinci, int sureSaniye, string programAdi, int bolumNo, bool sponsorluMu, int dinlenmeSayisi = 0)
            : base(baslik, yayinci, sureSaniye, dinlenmeSayisi)
        {
            ProgramAdi = programAdi;
            BolumNo = bolumNo;
            SponsorluMu = sponsorluMu;
        }

        public override double TelifGeliriHesapla()
        {
            return (DinlenmeSayisi * 0.03) + (SponsorluMu ? 150.0 : 0.0);
        }

        public override double CevrimdisiBoyutMBHesapla()
        {
            return Math.Round((SureSaniye / 60.0) * 0.9, 2);
        }

        public override bool IndirilebilirMi(bool premiumUyelik)
        {
            return true;
        }

        public override string Oynat()
        {
            string sponsorNotu = SponsorluMu ? " [Sponsorlu]" : "";
            return base.Oynat() + $" • {ProgramAdi} #{BolumNo}{sponsorNotu}";
        }

        public override string OzetBilgiGetir()
        {
            return base.OzetBilgiGetir() + $"\nProgram: {ProgramAdi} (#{BolumNo}) | Sponsorlu: {(SponsorluMu ? "Evet" : "Hayır")}";
        }
    }
}