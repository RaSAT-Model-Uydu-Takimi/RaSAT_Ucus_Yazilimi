using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class AkilliVektorAraci : UserControl
    {
        private double _x = 0;
        private double _y = 0;
        private double _z = 0;
        private double _maxLimit = 100.0;
        
        public event Action<Vektor_t> DegerDegisti;
        public event Action<Vektor_t, int> UygulaIstendi;
        
        private Kordinat_Sistemi_t _kordinatSistemi = Kordinat_Sistemi_t.DUNYA_ENU;
        
        private MyCanvas _canvas;
        private ComboBox _cmbKordinat;
        private ComboBox _cmbSekil;
        private NumericUpDown _nudLimit;
        private NumericUpDown _nudSure;
        private Button _btnUygula;
        private Button _btnSifirla;
        private Button _btnCanliUygula;
        private Button _btnDurdur;
        
        private bool _isCubeLimit = false;
        private bool _canliUygulaAktif = false;

        private class MyCanvas : Panel { public MyCanvas() { this.DoubleBuffered = true; } }

        public event Action<Kordinat_Sistemi_t> KordinatSistemiDegisti;
        public event Action<int> SureDegisti;

        public Kordinat_Sistemi_t KordinatSistemi 
        { 
            get => _kordinatSistemi; 
            set { 
                if (_kordinatSistemi == value) return;
                _kordinatSistemi = value;
                if (_cmbKordinat != null && _cmbKordinat.Items.Contains(value))
                    _cmbKordinat.SelectedItem = value;
                _canvas?.Invalidate(); 
                KordinatSistemiDegisti?.Invoke(value);
            } 
        }

        public double MaxLimit 
        { 
            get => _maxLimit; 
            set { 
                _maxLimit = Math.Max(0.1, value); 
                if (_nudLimit != null) _nudLimit.Value = (decimal)_maxLimit;
                LimitUygula(); _canvas?.Invalidate(); 
            } 
        }
        
        public int Sure 
        {
            get => (int)(_nudSure?.Value ?? 0);
            set {
                if (_nudSure != null && _nudSure.Value != value)
                {
                    _nudSure.Value = value;
                    SureDegisti?.Invoke(value);
                }
            }
        }

        public AkilliVektorAraci()
        {
            this.DoubleBuffered = true;
            this.MinimumSize = new Size(420, 270);
            this.BackColor = Color.FromArgb(20, 20, 25);
            this.ForeColor = Color.White;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            TableLayoutPanel tlp = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));

            _canvas = new MyCanvas() { Dock = DockStyle.Fill };
            _canvas.Paint += OnCanvasPaint;
            _canvas.MouseDown += OnCanvasMouseEtkilesim;
            _canvas.MouseMove += (s, e) => { if (e.Button == MouseButtons.Left) OnCanvasMouseEtkilesim(s, e); };
            _canvas.MouseWheel += OnCanvasMouseTekerlek;

            Panel rightPanel = new Panel() { Dock = DockStyle.Fill, AutoScroll = true };

            int x = 10;
            int y = 10;
            int w = 190;
            int btnW = 90;

            Label lblRef = new Label() { Text = "Referans Sistemi:", AutoSize = true, Location = new Point(x, y) }; y += 18;
            _cmbKordinat = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Width = w, Location = new Point(x, y) }; y += 28;
            foreach (var item in Enum.GetValues(typeof(Kordinat_Sistemi_t))) _cmbKordinat.Items.Add(item);
            _cmbKordinat.SelectedItem = _kordinatSistemi;
            _cmbKordinat.SelectedIndexChanged += (s, e) => { KordinatSistemi = (Kordinat_Sistemi_t)_cmbKordinat.SelectedItem; DegerDegisti?.Invoke(new Vektor_t(_x, _y, _z, _kordinatSistemi)); };

            Label lblSekil = new Label() { Text = "Sınır Şekli:", AutoSize = true, Location = new Point(x, y) }; y += 18;
            _cmbSekil = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Width = w, Location = new Point(x, y) }; y += 28;
            _cmbSekil.Items.AddRange(new object[] { "Birim Küre (Magnitude)", "Birim Küp (Eksen Bağımsız)" });
            _cmbSekil.SelectedIndex = 0;
            _cmbSekil.SelectedIndexChanged += (s, e) => { _isCubeLimit = (_cmbSekil.SelectedIndex == 1); LimitUygula(); _canvas.Invalidate(); };

            Label lblLimit = new Label() { Text = "Limit (Max):", AutoSize = true, Location = new Point(x, y) }; y += 18;
            _nudLimit = new NumericUpDown() { Minimum = 1, Maximum = 10000, DecimalPlaces = 0, Width = w, Value = (decimal)_maxLimit, Location = new Point(x, y) }; y += 28;
            _nudLimit.ValueChanged += (s, e) => { MaxLimit = (double)_nudLimit.Value; };

            Label lblSure = new Label() { Text = "Süre (ms):", AutoSize = true, Location = new Point(x, y) }; y += 18;
            _nudSure = new NumericUpDown() { Minimum = 0, Maximum = 60000, DecimalPlaces = 0, Increment = 100M, Width = w, Value = 0, Location = new Point(x, y) }; y += 28;
            _nudSure.ValueChanged += (s, e) => { SureDegisti?.Invoke(Sure); };

            _btnUygula = new Button() { Text = "Uygula", Width = btnW, Height = 28, BackColor = Color.LightGray, ForeColor = Color.Black, Location = new Point(x, y) };
            _btnSifirla = new Button() { Text = "Sıfırla", Width = btnW, Height = 28, BackColor = Color.LightGray, ForeColor = Color.Black, Location = new Point(x + btnW + 10, y) }; y += 32;
            
            _btnCanliUygula = new Button() { Text = "Canlı Uygula", Width = btnW, Height = 28, BackColor = Color.LightGray, ForeColor = Color.Black, Location = new Point(x, y) };
            _btnDurdur = new Button() { Text = "Durdur", Width = btnW, Height = 28, BackColor = Color.LightSalmon, ForeColor = Color.Black, Location = new Point(x + btnW + 10, y) }; y += 32;

            _btnUygula.Click += (s, e) => { UygulaIstendi?.Invoke(new Vektor_t(_x, _y, _z, _kordinatSistemi), Sure); };
            _btnSifirla.Click += (s, e) => { 
                _canliUygulaAktif = false;
                _btnCanliUygula.BackColor = Color.LightGray;
                _btnDurdur.BackColor = Color.LightSalmon;
                DegerAta(0, 0, 0, true); 
                UygulaIstendi?.Invoke(new Vektor_t(0, 0, 0, _kordinatSistemi), 0); 
            };
            
            _btnCanliUygula.Click += (s, e) => {
                _canliUygulaAktif = true;
                _btnCanliUygula.BackColor = Color.LimeGreen;
                _btnDurdur.BackColor = Color.LightGray;
                UygulaIstendi?.Invoke(new Vektor_t(_x, _y, _z, _kordinatSistemi), Sure);
            };
            
            _btnDurdur.Click += (s, e) => {
                _canliUygulaAktif = false;
                _btnCanliUygula.BackColor = Color.LightGray;
                _btnDurdur.BackColor = Color.LightSalmon;
            };

            this.DegerDegisti += (v) => {
                if (_canliUygulaAktif) {
                    UygulaIstendi?.Invoke(v, Sure);
                }
            };

            rightPanel.Controls.AddRange(new Control[] { lblRef, _cmbKordinat, lblSekil, _cmbSekil, lblLimit, _nudLimit, lblSure, _nudSure, _btnUygula, _btnSifirla, _btnCanliUygula, _btnDurdur });

            tlp.Controls.Add(_canvas, 0, 0);
            tlp.Controls.Add(rightPanel, 1, 0);

            this.Controls.Add(tlp);
        }

        public void DegerAta(double x, double y, double z, bool tetikle = false)
        {
            _x = x; _y = y; _z = z;
            LimitUygula(); _canvas?.Invalidate();
            if (tetikle) DegerDegisti?.Invoke(new Vektor_t(_x, _y, _z, _kordinatSistemi));
        }

        private void LimitUygula()
        {
            if (_isCubeLimit)
            {
                _x = Math.Max(-_maxLimit, Math.Min(_maxLimit, _x));
                _y = Math.Max(-_maxLimit, Math.Min(_maxLimit, _y));
                _z = Math.Max(-_maxLimit, Math.Min(_maxLimit, _z));
            }
            else
            {
                double mag = Math.Sqrt(_x*_x + _y*_y + _z*_z);
                if (mag > _maxLimit)
                {
                    double oran = _maxLimit / mag;
                    _x *= oran; _y *= oran; _z *= oran;
                }
            }
        }

        // TAM TEPEDEN KAMERA (Perspektifsiz, Saf Ortogonal)
        // Z ekseni sadece 3D yönelim ve derinlik sırası için hesaplanır.
        // X ve Y ekranda sadece kendilerine bağlıdır, Z yüzünden ASLA kaymaz!
        private PointF Project3D_TopDown(double x, double y, double z, float cx, float cy, float scale)
        {
            return new PointF((float)(cx + x * scale), (float)(cy - y * scale));
        }

        private void Unproject3D_TopDown(float mx, float my, float cx, float cy, float scale, out double x, out double y)
        {
            x = (mx - cx) / scale;
            y = (cy - my) / scale;
        }

        private void OnCanvasMouseEtkilesim(object sender, MouseEventArgs e)
        {
            float cx = _canvas.Width / 2f; float cy = _canvas.Height / 2f + 10f;
            float scale = Math.Min(_canvas.Width, _canvas.Height) / (float)(_maxLimit * 2.5);
            
            Unproject3D_TopDown(e.X, e.Y, cx, cy, scale, out double yeniX, out double yeniY);
            
            if (_isCubeLimit)
            {
                _x = Math.Max(-_maxLimit, Math.Min(_maxLimit, yeniX));
                _y = Math.Max(-_maxLimit, Math.Min(_maxLimit, yeniY));
            }
            else
            {
                double xyMagSq = yeniX*yeniX + yeniY*yeniY;
                double maxZ_icin_kalan = _maxLimit*_maxLimit - xyMagSq;
                if (maxZ_icin_kalan < 0) {
                    double oran = _maxLimit / Math.Sqrt(xyMagSq);
                    _x = yeniX * oran; _y = yeniY * oran; _z = 0;
                } else {
                    _x = yeniX; _y = yeniY;
                    if (_z*_z > maxZ_icin_kalan) _z = Math.Sign(_z) * Math.Sqrt(maxZ_icin_kalan);
                }
            }
            _canvas.Invalidate(); DegerDegisti?.Invoke(new Vektor_t(_x, _y, _z, _kordinatSistemi));
        }

        private void OnCanvasMouseTekerlek(object sender, MouseEventArgs e)
        {
            if (e is HandledMouseEventArgs hme) hme.Handled = true;
            
            double testZ = _z + (e.Delta > 0 ? _maxLimit * 0.05 : -_maxLimit * 0.05);
            if (_isCubeLimit) {
                _z = Math.Max(-_maxLimit, Math.Min(_maxLimit, testZ));
            } else {
                double xyMagSq = _x*_x + _y*_y;
                double maxZ = Math.Sqrt(Math.Max(0, _maxLimit*_maxLimit - xyMagSq));
                _z = Math.Max(-maxZ, Math.Min(maxZ, testZ));
            }
            _canvas.Invalidate(); DegerDegisti?.Invoke(new Vektor_t(_x, _y, _z, _kordinatSistemi));
        }

        private class Face3D
        {
            public PointF[] Pts;
            public double Z;
            public Color C;
        }

        private void OnCanvasPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cx = _canvas.Width / 2f; float cy = _canvas.Height / 2f + 10f;
            float scale = Math.Min(_canvas.Width, _canvas.Height) / (float)(_maxLimit * 2.5);

            List<Face3D> faces = new List<Face3D>();

            // 1. Zemin (Izgara/Eksen) Çizgileri (Z=0 Düzleminde)
            using (Pen pAxis = new Pen(Color.FromArgb(80, 200, 200, 200), 1) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pAxis, Project3D_TopDown(-_maxLimit*1.5, 0, 0, cx, cy, scale), Project3D_TopDown(_maxLimit*1.5, 0, 0, cx, cy, scale));
                g.DrawLine(pAxis, Project3D_TopDown(0, -_maxLimit*1.5, 0, cx, cy, scale), Project3D_TopDown(0, _maxLimit*1.5, 0, cx, cy, scale));
                
                using(Font f = new Font("Segoe UI", 8, FontStyle.Bold)) using(Brush b = new SolidBrush(Color.Silver)) {
                    g.DrawString("X", f, b, Project3D_TopDown(_maxLimit*1.5, 0, 0, cx, cy, scale));
                    g.DrawString("Y", f, b, Project3D_TopDown(0, _maxLimit*1.5, 0, cx, cy, scale));
                }
            }
            
            // 2. Limit (Küp / Küre) Gölgesi (Z=0 düzlemindeki kısımları çiziyoruz ki tepeden bakınca zemin referansı olsun)
            using (Pen pBounds = new Pen(Color.FromArgb(50, 150, 150, 150), 1) { DashStyle = DashStyle.Dash })
            {
                if (_isCubeLimit) {
                    double L = _maxLimit;
                    PointF[] c = new PointF[4];
                    c[0] = Project3D_TopDown(-L, -L, 0, cx, cy, scale);
                    c[1] = Project3D_TopDown(L, -L, 0, cx, cy, scale);
                    c[2] = Project3D_TopDown(L, L, 0, cx, cy, scale);
                    c[3] = Project3D_TopDown(-L, L, 0, cx, cy, scale);
                    g.DrawPolygon(pBounds, c);
                } else {
                    int segs = 32; PointF[] cPts = new PointF[segs + 1];
                    for (int i = 0; i <= segs; i++) {
                        double a = (double)i / segs * Math.PI * 2;
                        cPts[i] = Project3D_TopDown(Math.Cos(a) * _maxLimit, Math.Sin(a) * _maxLimit, 0, cx, cy, scale);
                    }
                    g.DrawLines(pBounds, cPts);
                }
            }

            // 3. Vektörün İzdüşüm Çizgisi (Zemindeki Gölgesi)
            PointF p0 = Project3D_TopDown(0, 0, 0, cx, cy, scale);
            PointF pShadow = Project3D_TopDown(_x, _y, 0, cx, cy, scale);
            PointF pTip = Project3D_TopDown(_x, _y, _z, cx, cy, scale);

            g.DrawLine(new Pen(Color.FromArgb(100, 50, 50, 50), 2) { DashStyle = DashStyle.Dot }, p0, pShadow);
            if (Math.Abs(_z) > _maxLimit * 0.01) {
                // Dikey (Z) yükseklik izdüşümünü çiz
                g.DrawLine(new Pen(Color.FromArgb(150, 255, 255, 0), 1) { DashStyle = DashStyle.Dash }, pShadow, pTip);
            }

            // 4. Gerçek 3D Ok (Silindir + Koni) Polygon Üretimi - Kameraya Tepeden Bakıyor (Ortogonal)
            double len = Math.Sqrt(_x*_x + _y*_y + _z*_z);
            if (len > 0.01)
            {
                double dirX = _x/len, dirY = _y/len, dirZ = _z/len;
                double upX = 0, upY = 0, upZ = 1; // Başlangıçta Up vektörü +Z
                
                // Eğer vektör zaten Z eksenine çok paralelse, Up vektörünü Y yapalım
                if (Math.Abs(dirZ) > 0.99) { upX = 0; upY = 1; upZ = 0; }
                
                // Cross product: u = dir x up
                double uX = dirY*upZ - dirZ*upY; double uY = dirZ*upX - dirX*upZ; double uZ = dirX*upY - dirY*upX;
                double uLen = Math.Sqrt(uX*uX + uY*uY + uZ*uZ);
                uX /= uLen; uY /= uLen; uZ /= uLen;
                
                // v = u x dir
                double vX = dirY*uZ - dirZ*uY; double vY = dirZ*uX - dirX*uZ; double vZ = dirX*uY - dirY*uX;

                double cylR = _maxLimit * 0.025; 
                double coneR = _maxLimit * 0.06; 
                double coneL = _maxLimit * 0.15; 
                double cylL = Math.Max(0, len - coneL);
                
                int segs = 16;
                Color baseC = _z >= 0 ? Color.DeepSkyBlue : Color.OrangeRed;

                for (int i = 0; i < segs; i++)
                {
                    double a1 = i * Math.PI * 2 / segs;
                    double a2 = (i + 1) * Math.PI * 2 / segs;

                    double px1 = uX * Math.Cos(a1) + vX * Math.Sin(a1); double py1 = uY * Math.Cos(a1) + vY * Math.Sin(a1); double pz1 = uZ * Math.Cos(a1) + vZ * Math.Sin(a1);
                    double px2 = uX * Math.Cos(a2) + vX * Math.Sin(a2); double py2 = uY * Math.Cos(a2) + vY * Math.Sin(a2); double pz2 = uZ * Math.Cos(a2) + vZ * Math.Sin(a2);
                    
                    // Işıklandırma (Işık kameradan (-Z) geliyor gibi)
                    double nx = (px1 + px2)/2; double ny = (py1 + py2)/2; double nz = (pz1 + pz2)/2;
                    double dot = nx*(0) + ny*(0) + nz*(1.0); // Işık direkt yukarıdan vuruyor
                    double intensity = 0.4 + 0.6 * Math.Max(0, dot);
                    Color cColor = Color.FromArgb(255, (int)(baseC.R*intensity), (int)(baseC.G*intensity), (int)(baseC.B*intensity));

                    // Silindir Yüzeyi
                    double c1x = px1*cylR, c1y = py1*cylR, c1z = pz1*cylR;
                    double c2x = px2*cylR, c2y = py2*cylR, c2z = pz2*cylR;
                    double c3x = dirX*cylL + c2x, c3y = dirY*cylL + c2y, c3z = dirZ*cylL + c2z;
                    double c4x = dirX*cylL + c1x, c4y = dirY*cylL + c1y, c4z = dirZ*cylL + c1z;

                    PointF[] cylPts = {
                        Project3D_TopDown(c1x, c1y, c1z, cx, cy, scale),
                        Project3D_TopDown(c2x, c2y, c2z, cx, cy, scale),
                        Project3D_TopDown(c3x, c3y, c3z, cx, cy, scale),
                        Project3D_TopDown(c4x, c4y, c4z, cx, cy, scale)
                    };
                    double zCyl = (c1z+c2z+c3z+c4z)/4;
                    faces.Add(new Face3D { Pts = cylPts, Z = zCyl, C = cColor });

                    // Koni Yüzeyi
                    double k1x = dirX*cylL + px1*coneR, k1y = dirY*cylL + py1*coneR, k1z = dirZ*cylL + pz1*coneR;
                    double k2x = dirX*cylL + px2*coneR, k2y = dirY*cylL + py2*coneR, k2z = dirZ*cylL + pz2*coneR;
                    double k3x = _x, k3y = _y, k3z = _z; 
                    
                    PointF[] conePts = {
                        Project3D_TopDown(k1x, k1y, k1z, cx, cy, scale),
                        Project3D_TopDown(k2x, k2y, k2z, cx, cy, scale),
                        Project3D_TopDown(k3x, k3y, k3z, cx, cy, scale)
                    };
                    double zCone = (k1z+k2z+k3z)/3;
                    faces.Add(new Face3D { Pts = conePts, Z = zCone, C = cColor });
                }

                // Z-Sorting (Küçük Z değeri olan -uzaktaki- önce çizilir)
                faces.Sort((a, b) => a.Z.CompareTo(b.Z));
                foreach (var f in faces)
                {
                    using (Brush bFace = new SolidBrush(f.C)) g.FillPolygon(bFace, f.Pts);
                    using (Pen pEdge = new Pen(Color.FromArgb(50, 0,0,0), 1)) g.DrawPolygon(pEdge, f.Pts);
                }
            }

            // Kırmızı Nokta (Perspektiften muaf ok ucu, SADECE X ve Y'ye bağlı)
            float dotSize = 8f;
            using (Brush bDot = new SolidBrush(Color.Red)) g.FillEllipse(bDot, pTip.X - dotSize/2, pTip.Y - dotSize/2, dotSize, dotSize);

            // Bilgiler
            using (Font f = new Font("Segoe UI", 9, FontStyle.Bold)) using (Brush b = new SolidBrush(Color.White)) {
                g.DrawString($"X: {_x:F2}   Y: {_y:F2}   Z: {_z:F2}   |M|: {len:F2}", f, b, 10, 10);
                g.DrawString("Saf Ortogonal (Dik İzdüşüm) - X ve Y eksenleri sabittir, Z'den etkilenmez.", new Font("Segoe UI", 8), Brushes.LimeGreen, 10, 30);
                g.DrawString("Farenin tekerleği ile Z eksenini (Yüksekliği) ayarlayabilirsiniz.", new Font("Segoe UI", 8), Brushes.Gray, 10, 45);
            }
        }
    }
}


