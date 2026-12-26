using System;
using System.Collections.Generic;
using System.Linq;
using Playlist.Models;

namespace Playlist.Services
{
    public class MuzikPlatformuYoneticisi
    {
        private List<SesIcerigi> _kutuphane;
        private List<CalmaListesi> _calmaListeleri;
        private Dictionary<string, List<SesIcerigi>> _sanatciIndeksi;

        public IReadOnlyList<SesIcerigi> Kutuphane { get { return _kutuphane.AsReadOnly(); } }
        public IReadOnlyList<CalmaListesi> CalmaListeleri { get { return _calmaListeleri.AsReadOnly(); } }

        public MuzikPlatformuYoneticisi()
        {
            _kutuphane = new List<SesIcerigi>();
            _calmaListeleri = new List<CalmaListesi>();
            _sanatciIndeksi = new Dictionary<string, List<SesIcerigi>>(StringComparer.OrdinalIgnoreCase);

            OrnekVerileriYukle();
        }

        public SesIcerigi IcerikOlusturVeEkle(string turSecimi, string baslik, string sanatci, int sureSaniye, int dinlenme, string ekBilgi1, string ekBilgi2, bool sponsorlu)
        {
            SesIcerigi yeni;
            if (turSecimi == "Podcast")
            {
                int bolumNo;
                if (!int.TryParse(ekBilgi2, out bolumNo))
                    throw new ArgumentException("Podcast bölüm numarası geçerli bir tam sayı olmalıdır.");
                yeni = new PodcastBolumu(baslik, sanatci, sureSaniye, ekBilgi1, bolumNo, sponsorlu, dinlenme);
            }
            else if (turSecimi == "Sesli Kitap")
            {
                int bolumSayisi;
                if (!int.TryParse(ekBilgi2, out bolumSayisi))
                    throw new ArgumentException("Kitap bölüm sayısı geçerli bir tam sayı olmalıdır.");
                yeni = new SesliKitap(baslik, sanatci, sureSaniye, ekBilgi1, bolumSayisi, dinlenme);
            }
            else
            {
                yeni = new Sarki(baslik, sanatci, sureSaniye, ekBilgi1, ekBilgi2, dinlenme);
            }

            KutuphaneyeEkle(yeni);
            return yeni;
        }

        public void KutuphaneyeEkle(SesIcerigi yeniIcerik)
        {
            if (yeniIcerik == null)
                throw new ArgumentNullException(nameof(yeniIcerik));

            _kutuphane.Add(yeniIcerik);

            if (!_sanatciIndeksi.ContainsKey(yeniIcerik.Sanatci))
                _sanatciIndeksi[yeniIcerik.Sanatci] = new List<SesIcerigi>();

            _sanatciIndeksi[yeniIcerik.Sanatci].Add(yeniIcerik);
        }

        public CalmaListesi CalmaListesiOlustur(string listeAdi)
        {
            if (string.IsNullOrWhiteSpace(listeAdi))
                throw new ArgumentException("Çalma listesi adı boş olamaz.");

            if (_calmaListeleri.Any(c => c.Ad.Equals(listeAdi.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Bu isimde bir çalma listesi zaten var.");

            CalmaListesi yeniListe = new CalmaListesi(listeAdi);
            _calmaListeleri.Add(yeniListe);
            return yeniListe;
        }

        public List<SesIcerigi> FiltreleVeAra(string anahtarKelime, string turFiltresi)
        {
            IEnumerable<SesIcerigi> sorgu = _kutuphane;

            if (!string.IsNullOrWhiteSpace(turFiltresi) && turFiltresi != "Tümü")
                sorgu = sorgu.Where(x => x.TurAdi == turFiltresi);

            if (!string.IsNullOrWhiteSpace(anahtarKelime))
            {
                string aranan = anahtarKelime.Trim();
                sorgu = sorgu.Where(x =>
                    x.Baslik.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Sanatci.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return sorgu.ToList();
        }
        public string KutuphaneOzetMetniGetir()
        {
            int toplamIcerik = _kutuphane.Count;
            double toplamDakika = Math.Round(_kutuphane.Sum(x => x.SureSaniye) / 60.0, 1);
            double toplamBoyut = Math.Round(_kutuphane.Sum(x => x.CevrimdisiBoyutMBHesapla()), 2);
            double toplamTelif = Math.Round(_kutuphane.Sum(x => x.TelifGeliriHesapla()), 2);

            return $"Kütüphane Toplamı: {toplamIcerik} içerik  |  {toplamDakika:N1} dk  |  {toplamBoyut:N2} MB  |  {toplamTelif:N2} ₺";
        }
        private void OrnekVerileriYukle()
        {
            KutuphaneyeEkle(new Sarki("Kufi", "Duman", 235, "Kufi", "Rock", 1450));
            KutuphaneyeEkle(new Sarki("Antidepresan", "Mabel Matiz", 198, "Fatih", "Pop", 2300));
            KutuphaneyeEkle(new Sarki("Senden Daha Güzel", "Duman", 242, "Duman II", "Rock", 3100));
            KutuphaneyeEkle(new PodcastBolumu("Yapay Zeka ve Gelecek", "Barış Özcan", 1840, "111 Hz", 42, true, 980));
            KutuphaneyeEkle(new SesliKitap("Kürk Mantolu Madonna", "Sabahattin Ali", 14400, "Tilbe Saran", 12, 620));

            CalmaListesi favoriler = CalmaListesiOlustur("Yolculuk & Kodlama");
            favoriler.IcerikEkle(_kutuphane[0]);
            favoriler.IcerikEkle(_kutuphane[3]);

            CalmaListesi rockListesi = CalmaListesiOlustur("Türkçe Rock Seçkisi");
            rockListesi.IcerikEkle(_kutuphane[0]);
            rockListesi.IcerikEkle(_kutuphane[2]);
        }
    }
}