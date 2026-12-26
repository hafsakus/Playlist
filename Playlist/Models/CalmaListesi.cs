using System;
using System.Collections.Generic;
using System.Linq;

namespace Playlist.Models
{
    public class CalmaListesi
    {
        private string _ad;
        private List<SesIcerigi> _icerikler;

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Çalma listesi adı boş olamaz.");
                _ad = value.Trim();
            }
        }

        public IReadOnlyList<SesIcerigi> Icerikler
        {
            get { return _icerikler.AsReadOnly(); }
        }

        public CalmaListesi(string ad)
        {
            Ad = ad;
            _icerikler = new List<SesIcerigi>();
        }

        public void IcerikEkle(SesIcerigi icerik)
        {
            if (icerik == null)
                throw new ArgumentNullException(nameof(icerik));

            if (_icerikler.Any(x => x.Id == icerik.Id))
                throw new InvalidOperationException("Bu içerik zaten seçili çalma listesinde mevcut.");

            _icerikler.Add(icerik);
        }

        public void IcerikCikar(int icerikId)
        {
            SesIcerigi hedef = _icerikler.FirstOrDefault(x => x.Id == icerikId);
            if (hedef != null)
                _icerikler.Remove(hedef);
        }

        public string ToplamSureFormatli()
        {
            int toplamSaniye = _icerikler.Sum(x => x.SureSaniye);
            TimeSpan ts = TimeSpan.FromSeconds(toplamSaniye);
            return ts.TotalHours >= 1 ? ts.ToString(@"hh\:mm\:ss") : ts.ToString(@"mm\:ss");
        }

        public double ToplamCevrimdisiBoyutMB()
        {
            return Math.Round(_icerikler.Sum(x => x.CevrimdisiBoyutMBHesapla()), 2);
        }

        public double ToplamTelifGeliri()
        {
            return Math.Round(_icerikler.Sum(x => x.TelifGeliriHesapla()), 2);
        }
        public int IcerikSayisi { get { return _icerikler.Count; } }
        public string ToplamSure { get { return ToplamSureFormatli(); } }
        public double ToplamSureDakika { get { return Math.Round(_icerikler.Sum(x => x.SureSaniye) / 60.0, 1); } }
        public double ToplamBoyutMB { get { return ToplamCevrimdisiBoyutMB(); } }
        public double ToplamTelif { get { return ToplamTelifGeliri(); } }
        public override string ToString()
        {
            return $"{Ad} ({_icerikler.Count} içerik)";
        }
    }
}