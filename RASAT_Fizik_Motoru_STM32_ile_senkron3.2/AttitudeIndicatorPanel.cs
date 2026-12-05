using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    /// <summary>
    /// Uydunun yönelim durumunu, uydunun tepe noktasının (body +Z) yatay düzleme
    /// dikey izdüşümü olarak gösteren özel çizim kontrolü.
    ///
    /// ÇALIŞMA PRENSİBİ (3D İzdüşüm Modeli):
    /// 
    /// Bir 3D programda silindire tepeden bakıyorsunuz. Silindirin üst dairesinin
    /// merkezinin ekrandaki konumu = İMLEÇ KONUMU. Dairenin kenarındaki çentik
    /// (kuzeye bakan uç) = İMLECİN DÖNÜŞÜ. Silindir yana yatınca elips olan
    /// daireyi tekrar daireye açıp çentiğin yerini koruyorsunuz.
    ///
    /// MATEMATİK:
    /// 1. Body Z ekseni (0,0,1) kuaterniyon ile dünya eksenine çevrilir → (wx, wy, wz)
    /// 2. İmleç konumu: Roll = asin(wx)°, Pitch = asin(wy)° (linear ölçekle piksel)
    /// 3. Renk: wz ≥ 0 → Mavi (üst yarım küre), wz < 0 → Kırmızı (alt yarım küre)
    /// 4. Body Y ekseni (0,1,0) kuaterniyon ile dünya eksenine çevrilir → (fx, fy, _)
    /// 5. Çentik açısı: atan2(fx, fy) derece (Kuzeyden saat yönüne)
    ///
    /// EKSEN TANIMLAMALARI:
    /// - Yatay eksen: Roll (°)  — Y ekseni etrafında dönüş
    /// - Dikey eksen: Pitch (°) — X ekseni etrafında dönüş (yukarı = pozitif)
    /// - Çentik dönüşü: Heading — Z ekseni etrafında dönüş
    /// </summary>
    public class AttitudeIndicatorPanel : Panel
    {
        // --- İzdüşüm Değerleri (UI thread'den güncellenir) ---
        private double _rollDeg = 0;      // Yatay konum (derece)
        private double _pitchDeg = 0;     // Dikey konum (derece)
        private bool _ustYarimKure = true; // Üst yarım kürede mi?
        private double _centikAcisiDeg = 0; // Çentik açısı (Kuzeyden CW, derece)

        // --- Görsel Sabitler ---
        private const int GRID_STEP_DEG = 15;       // Grid aralığı (derece)
        private const int MAX_RANGE_DEG = 90;        // Göstergenin kapsadığı açı aralığı (±90)
        private const int CURSOR_SIZE = 18;          // Çarpı işaretinin kol uzunluğu (piksel)
        private const int NOTCH_SIZE = 8;            // Çentiğin boyutu (piksel)

        // --- Kalemler ve Fırçalar (Performans için önbellekleme) ---
        private readonly Pen _gridPen = new Pen(Color.FromArgb(60, 100, 100, 100), 1f);
        private readonly Pen _axisPen = new Pen(Color.FromArgb(120, 180, 180, 180), 1f);
        private readonly Pen _borderPen = new Pen(Color.FromArgb(100, 80, 200, 255), 2f);
        private readonly Font _labelFont = new Font("Segoe UI", 7.5f, FontStyle.Regular);
        private readonly Font _titleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Font _valueFont = new Font("Consolas", 8f, FontStyle.Bold);
        private readonly Brush _labelBrush = new SolidBrush(Color.FromArgb(180, 180, 180));
        private readonly Brush _titleBrush = new SolidBrush(Color.FromArgb(200, 200, 200));
        private readonly Brush _bgBrush = new SolidBrush(Color.FromArgb(20, 20, 25));
        private readonly Color _upperColor = Color.FromArgb(60, 160, 255);   // Mavi (üst yarım küre)
        private readonly Color _lowerColor = Color.FromArgb(255, 70, 70);    // Kırmızı (alt yarım küre)

        public AttitudeIndicatorPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = Color.FromArgb(20, 20, 25);
        }

        /// <summary>
        /// Uydunun yönelimini 3D izdüşüm modeline göre günceller.
        /// 
        /// Parametreler:
        ///   tepeX, tepeY, tepeZ: Body Z ekseni (0,0,1) kuaterniyonla dünyaya çevrilmiş hali.
        ///   onX, onY:           Body Y ekseni (0,1,0) kuaterniyonla dünyaya çevrilmiş halinin XY bileşenleri.
        /// </summary>
        public void IzdusumuGuncelle(double tepeX, double tepeY, double tepeZ, double onX, double onY)
        {
            // İmleç konumu: asin ile projeksiyondan açıya dönüştür (°)
            _rollDeg = Math.Asin(Math.Max(-1.0, Math.Min(1.0, tepeX))) * (180.0 / Math.PI);
            _pitchDeg = Math.Asin(Math.Max(-1.0, Math.Min(1.0, tepeY))) * (180.0 / Math.PI);

            // Yarım küre tespiti
            _ustYarimKure = tepeZ >= 0;

            // Çentik açısı: Kuzeyden (Y+) saat yönüne ölçülen heading açısı
            _centikAcisiDeg = Math.Atan2(onX, onY) * (180.0 / Math.PI);

            this.Invalidate(); // Paint eventini tetikle
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Arka plan
            g.FillRectangle(_bgBrush, 0, 0, w, h);

            // Çizim alanı hesabı
            int margin = 35;
            int titleMargin = 32;
            int bottomMargin = 40;
            int plotSize = Math.Min(w - 2 * margin, h - titleMargin - bottomMargin);
            if (plotSize < 20) return;

            int cx = w / 2;                                     // Orijin merkez X
            int cy = titleMargin + (h - titleMargin - bottomMargin) / 2; // Orijin merkez Y

            double scale = plotSize / (2.0 * MAX_RANGE_DEG);    // piksel/derece (lineer)
            int extent = (int)(MAX_RANGE_DEG * scale);

            // ======================= 1. GRID ÇİZGİLERİ =======================
            for (int deg = -MAX_RANGE_DEG; deg <= MAX_RANGE_DEG; deg += GRID_STEP_DEG)
            {
                if (deg == 0) continue;
                int px = cx + (int)(deg * scale);
                int py = cy - (int)(deg * scale); // Y ters: pozitif derece = yukarı

                // Dikey grid çizgisi
                g.DrawLine(_gridPen, px, cy - extent, px, cy + extent);
                // Yatay grid çizgisi
                g.DrawLine(_gridPen, cx - extent, py, cx + extent, py);
            }

            // ======================= 2. ANA EKSENLER =======================
            // Yatay eksen (Roll)
            g.DrawLine(_axisPen, cx - extent, cy, cx + extent, cy);
            // Dikey eksen (Pitch)
            g.DrawLine(_axisPen, cx, cy - extent, cx, cy + extent);

            // Eksen etiketleri
            string rollLabel = "← Roll (°) →";
            SizeF rlSize = g.MeasureString(rollLabel, _labelFont);
            g.DrawString(rollLabel, _labelFont, _labelBrush, cx - rlSize.Width / 2, cy + extent + 2);

            string pitchLabel = "Pitch (°)";
            SizeF plSize = g.MeasureString(pitchLabel, _labelFont);
            g.DrawString(pitchLabel, _labelFont, _labelBrush, cx + extent + 4, cy - plSize.Height / 2);

            // Sayısal tick işaretleri (30'ar derece)
            for (int deg = -MAX_RANGE_DEG; deg <= MAX_RANGE_DEG; deg += 30)
            {
                if (deg == 0) continue;
                int px = cx + (int)(deg * scale);
                int py = cy - (int)(deg * scale); // Y ters

                // Roll ekseni tick
                g.DrawLine(_axisPen, px, cy - 3, px, cy + 3);
                string rtxt = deg.ToString();
                SizeF rsz = g.MeasureString(rtxt, _labelFont);
                g.DrawString(rtxt, _labelFont, _labelBrush, px - rsz.Width / 2, cy + 5);

                // Pitch ekseni tick (pozitif = yukarı)
                g.DrawLine(_axisPen, cx - 3, py, cx + 3, py);
                string ptxt = deg.ToString();
                SizeF psz = g.MeasureString(ptxt, _labelFont);
                g.DrawString(ptxt, _labelFont, _labelBrush, cx + 5, py - psz.Height / 2);
            }

            // Orijin işareti
            g.DrawString("0", _labelFont, _labelBrush, cx + 4, cy + 4);

            // ================ 3. İMLEÇ POZİSYONU HESAPLAMA ================
            // Konum doğrusal: derece × ölçek = piksel
            // Y ekseni ters: pozitif pitch = yukarı (ekranY azalır)
            float cursorX = (float)(cx + _rollDeg * scale);
            float cursorY = (float)(cy - _pitchDeg * scale);

            // Sınırların dışına çıkmayı engelle
            cursorX = Math.Max(cx - extent, Math.Min(cx + extent, cursorX));
            cursorY = Math.Max(cy - extent, Math.Min(cy + extent, cursorY));

            // ================ 4. RENK SEÇİMİ ================
            Color cursorColor = _ustYarimKure ? _upperColor : _lowerColor;
            Pen cursorPen = new Pen(cursorColor, 2.5f);
            Brush cursorBrush = new SolidBrush(cursorColor);

            // ================ 5. ÇARPI İMLECİ ÇİZİMİ (ÇENTİK DÖNÜŞÜ İLE) ================
            GraphicsState state = g.Save();
            g.TranslateTransform(cursorX, cursorY);
            // Çentik açısı: Kuzeyden CW, GDI de CW pozitif → doğrudan kullan
            g.RotateTransform((float)_centikAcisiDeg);

            // 4 kollu çarpı işareti
            g.DrawLine(cursorPen, 0, -CURSOR_SIZE, 0, CURSOR_SIZE);   // Dikey kol
            g.DrawLine(cursorPen, -CURSOR_SIZE, 0, CURSOR_SIZE, 0);   // Yatay kol

            // Çentik (ok ucu) — yukarı yönde (Ön taraf)
            PointF[] notch = new PointF[]
            {
                new PointF(0, -(CURSOR_SIZE + 2)),
                new PointF(NOTCH_SIZE, -(CURSOR_SIZE - NOTCH_SIZE)),
                new PointF(-NOTCH_SIZE, -(CURSOR_SIZE - NOTCH_SIZE)),
            };
            g.FillPolygon(cursorBrush, notch);

            // Merkez nokta
            g.FillEllipse(cursorBrush, -3, -3, 6, 6);

            g.Restore(state);

            // ================ 6. SAYISAL DEĞER GÖSTERİMİ ================
            string info = $"R: {_rollDeg:+0.0;-0.0}°  P: {_pitchDeg:+0.0;-0.0}°  Hdg: {_centikAcisiDeg:+0.0;-0.0}°";
            SizeF infoSize = g.MeasureString(info, _valueFont);
            float infoX = cx - infoSize.Width / 2;
            float infoY = cy + extent + 18;
            g.DrawString(info, _valueFont, cursorBrush, infoX, infoY);

            // Başlık
            string title = "YÖNELİM GÖSTERGESİ";
            SizeF titleSize = g.MeasureString(title, _titleFont);
            g.DrawString(title, _titleFont, _titleBrush, cx - titleSize.Width / 2, 2);

            // Yarım küre göstergesi
            string hemisphere = _ustYarimKure ? "▲ ÜST YARIM KÜRE" : "▼ ALT YARIM KÜRE";
            SizeF hSize = g.MeasureString(hemisphere, _labelFont);
            g.DrawString(hemisphere, _labelFont, cursorBrush, cx - hSize.Width / 2, 2 + titleSize.Height + 1);

            // Çerçeve
            g.DrawRectangle(_borderPen, 1, 1, w - 3, h - 3);

            // Temizlik
            cursorPen.Dispose();
            cursorBrush.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _gridPen?.Dispose();
                _axisPen?.Dispose();
                _borderPen?.Dispose();
                _labelFont?.Dispose();
                _titleFont?.Dispose();
                _valueFont?.Dispose();
                _labelBrush?.Dispose();
                _titleBrush?.Dispose();
                _bgBrush?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}


