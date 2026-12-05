namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        // Sistem ve Arayüz Routerları
        private Haberlesme_Router haberlesme;
        private Sistem_Router sistem;
        private Arayuz_Router arayuz;
        private Simulasyon_Genel_Ayarlari_t genelAyarlar;

        // ScottPlot 5 DataLogger
        private ScottPlot.Plottables.DataLogger loggerZ;
        private double lastZamanSn = -1.0;

        // Zaman ve takip değişkenleri
        private bool autoTakipXY = true;
        private bool autoTakipZ = true;
        private double spanXY = 20.0;
        private double spanZ = 60.0;

        // Dinamik Butonlar ve Kontroller
        private Button btnTakipXY;
        private Button btnTakipZ;
        private NumericUpDown nudSpanXY;
        private NumericUpDown nudSpanZ;

        public Form1()
        {
            InitializeComponent();

            // 1. Ayarlar Altyapısını Hazırla ve Yükle
            genelAyarlar = Simulasyon_Genel_Ayarlari_t.Yukle();
            Fizik_Isleticileri_Sabitler.SabitleriGuncelle(genelAyarlar); // Başlangıçta statik fizik değişkenlerine yükle

            // 2. Backend Modülleri
            haberlesme = new Haberlesme_Router(genelAyarlar.PortAdi, genelAyarlar.BaudRate);
            sistem = new Sistem_Router(haberlesme);
            arayuz = new Arayuz_Router();

            cbAyarSecim.Items.Clear();
            cbAyarSecim.Items.AddRange(new object[] {
                "Simülasyon Genel Ayarları",
                "Simülasyon Çevre Şartları (Fizik)",
                "IMU Sensör Profili",
                "Barometre Sensör Profili",
                "GPS Sensör Profili",
                "Güç Sensörü Profili"
            });
            cbAyarSecim.SelectedIndex = 0; // Varsayılan olarak seçili gelsin

            cbAyarSecim.SelectedIndexChanged += (s, e) =>
            {
                string secim = cbAyarSecim.SelectedItem.ToString();
                if (secim == "Simülasyon Genel Ayarları")
                    pgAyarlar.SelectedObject = genelAyarlar;
                else if (secim == "Simülasyon Çevre Şartları (Fizik)")
                    pgAyarlar.SelectedObject = new Fizik_Cevre_Gosterim_Modulu(genelAyarlar);
                else if (secim == "IMU Sensör Profili")
                    pgAyarlar.SelectedObject = genelAyarlar.IMUAyarlari;
                else if (secim == "Barometre Sensör Profili")
                    pgAyarlar.SelectedObject = genelAyarlar.BaroAyarlari;
                else if (secim == "GPS Sensör Profili")
                    pgAyarlar.SelectedObject = genelAyarlar.GPSAyarlari;
                else if (secim == "Güç Sensörü Profili")
                    pgAyarlar.SelectedObject = genelAyarlar.GucAyarlari;
                else
                    pgAyarlar.SelectedObject = null;
            };

            // Ayarları Uygula Butonunu Ekle
            Button btnAyarlariUygula = new Button();
            btnAyarlariUygula.Text = "Ayarları Kaydet ve Uygula";
            btnAyarlariUygula.Location = new System.Drawing.Point(20, 650);
            btnAyarlariUygula.Size = new System.Drawing.Size(200, 30);
            btnAyarlariUygula.Click += (s, e) =>
            {
                genelAyarlar.Kaydet();
                Fizik_Isleticileri_Sabitler.SabitleriGuncelle(genelAyarlar);

                if (!sistem.isRunning)
                {
                    sistem.BaslangicDurumunuSifirla();
                }

                MessageBox.Show("Ayarlar başarıyla kaydedildi ve fizik motoruna aktarıldı!", "Ayarlar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            tabAyarlar.Controls.Add(btnAyarlariUygula);

            // ScottPlot 5 (Z-İrtifa Grafiği) Başlatma
            if (formsPlotZ != null)
            {
                loggerZ = formsPlotZ.Plot.Add.DataLogger();
                loggerZ.Color = ScottPlot.Colors.Cyan;
                loggerZ.LineWidth = 2f;
                loggerZ.ManageAxisLimits = false;
            }

            // 3D Wireframe Panelini Başlat ve Orijinal (3.1) Yerine Yerleştir
            pnlYonelim = new Wireframe3DPanel();
            pnlYonelim.Location = new System.Drawing.Point(859, 296);
            pnlYonelim.Size = new System.Drawing.Size(284, 317);
            tabIzleme.Controls.Add(pnlYonelim);

            // Quadrotor Plan Fotoğrafını Geri Getir
            if (pbUyduPlan != null)
            {
                pbUyduPlan.Image = Properties.Resources.uydu_plan;
                pbUyduPlan.Visible = true;
            }

            // Grafik Başlıkları ve Eksen İsimleri (ScottPlot 5)
            if (formsPlotXY != null)
            {
                formsPlotXY.Plot.Axes.Title.Label.Text = "X-Y Konumu (m)";
                formsPlotXY.Plot.Axes.Title.Label.ForeColor = ScottPlot.Colors.White;
                formsPlotXY.Plot.Axes.Bottom.Label.Text = "X Konumu (m)";
                formsPlotXY.Plot.Axes.Left.Label.Text = "Y Konumu (m)";
                formsPlotXY.Plot.FigureBackground.Color = ScottPlot.Color.FromHex("#141419");
                formsPlotXY.Plot.DataBackground.Color = ScottPlot.Color.FromHex("#141419");
                formsPlotXY.Plot.Axes.Color(ScottPlot.Colors.White);

                // Izgaralar (Gradients)
                formsPlotXY.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#333333");

                // Oto Takip Butonlarını ve Kutu(NUD)larını Oluştur
                btnTakipXY = new Button() { Text = "Takip: AÇIK", BackColor = System.Drawing.Color.LimeGreen, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Size = new System.Drawing.Size(100, 25) };
                btnTakipXY.Location = new System.Drawing.Point(formsPlotXY.Right - 105, formsPlotXY.Top + 5);
                btnTakipXY.Click += (s, e) => { autoTakipXY = true; btnTakipXY.BackColor = System.Drawing.Color.LimeGreen; btnTakipXY.Text = "Takip: AÇIK"; };

                nudSpanXY = new NumericUpDown() { Value = 20, Minimum = 5, Maximum = 5000, Size = new System.Drawing.Size(50, 25) };
                nudSpanXY.Location = new System.Drawing.Point(btnTakipXY.Left - 55, btnTakipXY.Top);
                nudSpanXY.ValueChanged += (s, e) => spanXY = (double)nudSpanXY.Value;

                tabIzleme.Controls.Add(btnTakipXY);
                tabIzleme.Controls.Add(nudSpanXY);
                btnTakipXY.BringToFront();
                nudSpanXY.BringToFront();

                formsPlotXY.MouseDown += (s, e) => { autoTakipXY = false; btnTakipXY.BackColor = System.Drawing.Color.Gray; btnTakipXY.Text = "Takip: KAPALI"; };
                formsPlotXY.MouseWheel += (s, e) => { autoTakipXY = false; btnTakipXY.BackColor = System.Drawing.Color.Gray; btnTakipXY.Text = "Takip: KAPALI"; };
            }

            if (formsPlotZ != null)
            {
                formsPlotZ.Plot.Axes.Title.Label.Text = "Z-Zaman İrtifa Grafiği";
                formsPlotZ.Plot.Axes.Title.Label.ForeColor = ScottPlot.Colors.White;
                formsPlotZ.Plot.Axes.Bottom.Label.Text = "Zaman (sn)";
                formsPlotZ.Plot.Axes.Left.Label.Text = "Rakım (m)";
                formsPlotZ.Plot.FigureBackground.Color = ScottPlot.Color.FromHex("#141419");
                formsPlotZ.Plot.DataBackground.Color = ScottPlot.Color.FromHex("#141419");
                formsPlotZ.Plot.Axes.Color(ScottPlot.Colors.White);

                // Izgaralar (Gradients)
                formsPlotZ.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#333333");

                btnTakipZ = new Button() { Text = "Takip: AÇIK", BackColor = System.Drawing.Color.LimeGreen, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Size = new System.Drawing.Size(100, 25) };
                btnTakipZ.Location = new System.Drawing.Point(formsPlotZ.Right - 105, formsPlotZ.Top + 5);
                btnTakipZ.Click += (s, e) => { autoTakipZ = true; btnTakipZ.BackColor = System.Drawing.Color.LimeGreen; btnTakipZ.Text = "Takip: AÇIK"; };

                nudSpanZ = new NumericUpDown() { Value = 60, Minimum = 5, Maximum = 5000, Size = new System.Drawing.Size(50, 25) };
                nudSpanZ.Location = new System.Drawing.Point(btnTakipZ.Left - 55, btnTakipZ.Top);
                nudSpanZ.ValueChanged += (s, e) => spanZ = (double)nudSpanZ.Value;

                tabIzleme.Controls.Add(btnTakipZ);
                tabIzleme.Controls.Add(nudSpanZ);
                btnTakipZ.BringToFront();
                nudSpanZ.BringToFront();

                // Zemin Rakımı Referans Çizgisi (Turuncu Kesik Çizgi)
                var groundLine = formsPlotZ.Plot.Add.HorizontalLine(Fizik_Isleticileri_Sabitler.ZEMIN_RAKIMI_M);
                groundLine.LineStyle.Color = ScottPlot.Colors.Orange;
                groundLine.LineStyle.Pattern = ScottPlot.LinePattern.Dashed;
                groundLine.LineStyle.Width = 2;

                formsPlotZ.MouseDown += (s, e) => { autoTakipZ = false; btnTakipZ.BackColor = System.Drawing.Color.Gray; btnTakipZ.Text = "Takip: KAPALI"; };
                formsPlotZ.MouseWheel += (s, e) => { autoTakipZ = false; btnTakipZ.BackColor = System.Drawing.Color.Gray; btnTakipZ.Text = "Takip: KAPALI"; };
            }

            // UI Timer'ı başlat
            UIguncelle.Tick += UIguncelle_Tick;
            UIguncelle.Interval = 50;
            UIguncelle.Start();

            // Faz 1.5 - Yüzer Canlı Müdahale Butonu
            Button btnCanliMudahale = new Button();
            btnCanliMudahale.Text = "🚨 Canlı Müdahale Kumandası 🚨";
            btnCanliMudahale.Location = new System.Drawing.Point(553, 620);
            btnCanliMudahale.Size = new System.Drawing.Size(590, 40);
            btnCanliMudahale.BackColor = System.Drawing.Color.DarkRed;
            btnCanliMudahale.ForeColor = System.Drawing.Color.White;
            btnCanliMudahale.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCanliMudahale.FlatStyle = FlatStyle.Flat;
            btnCanliMudahale.Click += (s, e) =>
            {
                CanliMudahaleForm kumanda = new CanliMudahaleForm(sistem);
                kumanda.Show();
            };
            tabIzleme.Controls.Add(btnCanliMudahale);
        }






        private void UIguncelle_Tick(object sender, EventArgs e)
        {
            sistem.Arayuz_Ayarlarini_Guncelle(genelAyarlar.GosterimReferansSistemi, genelAyarlar.GosterimDonusSirasi);
            double gecenZamanSn = sistem.aktifIndex * (genelAyarlar.TimeStepMs / 1000.0); // Dinamik TimeStep

            // 1. Arka plandan verileri alıp Arayüz struct'ını hazırla
            uint gercekGelenIndex;
            lock (sistem._paketKilidi)
            {
                gercekGelenIndex = sistem.sonGelenPaket.index;
            }

            Arayuz_Guncel_Durum_t uiDurum = arayuz.ArayuzIcinVerileriHazirla(
                sistem.GetUyduDurumu(),
                sistem.aktifGirdi,
                sistem.GetUyduDurumu().Tuketilen_mAh,
                sistem.aktifIndex, // Giden index (aktif)
                gercekGelenIndex,  // Gelen index
                DateTime.Now.ToString("HH:mm:ss.fff"),
                DateTime.Now.ToString("HH:mm:ss.fff"),
                "Watchdog: OK",
                gecenZamanSn
            );

            // 2. Saf verileri form elemanlarına bas (Arayüz Router'dan bağımsız)
            if (label2 != null) label2.Text = uiDurum.TelemetriMetni;
            if (lblZaman != null) lblZaman.Text = $"Zaman: {gecenZamanSn:0.00} sn";

            if (lblGiden != null) lblGiden.Text = uiDurum.GidenMetin;
            if (lblGelen != null) lblGelen.Text = uiDurum.GelenMetin;
            if (watchDogLbl != null) watchDogLbl.Text = uiDurum.WatchdogMetni;

            if (lblFlagSEP != null) lblFlagSEP.BackColor = uiDurum.FlagSEP ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Gray;
            if (lblFlagSGM != null) lblFlagSGM.BackColor = uiDurum.FlagSGM ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Gray;
            if (lblFlagAPAM != null) lblFlagAPAM.BackColor = uiDurum.FlagAPAM ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Gray;
            if (lblFlagBUZZ != null) lblFlagBUZZ.BackColor = uiDurum.FlagBUZZ ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Gray;

            if (pbMotor1 != null) pbMotor1.Value = uiDurum.Motor1Yuzde;
            if (pbMotor2 != null) pbMotor2.Value = uiDurum.Motor2Yuzde;
            if (pbMotor3 != null) pbMotor3.Value = uiDurum.Motor3Yuzde;
            if (pbMotor4 != null) pbMotor4.Value = uiDurum.Motor4Yuzde;

            if (lblM1 != null && uiDurum.Motor1Metin != null) lblM1.Text = uiDurum.Motor1Metin;
            if (lblM2 != null && uiDurum.Motor2Metin != null) lblM2.Text = uiDurum.Motor2Metin;
            if (lblM3 != null && uiDurum.Motor3Metin != null) lblM3.Text = uiDurum.Motor3Metin;
            if (lblM4 != null && uiDurum.Motor4Metin != null) lblM4.Text = uiDurum.Motor4Metin;

            // 3. Grafikleri çizdir (ScottPlot 5)
            if (formsPlotXY != null && arayuz.Konum_X_Gecmis.Count > 1)
            {
                formsPlotXY.Plot.Clear();
                var scatter = formsPlotXY.Plot.Add.ScatterLine(arayuz.Konum_X_Gecmis.ToArray(), arayuz.Konum_Y_Gecmis.ToArray());
                scatter.LineStyle.Color = ScottPlot.Colors.Cyan;
                scatter.LineStyle.Width = 2;

                var marker = formsPlotXY.Plot.Add.Marker(uiDurum.Konum_X, uiDurum.Konum_Y);
                marker.MarkerStyle.Shape = ScottPlot.MarkerShape.FilledCircle;
                marker.MarkerStyle.FillColor = ScottPlot.Colors.Red;
                marker.MarkerStyle.Size = 10;

                if (autoTakipXY)
                    formsPlotXY.Plot.Axes.SetLimits(uiDurum.Konum_X - spanXY / 2, uiDurum.Konum_X + spanXY / 2, uiDurum.Konum_Y - spanXY / 2, uiDurum.Konum_Y + spanXY / 2);

                formsPlotXY.Refresh();
            }

            if (formsPlotZ != null && loggerZ != null)
            {
                // Sadece zaman ilerlediğinde grafiğe nokta ekle
                if (gecenZamanSn > lastZamanSn)
                {
                    loggerZ.Add(gecenZamanSn, uiDurum.Konum_Z);
                    lastZamanSn = gecenZamanSn;
                }

                if (autoTakipZ && lastZamanSn >= 0.0)
                {
                    double zoom = (double)nudSpanZ.Value; // Kamera yakınlaştırma uzaklaştırma mantığı (Z ve Zaman için ortak)
                    formsPlotZ.Plot.Axes.SetLimits(
                        gecenZamanSn - (zoom / 2),
                        gecenZamanSn + (zoom / 2),
                        uiDurum.Konum_Z - (zoom / 2),
                        uiDurum.Konum_Z + (zoom / 2)
                    );
                }
                formsPlotZ.Refresh();
            }

            // 4. 3D Paneli Güncelle (Wireframe)
            if (pnlYonelim != null)
            {
                if (lblZaman != null) lblZaman.AutoSize = true;
                pnlYonelim.GosterimReferansSistemi = genelAyarlar.GosterimReferansSistemi;
                pnlYonelim.GosterimDonusSirasi = genelAyarlar.GosterimDonusSirasi;
                pnlYonelim.DurumGuncelle(sistem.GetUyduDurumu().Yonelim);
            }
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                haberlesme.AyarlariGuncelle(genelAyarlar.PortAdi, genelAyarlar.BaudRate);
                sistem.TimeStepMs = genelAyarlar.TimeStepMs;
                sistem.Simulasyonu_Baslat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            sistem.Simulasyonu_Durdur();
        }

        private void Form1_Load(object sender, EventArgs e)
        {




        }
    }
}





