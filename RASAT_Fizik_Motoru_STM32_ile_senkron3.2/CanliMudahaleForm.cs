using System;
using System.Drawing;
using System.Windows.Forms;
using RASAT_Fizik_Motoru_STM32_ile_senkron3._2;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class CanliMudahaleForm : Form
    {
        private Sistem_Router _sistem;
        private TabControl _tabControl;
        private System.Windows.Forms.Timer _guncellemeTimer;

        private Label lblRuzgarXDurum, lblRuzgarYDurum, lblRuzgarZDurum, lblRuzgarRefDurum;
        private Label lblKuvvetXDurum, lblKuvvetYDurum, lblKuvvetZDurum, lblKuvvetRefDurum;
        private Label lblTorkXDurum, lblTorkYDurum, lblTorkZDurum, lblTorkRefDurum;
        private Label lblM1Durum, lblM2Durum, lblM3Durum, lblM4Durum;
        private Label lblM1LimitDurum, lblM2LimitDurum, lblM3LimitDurum, lblM4LimitDurum;

        public CanliMudahaleForm(Sistem_Router sistem)
        {
            _sistem = sistem;
            
            this.Text = "HIL Canlı Müdahale Kumandası (Mühendislik Modu)";
            this.Size = new Size(1000, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.TopMost = true;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point); // Standart font

            _tabControl = new TabControl();
            _tabControl.Dock = DockStyle.Fill;
            this.Controls.Add(_tabControl);

            SekmeCevreselOlustur();
            SekmeMekanikOlustur();
            SekmeDonanimOlustur();
            SekmeSensorlerOlustur();

            _guncellemeTimer = new System.Windows.Forms.Timer();
            _guncellemeTimer.Interval = 200; // Saniyede 5 kez durumu oku
            _guncellemeTimer.Tick += GuncellemeTimer_Tick;
            _guncellemeTimer.Start();
        }

        // Dinamik Sensor Hata Paneli için referanslar
        private ComboBox _cmbSensorSecim;
        private Label _lblBagilHata, _lblMutlakHata, _lblTermalGurultu, _lblDarbeIhtimali, _lblDarbeSiddeti;

        private void GuncellemeTimer_Tick(object sender, EventArgs e)
        {
            Simulasyon_Cevre_Sartlari_t sartlar;
            sartlar = _sistem.GetCevreSartlari();

            if (lblRuzgarXDurum != null) lblRuzgarXDurum.Text = $"Mevcut: {sartlar.Ruzgar_Hizi_m_s.X:F2}";
            if (lblRuzgarYDurum != null) lblRuzgarYDurum.Text = $"Mevcut: {sartlar.Ruzgar_Hizi_m_s.Y:F2}";
            if (lblRuzgarZDurum != null) lblRuzgarZDurum.Text = $"Mevcut: {sartlar.Ruzgar_Hizi_m_s.Z:F2}";
            if (lblRuzgarRefDurum != null) lblRuzgarRefDurum.Text = $"Mevcut: {sartlar.Ruzgar_Hizi_m_s.ReferansSistemi}";

            if (lblKuvvetXDurum != null) lblKuvvetXDurum.Text = $"Mevcut: {sartlar.Harici_Kuvvet_N.X:F1}";
            if (lblKuvvetYDurum != null) lblKuvvetYDurum.Text = $"Mevcut: {sartlar.Harici_Kuvvet_N.Y:F1}";
            if (lblKuvvetZDurum != null) lblKuvvetZDurum.Text = $"Mevcut: {sartlar.Harici_Kuvvet_N.Z:F1}";
            if (lblKuvvetRefDurum != null) lblKuvvetRefDurum.Text = $"Mevcut: {sartlar.Harici_Kuvvet_N.ReferansSistemi}";

            if (lblTorkXDurum != null) lblTorkXDurum.Text = $"Mevcut: {sartlar.Harici_Tork_Nm.X:F3}";
            if (lblTorkYDurum != null) lblTorkYDurum.Text = $"Mevcut: {sartlar.Harici_Tork_Nm.Y:F3}";
            if (lblTorkZDurum != null) lblTorkZDurum.Text = $"Mevcut: {sartlar.Harici_Tork_Nm.Z:F3}";
            if (lblTorkRefDurum != null) lblTorkRefDurum.Text = $"Mevcut: {sartlar.Harici_Tork_Nm.ReferansSistemi}";

            if (lblM1Durum != null) lblM1Durum.Text = $"Mevcut: %{sartlar.Motor_1_Verim_Carpani * 100:F1}";
            if (lblM2Durum != null) lblM2Durum.Text = $"Mevcut: %{sartlar.Motor_2_Verim_Carpani * 100:F1}";
            if (lblM3Durum != null) lblM3Durum.Text = $"Mevcut: %{sartlar.Motor_3_Verim_Carpani * 100:F1}";
            if (lblM4Durum != null) lblM4Durum.Text = $"Mevcut: %{sartlar.Motor_4_Verim_Carpani * 100:F1}";

            if (lblM1LimitDurum != null) lblM1LimitDurum.Text = $"Mevcut Limit: %{sartlar.Motor_1_Maks_Guc_Siniri * 100:F1}";
            if (lblM2LimitDurum != null) lblM2LimitDurum.Text = $"Mevcut Limit: %{sartlar.Motor_2_Maks_Guc_Siniri * 100:F1}";
            if (lblM3LimitDurum != null) lblM3LimitDurum.Text = $"Mevcut Limit: %{sartlar.Motor_3_Maks_Guc_Siniri * 100:F1}";
            if (lblM4LimitDurum != null) lblM4LimitDurum.Text = $"Mevcut Limit: %{sartlar.Motor_4_Maks_Guc_Siniri * 100:F1}";
            
            // Dinamik Sensör Hata Durumları
            if (_cmbSensorSecim != null && _cmbSensorSecim.SelectedIndex >= 0)
            {
                OlcumHataProfili p = SeciliProfiliGetir();
                if (p != null)
                {
                    if (_lblBagilHata != null) _lblBagilHata.Text = $"Mevcut: {p.BagilHataCarpani:F2}";
                    if (_lblMutlakHata != null) _lblMutlakHata.Text = $"Mevcut: {p.MutlakHata:F2}";
                    if (_lblTermalGurultu != null) _lblTermalGurultu.Text = $"Mevcut: {p.TermalGurultuStdDev:F2}";
                    if (_lblDarbeIhtimali != null) _lblDarbeIhtimali.Text = $"Mevcut: {p.DarbeIhtimaliPct:F2}";
                    if (_lblDarbeSiddeti != null) _lblDarbeSiddeti.Text = $"Mevcut: {p.DarbeSiddeti:F2}";
                }
            }
        }

        private OlcumHataProfili SeciliProfiliGetir()
        {
            if (_cmbSensorSecim == null) return null;
            string secim = _cmbSensorSecim.SelectedItem?.ToString();
            switch (secim)
            {
                case "IMU - İvmeölçer X": return Sensor_Jeneratoru_Router.IMU.AccX;
                case "IMU - İvmeölçer Y": return Sensor_Jeneratoru_Router.IMU.AccY;
                case "IMU - İvmeölçer Z": return Sensor_Jeneratoru_Router.IMU.AccZ;
                case "IMU - Jiroskop X": return Sensor_Jeneratoru_Router.IMU.GyroX;
                case "IMU - Jiroskop Y": return Sensor_Jeneratoru_Router.IMU.GyroY;
                case "IMU - Jiroskop Z": return Sensor_Jeneratoru_Router.IMU.GyroZ;
                case "IMU - Manyetometre X": return Sensor_Jeneratoru_Router.IMU.MagX;
                case "IMU - Manyetometre Y": return Sensor_Jeneratoru_Router.IMU.MagY;
                case "IMU - Manyetometre Z": return Sensor_Jeneratoru_Router.IMU.MagZ;
                case "Barometre - Basınç": return Sensor_Jeneratoru_Router.Baro.Basinc;
                case "Barometre - Sıcaklık": return Sensor_Jeneratoru_Router.Baro.Sicaklik;
                case "GPS - Enlem": return Sensor_Jeneratoru_Router.GPS.Enlem;
                case "GPS - Boylam": return Sensor_Jeneratoru_Router.GPS.Boylam;
                case "GPS - İrtifa": return Sensor_Jeneratoru_Router.GPS.Irtifa;
                case "GPS - Yatay Hız": return Sensor_Jeneratoru_Router.GPS.Yatay_Hiz;
                case "Güç - Voltaj": return Sensor_Jeneratoru_Router.Guc.Voltaj;
                case "Güç - Akım": return Sensor_Jeneratoru_Router.Guc.Akim;
                default: return null;
            }
        }

        private void SekmeCevreselOlustur()
        {
            TabPage tp = new TabPage("Çevresel (Rüzgar)");
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            FlowLayoutPanel flp = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true };
            
            NumericUpDown nudX, nudY, nudZ;
            flp.Controls.Add(HassasGirdiOlustur("Rüzgar X (Doğu m/s):", 0, out lblRuzgarXDurum, out nudX, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Ruzgar_Hizi_m_s.X = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            flp.Controls.Add(HassasGirdiOlustur("Rüzgar Y (Kuzey m/s):", 0, out lblRuzgarYDurum, out nudY, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Ruzgar_Hizi_m_s.Y = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            flp.Controls.Add(HassasGirdiOlustur("Rüzgar Z (Yukarı m/s):", 0, out lblRuzgarZDurum, out nudZ, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Ruzgar_Hizi_m_s.Z = val; _sistem.CevreSartlariniGuncelle(s);
            }));

            GroupBox gbAkilliVektor = new GroupBox() { Text = "Akıllı Vektör Aracı", Dock = DockStyle.Fill, Margin = new Padding(10) };
            AkilliVektorAraci vecRuzgar = new AkilliVektorAraci() { Dock = DockStyle.Fill, MaxLimit = 100.0, KordinatSistemi = Kordinat_Sistemi_t.DUNYA_ENU };
            gbAkilliVektor.Controls.Add(vecRuzgar);
            
            bool isUpdating = false;
            EventHandler onManualChange = (s, e) => {
                if (isUpdating) return;
                isUpdating = true;
                vecRuzgar.DegerAta((double)nudX.Value, (double)nudY.Value, (double)nudZ.Value, false);
                isUpdating = false;
            };
            nudX.ValueChanged += onManualChange;
            nudY.ValueChanged += onManualChange;
            nudZ.ValueChanged += onManualChange;

            vecRuzgar.DegerDegisti += (v) => {
                if (isUpdating) return;
                isUpdating = true;
                nudX.Value = (decimal)v.X;
                nudY.Value = (decimal)v.Y;
                nudZ.Value = (decimal)v.Z;
                isUpdating = false;
            };
            
            System.Windows.Forms.Timer tmrRuzgar = null;
            vecRuzgar.UygulaIstendi += (val, sure) => {
                var s = _sistem.GetCevreSartlari();
                s.Ruzgar_Hizi_m_s = val;
                _sistem.CevreSartlariniGuncelle(s);
                
                if (tmrRuzgar != null) { tmrRuzgar.Stop(); tmrRuzgar.Dispose(); tmrRuzgar = null; }
                if (sure > 0) {
                    tmrRuzgar = new System.Windows.Forms.Timer() { Interval = sure };
                    tmrRuzgar.Tick += (ts, te) => {
                        var s2 = _sistem.GetCevreSartlari();
                        s2.Ruzgar_Hizi_m_s = new Vektor_t(0, 0, 0, val.ReferansSistemi);
                        _sistem.CevreSartlariniGuncelle(s2);
                        vecRuzgar.DegerAta(0, 0, 0, true);
                        if (tmrRuzgar != null) { tmrRuzgar.Stop(); tmrRuzgar.Dispose(); tmrRuzgar = null; }
                    };
                    tmrRuzgar.Start();
                }
            };
            
            tlp.Controls.Add(flp, 0, 0);
            tlp.Controls.Add(gbAkilliVektor, 0, 1);

            tp.Controls.Add(tlp);
            _tabControl.TabPages.Add(tp);
        }

        private void SekmeMekanikOlustur()
        {
            TabPage tp = new TabPage("Mekanik (Kuvvet & Tork)");
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // Kuvvet (Forces)
            GroupBox gbKuvvet = new GroupBox() { Text = "Harici Kuvvet (N)", Dock = DockStyle.Fill, Margin = new Padding(10) };
            FlowLayoutPanel flpKuvvet = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true, WrapContents = false };
            
            NumericUpDown nKx, nKy, nKz;
            flpKuvvet.Controls.Add(HassasGirdiOlustur("Kuvvet X (N):", 0, out lblKuvvetXDurum, out nKx, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Harici_Kuvvet_N.X = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            flpKuvvet.Controls.Add(HassasGirdiOlustur("Kuvvet Y (N):", 0, out lblKuvvetYDurum, out nKy, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Harici_Kuvvet_N.Y = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            flpKuvvet.Controls.Add(HassasGirdiOlustur("Kuvvet Z (N):", 0, out lblKuvvetZDurum, out nKz, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Harici_Kuvvet_N.Z = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            gbKuvvet.Controls.Add(flpKuvvet);

            GroupBox gbVecKuvvet = new GroupBox() { Text = "Akıllı Vektör Aracı (Kuvvet)", Dock = DockStyle.Fill, Margin = new Padding(10) };
            AkilliVektorAraci vecKuvvet = new AkilliVektorAraci() { Dock = DockStyle.Fill, MaxLimit = 100.0, KordinatSistemi = Kordinat_Sistemi_t.BODY_NED };
            gbVecKuvvet.Controls.Add(vecKuvvet);
            
            bool isUpdKuvvet = false;
            EventHandler onManKuvvet = (s, e) => {
                if (isUpdKuvvet) return;
                isUpdKuvvet = true;
                vecKuvvet.DegerAta((double)nKx.Value, (double)nKy.Value, (double)nKz.Value, false);
                isUpdKuvvet = false;
            };
            nKx.ValueChanged += onManKuvvet;
            nKy.ValueChanged += onManKuvvet;
            nKz.ValueChanged += onManKuvvet;
            
            vecKuvvet.DegerDegisti += (v) => {
                if (isUpdKuvvet) return;
                isUpdKuvvet = true;
                nKx.Value = (decimal)v.X;
                nKy.Value = (decimal)v.Y;
                nKz.Value = (decimal)v.Z;
                isUpdKuvvet = false;
            };

            // Tork (Moments)
            GroupBox gbTork = new GroupBox() { Text = "Harici Tork (Nm)", Dock = DockStyle.Fill, Margin = new Padding(10) };
            FlowLayoutPanel flpTork = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true, WrapContents = false };
            
            NumericUpDown nTx, nTy, nTz;
            flpTork.Controls.Add(HassasGirdiOlustur("Tork X (Roll - Nm):", 0, out lblTorkXDurum, out nTx, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Harici_Tork_Nm.X = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            flpTork.Controls.Add(HassasGirdiOlustur("Tork Y (Pitch - Nm):", 0, out lblTorkYDurum, out nTy, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Harici_Tork_Nm.Y = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            flpTork.Controls.Add(HassasGirdiOlustur("Tork Z (Yaw - Nm):", 0, out lblTorkZDurum, out nTz, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Harici_Tork_Nm.Z = val; _sistem.CevreSartlariniGuncelle(s);
            }));
            gbTork.Controls.Add(flpTork);
            
            GroupBox gbVecTork = new GroupBox() { Text = "Akıllı Vektör Aracı (Tork)", Dock = DockStyle.Fill, Margin = new Padding(10) };
            AkilliVektorAraci vecTork = new AkilliVektorAraci() { Dock = DockStyle.Fill, MaxLimit = 100.0, KordinatSistemi = Kordinat_Sistemi_t.BODY_NED };
            gbVecTork.Controls.Add(vecTork);
            
            bool isUpdTork = false;
            EventHandler onManTork = (s, e) => {
                if (isUpdTork) return;
                isUpdTork = true;
                vecTork.DegerAta((double)nTx.Value, (double)nTy.Value, (double)nTz.Value, false);
                isUpdTork = false;
            };
            nTx.ValueChanged += onManTork;
            nTy.ValueChanged += onManTork;
            nTz.ValueChanged += onManTork;
            
            vecTork.DegerDegisti += (v) => {
                if (isUpdTork) return;
                isUpdTork = true;
                nTx.Value = (decimal)v.X;
                nTy.Value = (decimal)v.Y;
                nTz.Value = (decimal)v.Z;
                isUpdTork = false;
            };

            System.Windows.Forms.Timer tmrKuvvet = null;
            vecKuvvet.UygulaIstendi += (val, sure) => {
                var s = _sistem.GetCevreSartlari();
                s.Harici_Kuvvet_N = val;
                _sistem.CevreSartlariniGuncelle(s);
                
                if (tmrKuvvet != null) { tmrKuvvet.Stop(); tmrKuvvet.Dispose(); tmrKuvvet = null; }
                if (sure > 0) {
                    tmrKuvvet = new System.Windows.Forms.Timer() { Interval = sure };
                    tmrKuvvet.Tick += (ts, te) => {
                        var s2 = _sistem.GetCevreSartlari();
                        s2.Harici_Kuvvet_N = new Vektor_t(0, 0, 0, val.ReferansSistemi);
                        _sistem.CevreSartlariniGuncelle(s2);
                        vecKuvvet.DegerAta(0, 0, 0, true);
                        if (tmrKuvvet != null) { tmrKuvvet.Stop(); tmrKuvvet.Dispose(); tmrKuvvet = null; }
                    };
                    tmrKuvvet.Start();
                }
            };

            System.Windows.Forms.Timer tmrTork = null;
            vecTork.UygulaIstendi += (val, sure) => {
                var s = _sistem.GetCevreSartlari();
                s.Harici_Tork_Nm = val;
                _sistem.CevreSartlariniGuncelle(s);
                
                if (tmrTork != null) { tmrTork.Stop(); tmrTork.Dispose(); tmrTork = null; }
                if (sure > 0) {
                    tmrTork = new System.Windows.Forms.Timer() { Interval = sure };
                    tmrTork.Tick += (ts, te) => {
                        var s2 = _sistem.GetCevreSartlari();
                        s2.Harici_Tork_Nm = new Vektor_t(0, 0, 0, val.ReferansSistemi);
                        _sistem.CevreSartlariniGuncelle(s2);
                        vecTork.DegerAta(0, 0, 0, true);
                        if (tmrTork != null) { tmrTork.Stop(); tmrTork.Dispose(); tmrTork = null; }
                    };
                    tmrTork.Start();
                }
            };

            tlp.Controls.Add(gbKuvvet, 0, 0);
            tlp.Controls.Add(gbVecKuvvet, 1, 0);
            tlp.Controls.Add(gbTork, 0, 1);
            tlp.Controls.Add(gbVecTork, 1, 1);

            tp.Controls.Add(tlp);
            _tabControl.TabPages.Add(tp);
        }

        private void SekmeDonanimOlustur()
        {
            TabPage tp = new TabPage("Donanım (Motorlar)");
            FlowLayoutPanel flp = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true };

            flp.Controls.Add(HassasGirdiOlustur("M1 Verim (%):", 100, out lblM1Durum, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Motor_1_Verim_Carpani = val / 100.0; _sistem.CevreSartlariniGuncelle(s);
            }, 0, 100));
            flp.Controls.Add(HassasGirdiOlustur("M2 Verim (%):", 100, out lblM2Durum, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Motor_2_Verim_Carpani = val / 100.0; _sistem.CevreSartlariniGuncelle(s);
            }, 0, 100));
            flp.Controls.Add(HassasGirdiOlustur("M3 Verim (%):", 100, out lblM3Durum, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Motor_3_Verim_Carpani = val / 100.0; _sistem.CevreSartlariniGuncelle(s);
            }, 0, 100));
            flp.Controls.Add(HassasGirdiOlustur("M4 Verim (%):", 100, out lblM4Durum, (val) => {
                var s = _sistem.GetCevreSartlari(); s.Motor_4_Verim_Carpani = val / 100.0; _sistem.CevreSartlariniGuncelle(s);
            }, 0, 100));

            tp.Controls.Add(flp);
            _tabControl.TabPages.Add(tp);
        }

        private void SekmeSensorlerOlustur()
        {
            TabPage tp = new TabPage("Sensör Hataları");
            FlowLayoutPanel flp = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true, WrapContents = false };

            // Haberleşme Kopması Grubu
            GroupBox gbKopma = new GroupBox() { Text = "Sensör Haberleşme Kopması", AutoSize = true, Margin = new Padding(10) };
            FlowLayoutPanel flpKopma = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false };
            
            flpKopma.Controls.Add(SureliCheckBoxOlustur("IMU Tamamen Kopsun", (val) => { Sensor_Jeneratoru_Router.IMU.IletisimKoptu = val; }));
            flpKopma.Controls.Add(SureliCheckBoxOlustur("Barometre Kopsun", (val) => { Sensor_Jeneratoru_Router.Baro.IletisimKoptu = val; }));
            flpKopma.Controls.Add(SureliCheckBoxOlustur("GPS Kopsun", (val) => { Sensor_Jeneratoru_Router.GPS.IletisimKoptu = val; }));
            
            gbKopma.Controls.Add(flpKopma);
            flp.Controls.Add(gbKopma);

            // Ölçüm Hata Profilleri Grubu (Gelişmiş Panel)
            GroupBox gbProfiller = new GroupBox() { Text = "Ölçüm Hata Profilleri (Detaylı)", AutoSize = true, Margin = new Padding(10) };
            FlowLayoutPanel flpProfiller = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false };

            FlowLayoutPanel pnlCombo = new FlowLayoutPanel() { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(5) };
            pnlCombo.Controls.Add(new Label() { Text = "Hedef Sensör Ekseni:", AutoSize = false, Size = new Size(160, 30), TextAlign = ContentAlignment.MiddleLeft });
            
            _cmbSensorSecim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Size = new Size(250, 30), Margin = new Padding(3, 5, 3, 3) };
            _cmbSensorSecim.Items.AddRange(new string[] {
                "IMU - İvmeölçer X", "IMU - İvmeölçer Y", "IMU - İvmeölçer Z",
                "IMU - Jiroskop X", "IMU - Jiroskop Y", "IMU - Jiroskop Z",
                "IMU - Manyetometre X", "IMU - Manyetometre Y", "IMU - Manyetometre Z",
                "Barometre - Basınç", "Barometre - Sıcaklık",
                "GPS - Enlem", "GPS - Boylam", "GPS - İrtifa", "GPS - Yatay Hız",
                "Güç - Voltaj", "Güç - Akım"
            });
            _cmbSensorSecim.SelectedIndex = 0;
            pnlCombo.Controls.Add(_cmbSensorSecim);
            flpProfiller.Controls.Add(pnlCombo);

            // Parametre Ayarları
            flpProfiller.Controls.Add(HassasGirdiOlustur("Bağıl Hata Çarpanı (Scale):", 1.0, out _lblBagilHata, (val) => {
                var p = SeciliProfiliGetir(); if (p != null) p.BagilHataCarpani = val;
            }, -1000, 1000));
            
            flpProfiller.Controls.Add(HassasGirdiOlustur("Mutlak Hata (Bias/Offset):", 0.0, out _lblMutlakHata, (val) => {
                var p = SeciliProfiliGetir(); if (p != null) p.MutlakHata = val;
            }));
            
            flpProfiller.Controls.Add(HassasGirdiOlustur("Termal Gürültü StdDev:", 0.0, out _lblTermalGurultu, (val) => {
                var p = SeciliProfiliGetir(); if (p != null) p.TermalGurultuStdDev = val;
            }, 0, 10000));
            
            flpProfiller.Controls.Add(HassasGirdiOlustur("Darbe İhtimali (%):", 0.0, out _lblDarbeIhtimali, (val) => {
                var p = SeciliProfiliGetir(); if (p != null) p.DarbeIhtimaliPct = val / 100.0;
            }, 0, 100));
            
            flpProfiller.Controls.Add(HassasGirdiOlustur("Darbe Şiddeti (Spike N):", 0.0, out _lblDarbeSiddeti, (val) => {
                var p = SeciliProfiliGetir(); if (p != null) p.DarbeSiddeti = val;
            }));

            gbProfiller.Controls.Add(flpProfiller);
            flp.Controls.Add(gbProfiller);

            tp.Controls.Add(flp);
            _tabControl.TabPages.Add(tp);
        }

        // Helper UI method for Engineering Input (DPI-Aware & Duration Support)
        private FlowLayoutPanel HassasGirdiOlustur(string labelText, double defaultVal, out Label durumLabel, Action<double> onUygula, decimal min = -10000, decimal max = 10000)
        {
            return HassasGirdiOlustur(labelText, defaultVal, out durumLabel, out _, onUygula, min, max);
        }

        private FlowLayoutPanel HassasGirdiOlustur(string labelText, double defaultVal, out Label durumLabel, out NumericUpDown nudOut, Action<double> onUygula, decimal min = -10000, decimal max = 10000)
        {
            return HassasGirdiOlustur(labelText, defaultVal, out durumLabel, out nudOut, out _, onUygula, min, max);
        }

        private FlowLayoutPanel HassasGirdiOlustur(string labelText, double defaultVal, out Label durumLabel, out NumericUpDown nudOut, out NumericUpDown nudSureOut, Action<double> onUygula, decimal min = -10000, decimal max = 10000)
        {
            FlowLayoutPanel p = new FlowLayoutPanel() { 
                FlowDirection = FlowDirection.LeftToRight, 
                AutoSize = true, 
                WrapContents = false,
                Margin = new Padding(5) 
            };
            
            Label l = new Label() { 
                Text = labelText, 
                AutoSize = false, 
                Size = new Size(135, 30), 
                TextAlign = ContentAlignment.MiddleLeft 
            };
            
            NumericUpDown nud = new NumericUpDown() { 
                Minimum = min, Maximum = max, 
                DecimalPlaces = 2, Increment = 0.1M,
                Value = (decimal)defaultVal, 
                Size = new Size(70, 30),
                Margin = new Padding(3, 5, 3, 3)
            };
            nudOut = nud;
            nudOut = nud;

            Label lSure = new Label() { Text = "Süre(ms):", AutoSize = true, Padding = new Padding(10, 6, 0, 0) };
            NumericUpDown nudSure = new NumericUpDown() { 
                Minimum = 0, Maximum = 60000, DecimalPlaces = 0, Increment = 100M, Value = 0, 
                Size = new Size(60, 30), Margin = new Padding(3, 5, 3, 3)
            };
            nudSureOut = nudSure;
            
            Button btnUygula = new Button() { Text = "Uygula", AutoSize = true, Margin = new Padding(10, 3, 3, 3) };
            Button btnSifirla = new Button() { Text = "Sıfırla", AutoSize = true, Margin = new Padding(3) };
            
            Label lblMevcut = new Label() { 
                Text = "Mevcut: -", 
                AutoSize = true, 
                ForeColor = Color.DarkBlue, 
                Padding = new Padding(15, 6, 0, 0) 
            };
            durumLabel = lblMevcut;

            System.Windows.Forms.Timer aktifTimer = null;

            btnUygula.Click += (s, e) => { 
                onUygula((double)nud.Value); 

                if (aktifTimer != null) { aktifTimer.Stop(); aktifTimer.Dispose(); aktifTimer = null; }

                int sure = (int)nudSure.Value;
                if (sure > 0)
                {
                    aktifTimer = new System.Windows.Forms.Timer() { Interval = sure };
                    aktifTimer.Tick += (ts, te) => {
                        onUygula(defaultVal);
                        if (aktifTimer != null) { aktifTimer.Stop(); aktifTimer.Dispose(); aktifTimer = null; }
                    };
                    aktifTimer.Start();
                }
            };
            
            btnSifirla.Click += (s, e) => { 
                if (aktifTimer != null) { aktifTimer.Stop(); aktifTimer.Dispose(); aktifTimer = null; }
                nud.Value = (decimal)defaultVal; 
                onUygula(defaultVal); 
            };

            p.Controls.AddRange(new Control[] { l, nud, lSure, nudSure, btnUygula, btnSifirla, lblMevcut });
            return p;
        }

        // Helper UI method for Duration Checkboxes
        private FlowLayoutPanel SureliCheckBoxOlustur(string text, Action<bool> onChange)
        {
            FlowLayoutPanel p = new FlowLayoutPanel() { 
                FlowDirection = FlowDirection.LeftToRight, 
                AutoSize = true, WrapContents = false, Margin = new Padding(5) 
            };
            CheckBox chk = new CheckBox() { Text = text, AutoSize = false, Size = new Size(200, 30), Margin = new Padding(10, 4, 3, 3) };
            
            Label lSure = new Label() { Text = "Süre(ms):", AutoSize = true, Padding = new Padding(10, 8, 0, 0) };
            NumericUpDown nudSure = new NumericUpDown() { Minimum = 0, Maximum = 60000, DecimalPlaces = 0, Increment = 100M, Value = 0, Size = new Size(60, 30), Margin = new Padding(3, 5, 3, 3) };
            
            System.Windows.Forms.Timer aktifTimer = null;
            
            chk.CheckedChanged += (s, e) => {
                onChange(chk.Checked);
                
                if (aktifTimer != null) { aktifTimer.Stop(); aktifTimer.Dispose(); aktifTimer = null; }
                
                if (chk.Checked && nudSure.Value > 0)
                {
                    aktifTimer = new System.Windows.Forms.Timer() { Interval = (int)nudSure.Value };
                    aktifTimer.Tick += (ts, te) => {
                        chk.Checked = false; // Tekrar onChange(false) tetikler
                    };
                    aktifTimer.Start();
                }
            };
            
            p.Controls.AddRange(new Control[] { chk, lSure, nudSure });
            return p;
        }



        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_guncellemeTimer != null)
            {
                _guncellemeTimer.Stop();
                _guncellemeTimer.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}










