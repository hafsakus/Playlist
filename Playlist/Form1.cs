using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Playlist.Models;
using Playlist.Services;

namespace Playlist
{
    public partial class Form1 : Form
    {
        private readonly MuzikPlatformuYoneticisi _yonetici;

        // Tema Renkleri (Açık Lavanta & Koyu Mor)
        private readonly Color _renkArkaPlan = Color.FromArgb(245, 243, 255);      // #F5F3FF
        private readonly Color _renkKart = Color.White;
        private readonly Color _renkKoyuMor = Color.FromArgb(46, 16, 101);          // #2E1065
        private readonly Color _renkPlayerBar = Color.FromArgb(30, 27, 75);        // #1E1B4B
        private readonly Color _renkAnaMor = Color.FromArgb(124, 58, 237);         // #7C3AED
        private readonly Color _renkAcikLila = Color.FromArgb(237, 233, 254);      // #EDE9FE
        private readonly Color _renkSecimLila = Color.FromArgb(221, 214, 254);     // #DDD6FE
        private readonly Color _renkKoyuMetin = Color.FromArgb(30, 27, 75);

        private CheckBox _chkPremium;
        private TextBox _txtYeniListeAdi;
        private ListBox _lstCalmaListeleri;
        private ListBox _lstSeciliListeIcerikleri;
        private Label _lblListeOzet;

        private TextBox _txtAra;
        private ComboBox _cmbTurFiltre;
        private DataGridView _dgvKutuphane;

        private ComboBox _cmbYeniTur;
        private TextBox _txtBaslik;
        private TextBox _txtSanatci;
        private NumericUpDown _nudSure;
        private NumericUpDown _nudDinlenme;
        private Label _lblEk1;
        private TextBox _txtEk1;
        private Label _lblEk2;
        private TextBox _txtEk2;
        private CheckBox _chkSponsorlu;
        private Label _lblDurum;

        private Label _lblCalanBaslik;
        private Label _lblCalanDetay;
        private Button _btnOynatDuraklat;
        private ProgressBar _pbIlerleme;
        private Label _lblSureSayac;
        private System.Windows.Forms.Timer _calmaTimer;
        private SesIcerigi _aktifIcerik;
        private int _gecenSaniye;
        private bool _caliyorMu;

        public Form1()
        {
            InitializeComponent();
            _yonetici = new MuzikPlatformuYoneticisi();
            ArayuzuOlustur();
            VerileriYenile();
        }

        private void ArayuzuOlustur()
        {
            this.Controls.Clear();
            this.Text = "Playlist — Dijital Ses & Müzik Platformu (OOP)";
            this.Size = new Size(1340, 780);
            this.MinimumSize = new Size(1180, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _renkArkaPlan;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // 1. ÜST BAŞLIK ÇUBUĞU
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = _renkKoyuMor,
                Padding = new Padding(18, 0, 18, 0)
            };

            Label lblLogo = new Label
            {
                Text = "♫  Playlist   |   Dijital Ses & Müzik Platformu",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            _chkPremium = new CheckBox
            {
                Text = "★ Premium Üyelik Aktif",
                ForeColor = Color.FromArgb(221, 214, 254),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Checked = true,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = Cursors.Hand
            };

            pnlUst.Controls.Add(lblLogo);
            pnlUst.Controls.Add(_chkPremium);

            // 2. ALT OYNATICI ÇUBUĞU (TableLayoutPanel ile taşmasız)
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 78,
                BackColor = _renkPlayerBar,
                Padding = new Padding(16, 8, 16, 8)
            };

            TableLayoutPanel tlpPlayer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            tlpPlayer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpPlayer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185F));
            tlpPlayer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));

            Panel pnlCalanBilgi = new Panel { Dock = DockStyle.Fill };
            _lblCalanBaslik = new Label
            {
                Text = "Şu an çalan içerik yok",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.BottomLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            _lblCalanDetay = new Label
            {
                Text = "Tablodan bir içerik seçip Oynat'a basın.",
                ForeColor = Color.FromArgb(196, 181, 253),
                Font = new Font("Segoe UI", 8.5F),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            pnlCalanBilgi.Controls.Add(_lblCalanDetay);
            pnlCalanBilgi.Controls.Add(_lblCalanBaslik);

            _btnOynatDuraklat = new Button
            {
                Text = "▶ Oynat / Duraklat",
                BackColor = _renkAnaMor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 11, 10, 11),
                Cursor = Cursors.Hand
            };
            _btnOynatDuraklat.FlatAppearance.BorderSize = 0;
            _btnOynatDuraklat.Click += BtnOynatDuraklat_Click;

            Panel pnlIlerleme = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 8, 4, 4) };
            _pbIlerleme = new ProgressBar
            {
                Dock = DockStyle.Top,
                Height = 16,
                Style = ProgressBarStyle.Continuous
            };
            _lblSureSayac = new Label
            {
                Text = "00:00 / 00:00",
                ForeColor = Color.FromArgb(221, 214, 254),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlIlerleme.Controls.Add(_lblSureSayac);
            pnlIlerleme.Controls.Add(_pbIlerleme);

            tlpPlayer.Controls.Add(pnlCalanBilgi, 0, 0);
            tlpPlayer.Controls.Add(_btnOynatDuraklat, 1, 0);
            tlpPlayer.Controls.Add(pnlIlerleme, 2, 0);
            pnlAlt.Controls.Add(tlpPlayer);

            // 3. ANA 3 SÜTUNLU DÜZEN (TableLayoutPanel)
            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Padding = new Padding(12),
                BackColor = _renkArkaPlan
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275F)); // Sol Panel
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));  // Boşluk
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));  // Orta Kütüphane
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));  // Boşluk
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290F)); // Sağ Ekleme Paneli

            // --- SOL PANEL: ÇALMA LİSTELERİ ---
            Panel pnlSol = KartOlustur();
            pnlSol.Padding = new Padding(12);

            Label lblSolBaslik = BolumBasligi("Çalma Listelerim");
            lblSolBaslik.Dock = DockStyle.Top;
            lblSolBaslik.Height = 28;

            Panel pnlYeniListe = new Panel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(0, 2, 0, 4) };
            Button btnListeOlustur = MorButon("+ Oluştur", Point.Empty, new Size(82, 28), _renkAnaMor, Color.White);
            btnListeOlustur.Dock = DockStyle.Right;
            btnListeOlustur.Click += BtnListeOlustur_Click;

            _txtYeniListeAdi = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Yeni liste adı..."
            };
            pnlYeniListe.Controls.Add(_txtYeniListeAdi);
            pnlYeniListe.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 6 });
            pnlYeniListe.Controls.Add(btnListeOlustur);

            _lstCalmaListeleri = new ListBox
            {
                Dock = DockStyle.Top,
                Height = 105,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 248, 255),
                ForeColor = _renkKoyuMetin
            };
            _lstCalmaListeleri.SelectedIndexChanged += LstCalmaListeleri_SelectedIndexChanged;

            Label lblListeIcerikBaslik = new Label
            {
                Text = "Seçili Listedeki İçerikler:",
                ForeColor = _renkKoyuMor,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.BottomLeft
            };

            Button btnListedenCikar = MorButon("Seçileni Listeden Çıkar", Point.Empty, new Size(0, 34), _renkAcikLila, _renkKoyuMor);
            btnListedenCikar.Dock = DockStyle.Bottom;
            btnListedenCikar.Click += BtnListedenCikar_Click;

            _lblListeOzet = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 86,
                BackColor = _renkAcikLila,
                ForeColor = _renkKoyuMor,
                Padding = new Padding(8, 6, 8, 6),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                UseMnemonic = false,
                Text = "Liste Özeti:\nİçerik: 0 | Süre: 00:00"
            };

            _lstSeciliListeIcerikleri = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = _renkKoyuMetin
            };

            // Dock ekleme sırası önemli: Fill en son eklenir
            pnlSol.Controls.Add(_lstSeciliListeIcerikleri);
            pnlSol.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 6 });
            pnlSol.Controls.Add(_lblListeOzet);
            pnlSol.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 6 });
            pnlSol.Controls.Add(btnListedenCikar);
            pnlSol.Controls.Add(lblListeIcerikBaslik);
            pnlSol.Controls.Add(_lstCalmaListeleri);
            pnlSol.Controls.Add(pnlYeniListe);
            pnlSol.Controls.Add(lblSolBaslik);

            // --- ORTA PANEL: KÜTÜPHANE & AKSİYON BUTONLARI ---
            Panel pnlOrta = KartOlustur();
            pnlOrta.Padding = new Padding(12);

            Label lblOrtaBaslik = BolumBasligi("Platform Kütüphanesi");
            lblOrtaBaslik.Dock = DockStyle.Top;
            lblOrtaBaslik.Height = 28;

            Panel pnlArama = new Panel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(0, 2, 0, 4) };
            _cmbTurFiltre = new ComboBox
            {
                Dock = DockStyle.Right,
                Width = 135,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbTurFiltre.Items.AddRange(new object[] { "Tümü", "Şarkı", "Podcast", "Sesli Kitap" });
            _cmbTurFiltre.SelectedIndex = 0;
            _cmbTurFiltre.SelectedIndexChanged += (s, e) => KutuphaneTablosunuGuncelle();

            _txtAra = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Şarkı, sanatçı veya yazar ara..."
            };
            _txtAra.TextChanged += (s, e) => KutuphaneTablosunuGuncelle();

            pnlArama.Controls.Add(_txtAra);
            pnlArama.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 });
            pnlArama.Controls.Add(_cmbTurFiltre);

            // Alt 4 Aksiyon Butonu (Eşit 4 Sütun - Asla Taşmaz)
            TableLayoutPanel tlpAksiyon = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 0)
            };
            for (int i = 0; i < 4; i++)
                tlpAksiyon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            Button btnSecileniOynat = MorButon("▶ Seçileni Oynat", Point.Empty, Size.Empty, _renkAnaMor, Color.White);
            btnSecileniOynat.Dock = DockStyle.Fill;
            btnSecileniOynat.Margin = new Padding(0, 0, 4, 0);
            btnSecileniOynat.Click += BtnSecileniOynat_Click;

            Button btnListeyeEkle = MorButon("+ Listeye Ekle", Point.Empty, Size.Empty, _renkKoyuMor, Color.White);
            btnListeyeEkle.Dock = DockStyle.Fill;
            btnListeyeEkle.Margin = new Padding(4, 0, 4, 0);
            btnListeyeEkle.Click += BtnListeyeEkle_Click;

            Button btnIndir = MorButon("⬇ Çevrimdışı İndir", Point.Empty, Size.Empty, _renkAcikLila, _renkKoyuMor);
            btnIndir.Dock = DockStyle.Fill;
            btnIndir.Margin = new Padding(4, 0, 4, 0);
            btnIndir.Click += BtnIndir_Click;

            Button btnDetay = MorButon("ℹ Detay Özeti", Point.Empty, Size.Empty, Color.FromArgb(243, 232, 255), _renkKoyuMor);
            btnDetay.Dock = DockStyle.Fill;
            btnDetay.Margin = new Padding(4, 0, 0, 0);
            btnDetay.Click += BtnDetay_Click;

            tlpAksiyon.Controls.Add(btnSecileniOynat, 0, 0);
            tlpAksiyon.Controls.Add(btnListeyeEkle, 1, 0);
            tlpAksiyon.Controls.Add(btnIndir, 2, 0);
            tlpAksiyon.Controls.Add(btnDetay, 3, 0);

            _dgvKutuphane = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };

            _dgvKutuphane.ColumnHeadersDefaultCellStyle.BackColor = _renkAcikLila;
            _dgvKutuphane.ColumnHeadersDefaultCellStyle.ForeColor = _renkKoyuMor;
            _dgvKutuphane.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _dgvKutuphane.ColumnHeadersHeight = 32;
            _dgvKutuphane.DefaultCellStyle.SelectionBackColor = _renkSecimLila;
            _dgvKutuphane.DefaultCellStyle.SelectionForeColor = _renkKoyuMetin;
            _dgvKutuphane.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 255);
            _dgvKutuphane.RowTemplate.Height = 28;

            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tür", DataPropertyName = "TurAdi", FillWeight = 70 });
            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlık", DataPropertyName = "Baslik", FillWeight = 135 });
            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sanatçı / Yazar", DataPropertyName = "Sanatci", FillWeight = 115 });
            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Süre", DataPropertyName = "SureFormatli", FillWeight = 62 });
            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dinlenme", DataPropertyName = "DinlenmeSayisi", FillWeight = 68 });
            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Telif (₺)", DataPropertyName = "TelifGeliri", FillWeight = 68 });
            _dgvKutuphane.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Boyut (MB)", DataPropertyName = "CevrimdisiBoyutMB", FillWeight = 72 });

            pnlOrta.Controls.Add(_dgvKutuphane);
            pnlOrta.Controls.Add(tlpAksiyon);
            pnlOrta.Controls.Add(pnlArama);
            pnlOrta.Controls.Add(lblOrtaBaslik);

            // --- SAĞ PANEL: YENİ İÇERİK EKLE ---
            Panel pnlSag = KartOlustur();
            pnlSag.Padding = new Padding(12);
            pnlSag.AutoScroll = true;

            Label lblSagBaslik = BolumBasligi("Kütüphaneye İçerik Ekle");
            lblSagBaslik.Location = new Point(12, 10);

            Label lblTur = Etiket("İçerik Türü (Polymorphic Sınıf):", 12, 42);
            _cmbYeniTur = new ComboBox
            {
                Location = new Point(12, 60),
                Size = new Size(260, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbYeniTur.Items.AddRange(new object[] { "Şarkı", "Podcast", "Sesli Kitap" });
            _cmbYeniTur.SelectedIndex = 0;
            _cmbYeniTur.SelectedIndexChanged += CmbYeniTur_SelectedIndexChanged;

            Label lblBaslik = Etiket("Başlık / Eser Adı:", 12, 92);
            _txtBaslik = new TextBox { Location = new Point(12, 110), Size = new Size(260, 25) };

            Label lblSanatci = Etiket("Sanatçı / Yayıncı / Yazar:", 12, 141);
            _txtSanatci = new TextBox { Location = new Point(12, 159), Size = new Size(260, 25) };

            Label lblSure = Etiket("Süre (Saniye):", 12, 190);
            _nudSure = new NumericUpDown
            {
                Location = new Point(12, 208),
                Size = new Size(124, 25),
                Minimum = 1,
                Maximum = 86400,
                Value = 215
            };

            Label lblDinlenme = Etiket("Dinlenme Sayısı:", 148, 190);
            _nudDinlenme = new NumericUpDown
            {
                Location = new Point(148, 208),
                Size = new Size(124, 25),
                Minimum = 0,
                Maximum = 10000000,
                Value = 500
            };

            _lblEk1 = Etiket("Albüm Adı:", 12, 239);
            _txtEk1 = new TextBox { Location = new Point(12, 257), Size = new Size(260, 25), Text = "Single" };

            _lblEk2 = Etiket("Müzik Türü:", 12, 288);
            _txtEk2 = new TextBox { Location = new Point(12, 306), Size = new Size(260, 25), Text = "Pop" };

            _chkSponsorlu = new CheckBox
            {
                Text = "Sponsorlu Podcast Bölümü (+150 ₺)",
                Location = new Point(12, 336),
                AutoSize = true,
                ForeColor = _renkKoyuMor,
                Visible = false
            };

            Button btnIcerikEkle = MorButon("+ Kütüphaneye Ekle", new Point(12, 366), new Size(260, 34), _renkAnaMor, Color.White);
            btnIcerikEkle.Click += BtnIcerikEkle_Click;

            _lblDurum = new Label
            {
                Location = new Point(12, 410),
                Size = new Size(260, 82),
                BackColor = Color.FromArgb(250, 248, 255),
                ForeColor = _renkKoyuMor,
                Padding = new Padding(8),
                Font = new Font("Segoe UI", 8.5F),
                UseMnemonic = false,
                Text = "Hazır. Yeni şarkı, podcast veya sesli kitap ekleyebilirsiniz."
            };

            pnlSag.Controls.AddRange(new Control[] {
                lblSagBaslik, lblTur, _cmbYeniTur, lblBaslik, _txtBaslik,
                lblSanatci, _txtSanatci, lblSure, _nudSure, lblDinlenme, _nudDinlenme,
                _lblEk1, _txtEk1, _lblEk2, _txtEk2, _chkSponsorlu, btnIcerikEkle, _lblDurum
            });

            tlpAna.Controls.Add(pnlSol, 0, 0);
            tlpAna.Controls.Add(pnlOrta, 2, 0);
            tlpAna.Controls.Add(pnlSag, 4, 0);

            this.Controls.Add(tlpAna);
            this.Controls.Add(pnlUst);
            this.Controls.Add(pnlAlt);

            _calmaTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _calmaTimer.Tick += CalmaTimer_Tick;
        }

        private Panel KartOlustur()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _renkKart,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private Label BolumBasligi(string metin)
        {
            return new Label
            {
                Text = metin,
                ForeColor = _renkKoyuMor,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                UseMnemonic = false
            };
        }

        private Label Etiket(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                ForeColor = _renkKoyuMetin,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(x, y),
                AutoSize = true,
                UseMnemonic = false
            };
        }

        private Button MorButon(string metin, Point konum, Size boyut, Color arkaPlan, Color yaziRengi)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = konum,
                Size = boyut,
                BackColor = arkaPlan,
                ForeColor = yaziRengi,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void VerileriYenile()
        {
            KutuphaneTablosunuGuncelle();
            CalmaListeleriniGuncelle();
        }

        private void KutuphaneTablosunuGuncelle()
        {
            string aranan = _txtAra != null ? _txtAra.Text : "";
            string filtre = _cmbTurFiltre != null && _cmbTurFiltre.SelectedItem != null
                ? _cmbTurFiltre.SelectedItem.ToString()
                : "Tümü";

            _dgvKutuphane.DataSource = null;
            _dgvKutuphane.DataSource = _yonetici.FiltreleVeAra(aranan, filtre);
        }

        private void CalmaListeleriniGuncelle()
        {
            int oncekiSecim = _lstCalmaListeleri.SelectedIndex;
            _lstCalmaListeleri.DataSource = null;
            _lstCalmaListeleri.DataSource = _yonetici.CalmaListeleri.ToList();

            if (_lstCalmaListeleri.Items.Count > 0)
            {
                _lstCalmaListeleri.SelectedIndex = oncekiSecim >= 0 && oncekiSecim < _lstCalmaListeleri.Items.Count
                    ? oncekiSecim
                    : 0;
            }
        }

        private void LstCalmaListeleri_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalmaListesi secili = _lstCalmaListeleri.SelectedItem as CalmaListesi;
            if (secili == null) return;

            _lstSeciliListeIcerikleri.DataSource = null;
            _lstSeciliListeIcerikleri.DataSource = secili.Icerikler.ToList();

            _lblListeOzet.Text =
                $"Liste: {secili.Ad}\n" +
                $"Toplam Süre: {secili.ToplamSureFormatli()}\n" +
                $"Çevrimdışı Boyut: {secili.ToplamCevrimdisiBoyutMB():N2} MB\n" +
                $"Toplam Telif: {secili.ToplamTelifGeliri():N2} ₺";
        }

        private void CmbYeniTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tur = _cmbYeniTur.SelectedItem.ToString();
            if (tur == "Podcast")
            {
                _lblEk1.Text = "Podcast Program Adı:";
                _txtEk1.Text = "Teknoloji Sohbetleri";
                _lblEk2.Text = "Bölüm Numarası (Sayı):";
                _txtEk2.Text = "1";
                _chkSponsorlu.Visible = true;
            }
            else if (tur == "Sesli Kitap")
            {
                _lblEk1.Text = "Seslendiren Sanatçı:";
                _txtEk1.Text = "Mert Fırat";
                _lblEk2.Text = "Toplam Bölüm Sayısı (Sayı):";
                _txtEk2.Text = "10";
                _chkSponsorlu.Visible = false;
            }
            else
            {
                _lblEk1.Text = "Albüm Adı:";
                _txtEk1.Text = "Single";
                _lblEk2.Text = "Müzik Türü:";
                _txtEk2.Text = "Pop";
                _chkSponsorlu.Visible = false;
            }
        }

        private void BtnIcerikEkle_Click(object sender, EventArgs e)
        {
            try
            {
                SesIcerigi eklenen = _yonetici.IcerikOlusturVeEkle(
                    _cmbYeniTur.SelectedItem.ToString(),
                    _txtBaslik.Text,
                    _txtSanatci.Text,
                    (int)_nudSure.Value,
                    (int)_nudDinlenme.Value,
                    _txtEk1.Text,
                    _txtEk2.Text,
                    _chkSponsorlu.Checked
                );

                _txtBaslik.Clear();
                _txtSanatci.Clear();
                KutuphaneTablosunuGuncelle();
                _lblDurum.Text = $"✔ Eklendi:\n{eklenen.Baslik} ({eklenen.TurAdi}) kütüphaneye kaydedildi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnListeOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                CalmaListesi yeni = _yonetici.CalmaListesiOlustur(_txtYeniListeAdi.Text);
                _txtYeniListeAdi.Clear();
                CalmaListeleriniGuncelle();
                _lstCalmaListeleri.SelectedItem = yeni;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnListeyeEkle_Click(object sender, EventArgs e)
        {
            SesIcerigi seciliIcerik = _dgvKutuphane.CurrentRow?.DataBoundItem as SesIcerigi;
            CalmaListesi seciliListe = _lstCalmaListeleri.SelectedItem as CalmaListesi;

            if (seciliIcerik == null || seciliListe == null)
            {
                MessageBox.Show("Lütfen tablodan bir içerik ve soldan bir çalma listesi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                seciliListe.IcerikEkle(seciliIcerik);
                CalmaListeleriniGuncelle();
                _lblDurum.Text = $"✔ '{seciliIcerik.Baslik}' içeriği '{seciliListe.Ad}' listesine eklendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnListedenCikar_Click(object sender, EventArgs e)
        {
            CalmaListesi seciliListe = _lstCalmaListeleri.SelectedItem as CalmaListesi;
            SesIcerigi seciliIcerik = _lstSeciliListeIcerikleri.SelectedItem as SesIcerigi;

            if (seciliListe == null || seciliIcerik == null) return;

            seciliListe.IcerikCikar(seciliIcerik.Id);
            CalmaListeleriniGuncelle();
        }

        private void BtnSecileniOynat_Click(object sender, EventArgs e)
        {
            SesIcerigi secili = _dgvKutuphane.CurrentRow?.DataBoundItem as SesIcerigi;
            if (secili == null) return;

            IcerigiBaslat(secili);
        }

        private void IcerigiBaslat(SesIcerigi icerik)
        {
            _aktifIcerik = icerik;
            _gecenSaniye = 0;
            _caliyorMu = true;

            _lblCalanBaslik.Text = icerik.Oynat();
            _lblCalanDetay.Text = $"Tür: {icerik.TurAdi} | Tahmini Telif: {icerik.TelifGeliri:N2} ₺ | Çevrimdışı: {icerik.CevrimdisiBoyutMB:N2} MB";

            _pbIlerleme.Maximum = icerik.SureSaniye;
            _pbIlerleme.Value = 0;
            _lblSureSayac.Text = $"00:00 / {icerik.SureFormatli}";

            _calmaTimer.Start();
            KutuphaneTablosunuGuncelle();
        }

        private void BtnOynatDuraklat_Click(object sender, EventArgs e)
        {
            if (_aktifIcerik == null)
            {
                BtnSecileniOynat_Click(sender, e);
                return;
            }

            if (_caliyorMu)
            {
                _caliyorMu = false;
                _calmaTimer.Stop();
                _lblCalanBaslik.Text = _aktifIcerik.Duraklat();
            }
            else
            {
                _caliyorMu = true;
                _calmaTimer.Start();
                _lblCalanBaslik.Text = $"▶ Devam Ediyor: {_aktifIcerik.Sanatci} - {_aktifIcerik.Baslik}";
            }
        }

        private void CalmaTimer_Tick(object sender, EventArgs e)
        {
            if (_aktifIcerik == null) return;

            _gecenSaniye++;
            if (_gecenSaniye <= _aktifIcerik.SureSaniye)
            {
                _pbIlerleme.Value = _gecenSaniye;
                TimeSpan gecen = TimeSpan.FromSeconds(_gecenSaniye);
                string gecenStr = gecen.TotalHours >= 1 ? gecen.ToString(@"hh\:mm\:ss") : gecen.ToString(@"mm\:ss");
                _lblSureSayac.Text = $"{gecenStr} / {_aktifIcerik.SureFormatli}";
            }
            else
            {
                _calmaTimer.Stop();
                _caliyorMu = false;
                _lblCalanBaslik.Text = $"✔ Tamamlandı: {_aktifIcerik.Baslik}";
            }
        }

        private void BtnIndir_Click(object sender, EventArgs e)
        {
            SesIcerigi secili = _dgvKutuphane.CurrentRow?.DataBoundItem as SesIcerigi;
            if (secili == null) return;

            if (secili.IndirilebilirMi(_chkPremium.Checked))
            {
                MessageBox.Show(
                    $"'{secili.Baslik}' ({secili.TurAdi}) çevrimdışı dinleme için indirildi!\nKaplanan Alan: {secili.CevrimdisiBoyutMBHesapla():N2} MB",
                    "İndirme Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"Ücretsiz hesaplarda sadece Podcast bölümleri çevrimdışı indirilebilir.\n'{secili.Baslik}' ({secili.TurAdi}) içeriğini indirmek için sağ üstten Premium Üyeliği aktif edin.",
                    "Premium Özelliği",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void BtnDetay_Click(object sender, EventArgs e)
        {
            SesIcerigi secili = _dgvKutuphane.CurrentRow?.DataBoundItem as SesIcerigi;
            if (secili == null) return;

            MessageBox.Show(secili.OzetBilgiGetir(), "İçerik Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}