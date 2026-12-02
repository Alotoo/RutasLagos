using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ProyectoRutasTransporte
{
    public enum TipoMensaje { Error, Advertencia, Exito, Informacion }

    // ===== Botón redondeado =====
    public class BotonRedondeado : Button
    {
        public Color ColorNormal = Color.FromArgb(13, 71, 161);   // #0D47A1 Primario/700
        public Color ColorHover = Color.FromArgb(10, 55, 123);    // #0A377B Primario/800
        public Color ColorTextoHover = Color.White;
        public Color ColorFondoPadre = Color.White;
        public int RadioMax = 28;

        // Icono opcional (a la izquierda del texto, o centrado si no hay texto)
        public System.Drawing.Image Icono;
        public System.Drawing.Image IconoHover;   // icono que se muestra al pasar el mouse (opcional)
        public bool IconoCentrado;
        public int TamIcono = 56;

        bool hover, presionado, transparente;

        // true = el fondo es lo que haya detrás (por ejemplo, la foto)
        public bool Transparente
        {
            get { return transparente; }
            set
            {
                transparente = value;
                BackColor = value ? Color.Transparent : SystemColors.Control;
                Invalidate();
            }
        }

        public BotonRedondeado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
        }

        protected override bool ShowFocusCues { get { return false; } }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; presionado = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { presionado = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { presionado = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            if (transparente) base.OnPaintBackground(e);
            else g.Clear(ColorFondoPadre);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int r = Math.Min(RadioMax, Math.Min(Width, Height) / 2), d = r * 2;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = new GraphicsPath())
            {
                if (d <= 0)
                {
                    // RadioMax = 0 -> botón cuadrado
                    path.AddRectangle(new Rectangle(0, 0, Width, Height));
                }
                else
                {
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                }
                using (var br = new SolidBrush((hover || presionado) ? ColorHover : ColorNormal))
                    g.FillPath(br, path);
            }

            Rectangle zonaTexto = ClientRectangle;
            TextFormatFlags fl = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                                 TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

            System.Drawing.Image ico = ((hover || presionado) && IconoHover != null) ? IconoHover : Icono;
            if (ico != null)
            {
                int t = Math.Min(TamIcono, Math.Min(Width, Height) - 8);
                float esc = Math.Min((float)t / ico.Width, (float)t / ico.Height);
                int iw = (int)(ico.Width * esc), ih = (int)(ico.Height * esc);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                if (IconoCentrado)
                {
                    g.DrawImage(ico, (Width - iw) / 2, (Height - ih) / 2, iw, ih);
                }
                else
                {
                    int x = 36;
                    g.DrawImage(ico, x, (Height - ih) / 2, iw, ih);
                    zonaTexto = new Rectangle(x + iw + 24, 0, Width - (x + iw + 24) - 16, Height);
                    fl = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                         TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
                }
            }

            TextRenderer.DrawText(g, Text, Font, zonaTexto, hover ? ColorTextoHover : ForeColor, fl);
        }
    }

    // ===== Panel redondeado donde van los datos del login =====
    public class PanelRedondeado : Panel
    {
        public Color ColorPanel = Color.White;
        public Color ColorBorde = Color.FromArgb(218, 223, 235);
        public Color ColorFondoPadre = Color.FromArgb(245, 248, 255);   // #F5F8FF Neutro/50
        public Color ColorCampo = Color.White;
        public Color ColorBordeCampo = Color.FromArgb(160, 165, 180);
        public int Radio = 40;
        public Color ColorGrupo = Color.FromArgb(238, 242, 250);
        public Color ColorBordeGrupo = Color.FromArgb(200, 208, 225);
        public Rectangle Grupo = Rectangle.Empty;   // panel interno que rodea los campos
        public List<Rectangle> Campos = new List<Rectangle>();

        public PanelRedondeado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(ColorFondoPadre);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = ManejadorDiseno.Ruta(rect, Radio))
            using (var br = new SolidBrush(ColorPanel))
            using (var pen = new Pen(ColorBorde, 1.5f))
            {
                g.FillPath(br, path);
                g.DrawPath(pen, path);
            }

            if (!Grupo.IsEmpty)
            {
                using (var path = ManejadorDiseno.Ruta(Grupo, 36))
                using (var br = new SolidBrush(ColorGrupo))
                using (var pen = new Pen(ColorBordeGrupo, 1.5f))
                {
                    g.FillPath(br, path);
                    g.DrawPath(pen, path);
                }
            }

            foreach (var r in Campos)
            {
                using (var path = ManejadorDiseno.Ruta(r, 24))
                using (var br = new SolidBrush(ColorCampo))
                using (var pen = new Pen(ColorBordeCampo, 1.5f))
                {
                    g.FillPath(br, path);
                    g.DrawPath(pen, path);
                }
            }
        }
    }

    // ===== Manejador de diseño (Bienvenida + Login + Registro + Menú + Ruta + Rastreo) =====
    public class ManejadorDiseno
    {
        // ---- Paleta (Figma) ----
        static readonly Color FondoVentana = Color.FromArgb(220, 226, 235);
        static readonly Color Tarjeta = Color.FromArgb(245, 248, 255);   // #F5F8FF  Neutro/50
        static readonly Color Verde = Color.FromArgb(0, 200, 83);        // #00C853  Acento/400
        static readonly Color VerdeOsc = Color.FromArgb(0, 143, 60);     // #008F3C  Acento/700
        static readonly Color Azul = Color.FromArgb(13, 71, 161);        // #0D47A1  Primario/700
        static readonly Color AzulOsc = Color.FromArgb(10, 55, 123);     // #0A377B  Primario/800
        static readonly Color Texto = Color.FromArgb(31, 41, 55);        // #1F2937  Neutro/900

        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern int SendMessage(IntPtr h, int msg, int w, int l);

        // ---------- Utilidades compartidas ----------
        public static GraphicsPath Ruta(Rectangle rect, int d)
        {
            d = Math.Min(d, Math.Min(rect.Width, rect.Height));
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        static void DibujarTarjeta(Form f, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(12, 12, f.Width - 25, f.Height - 25);
            using (var path = Ruta(rect, 46))
            using (var br = new SolidBrush(Tarjeta))
                g.FillPath(br, path);
        }

        static void Arrastrar(Form f, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(f.Handle, 0xA1, 0x2, 0);
        }

        static void ActivarDobleBuffer(Form f)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                           .SetValue(f, true, null);
        }

        static T Buscar<T>(Form f, string nombre) where T : Control
        {
            return f.Controls.Find(nombre, true).FirstOrDefault() as T;
        }

        // Recorre todos los controles hijos.
        // - Las barras de desplazamiento internas (de la tabla, paneles, etc.) nunca se devuelven,
        //   para que no se muevan al formulario.
        // - No se entra dentro de un DataGridView: sus hijos son internos (barras, editor de celdas).
        static IEnumerable<Control> Todos(Control c)
        {
            foreach (Control h in c.Controls)
            {
                if (h is ScrollBar) continue;
                yield return h;
                if (h is DataGridView) continue;
                foreach (var n in Todos(h)) yield return n;
            }
        }

        static Point PosEnForm(Form f, Control c)
        {
            Point p = c.Location;
            for (Control q = c.Parent; q != null && q != f; q = q.Parent)
                p.Offset(q.Location);
            return p;
        }

        // Mueve un control a otro padre conservando su posición visual
        static void CambiarPadre(Form f, Control c, Control nuevoPadre)
        {
            Point p = PosEnForm(f, c);
            Point q = nuevoPadre == f ? Point.Empty : PosEnForm(f, nuevoPadre);
            c.Parent = nuevoPadre;
            c.Location = new Point(p.X - q.X, p.Y - q.Y);
        }

        // =====================================================
        //                     LOGIN (Form1)
        // =====================================================
        public static void AplicarLogin(Form f, EventHandler alLogin, EventHandler alRegistro)
        {
            // Controles del diseñador (se buscan por nombre)
            TextBox txtUsuario = Buscar<TextBox>(f, "txtUsuario");
            TextBox txtContra = Buscar<TextBox>(f, "txtContra");
            PictureBox ojo = Buscar<PictureBox>(f, "pictureBox2");
            Button btnInicio = Buscar<Button>(f, "btnInicio");
            Button btnRegistro = Buscar<Button>(f, "btnRegistro");

            Size tam = f.ClientSize;

            // 1) Subir todos los controles al formulario y ocultar los paneles viejos
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => c is Panel || c is GroupBox).ToList();
            foreach (Control c in todos)
            {
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            // 2) Ventana sin barra, tamaño fijo
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            // 3) Identificar controles
            var pics = f.Controls.OfType<PictureBox>().Where(p => p != ojo)
                        .OrderByDescending(p => p.Width * p.Height).ToList();
            PictureBox picBus = pics.FirstOrDefault();
            PictureBox picLogo = pics.Skip(1).FirstOrDefault();

            var labels = f.Controls.OfType<Label>().ToList();
            foreach (Label l in labels)
            {
                l.BackColor = Color.Transparent;
                l.AutoSize = true;
                l.Text = l.Text.ToUpper();
                l.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
                l.ForeColor = AzulOsc;
            }
            Label titulo = labels.FirstOrDefault(l => l.Text.Contains("INICIAR"));
            Label lblUsuario = labels.FirstOrDefault(l => l.Text.Contains("USUARIO"));
            Label lblContra = labels.FirstOrDefault(l => l.Text.Contains("CONTRASE"));
            Label lblNoCuenta = labels.FirstOrDefault(l => l.Text.Contains("CUENTA"));

            if (titulo != null)
            {
                titulo.Font = new Font("Segoe UI Black", 20f, FontStyle.Italic);
                titulo.ForeColor = VerdeOsc;
            }

            // 4) Foto del camión a la derecha, esquinas redondeadas y degradado
            int margen = 30;
            int leftW = picBus != null ? picBus.Left : f.ClientSize.Width / 2;
            if (picBus != null)
            {
                picBus.SetBounds(leftW, margen, f.ClientSize.Width - margen - leftW, f.ClientSize.Height - margen * 2);
                picBus.Region = new Region(Ruta(new Rectangle(0, 0, picBus.Width, picBus.Height), 60));
                picBus.Paint += (s, a) =>
                {
                    var r = new Rectangle(0, (int)(picBus.Height * 0.5), picBus.Width, picBus.Height - (int)(picBus.Height * 0.5) + 1);
                    using (var br = new LinearGradientBrush(r, Color.FromArgb(0, 0, 143, 60), Color.FromArgb(200, 0, 143, 60), 90f))
                        a.Graphics.FillRectangle(br, r);
                };
                picBus.SendToBack();
            }

            // 5) Panel de datos (lado izquierdo)
            PanelRedondeado pnl = new PanelRedondeado
            {
                ColorFondoPadre = Tarjeta,
                ColorPanel = Color.White,
                Bounds = new Rectangle(margen, margen, leftW - margen - 20, f.ClientSize.Height - margen * 2)
            };
            pnl.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(pnl);

            // 6) Cajas de texto sin borde
            foreach (TextBox t in new[] { txtUsuario, txtContra })
            {
                t.BorderStyle = BorderStyle.None;
                t.BackColor = Color.White;
                t.ForeColor = Texto;
                t.Font = new Font("Century Gothic", 12f, FontStyle.Regular);
            }

            // Ojito dibujado: cerrado normal, abierto al pasar el mouse
            ojo.BackColor = Color.White;
            ojo.SizeMode = PictureBoxSizeMode.Zoom;
            ojo.Size = new Size(26, 26);
            ojo.Cursor = Cursors.Hand;
            Bitmap ojoCerrado = CrearOjo(false, Texto);
            Bitmap ojoAbierto = CrearOjo(true, AzulOsc);
            ojo.Image = ojoCerrado;
            ojo.MouseHover += (s, a) => ojo.Image = ojoAbierto;
            ojo.MouseLeave += (s, a) => ojo.Image = ojoCerrado;

            // 7) Botones
            BotonRedondeado btnLogin = Reemplazar(f, btnInicio, Verde, VerdeOsc, alLogin);
            btnLogin.ColorFondoPadre = Color.White;
            BotonRedondeado btnReg = Reemplazar(f, btnRegistro, Azul, AzulOsc, alRegistro);

            BotonRedondeado btnCerrar = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                Transparente = true
            };
            btnCerrar.Click += (s, a) => System.Windows.Forms.Application.Exit();
            f.Controls.Add(btnCerrar);

            // 8) Logo sin fondo
            if (picLogo != null)
            {
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                picLogo.BackColor = Color.Transparent;
                try
                {
                    var bmp = new Bitmap(picLogo.Image);
                    bmp.MakeTransparent(bmp.GetPixel(0, 0));
                    picLogo.Image = bmp;
                }
                catch { }
            }

            // 9) Meter los datos dentro del panel
            foreach (Control c in new Control[] { picLogo, titulo, lblUsuario, lblContra, txtUsuario, txtContra, ojo, btnLogin })
                if (c != null) c.Parent = pnl;

            int pw = pnl.Width, cx = pw / 2;
            int ancho = Math.Min(380, pw - 70);
            int y = 0;

            if (picLogo != null)
            {
                picLogo.SetBounds(cx - 120, y, 240, 110);
                y += 110 + 10;
            }
            if (titulo != null)
            {
                titulo.Left = cx - titulo.PreferredWidth / 2;
                titulo.Top = y;
                y += titulo.PreferredHeight + 16;
            }

            int yGrupoIni = y;
            ColocarCampo(pnl, lblUsuario, txtUsuario, null, cx, ancho, ref y);
            y += 14;
            ColocarCampo(pnl, lblContra, txtContra, ojo, cx, ancho, ref y);
            int yGrupoFin = y;

            int bh = 56;
            int bw = Math.Max(200, Math.Min(pnl.Width, picBus != null ? picBus.Width : pnl.Width) - 100);
            int btnTop = pnl.Height - 40 - bh;

            int off = Math.Max(10, (btnTop - 20 - y) / 2);
            foreach (Control c in pnl.Controls) c.Top += off;
            for (int i = 0; i < pnl.Campos.Count; i++)
            {
                var r = pnl.Campos[i];
                pnl.Campos[i] = new Rectangle(r.X, r.Y + off, r.Width, r.Height);
            }

            // Panel que rodea usuario y contraseña
            pnl.Grupo = new Rectangle(cx - ancho / 2 - 20, yGrupoIni + off - 16,
                                      ancho + 40, (yGrupoFin - yGrupoIni) + 32);

            btnLogin.Size = new Size(bw, bh);
            btnLogin.Location = new Point(cx - bw / 2, btnTop);

            // 10) Lo que va sobre la foto pasa a ser hijo de la foto
            if (picBus != null)
            {
                btnReg.Transparente = true;
                btnReg.Size = new Size(bw, bh);
                CambiarPadre(f, btnReg, picBus);
                CambiarPadre(f, btnCerrar, picBus);
                btnReg.Location = new Point((picBus.Width - btnReg.Width) / 2, picBus.Height - 40 - btnReg.Height);
                btnCerrar.Location = new Point(picBus.Width - 18 - btnCerrar.Width, 18);

                if (lblNoCuenta != null)
                {
                    CambiarPadre(f, lblNoCuenta, picBus);
                    lblNoCuenta.BackColor = Color.Transparent;
                    lblNoCuenta.ForeColor = Color.White;
                    lblNoCuenta.Font = new Font("Century Gothic", 11f, FontStyle.Bold);
                    lblNoCuenta.Left = btnReg.Left + (btnReg.Width - lblNoCuenta.PreferredWidth) / 2;
                    lblNoCuenta.Top = btnReg.Top - lblNoCuenta.PreferredHeight - 10;
                    lblNoCuenta.BringToFront();
                }
                btnReg.BringToFront();
                btnCerrar.BringToFront();
            }
            else
            {
                btnReg.Location = new Point(pnl.Right + 40, f.ClientSize.Height / 2);
                btnCerrar.Location = new Point(f.ClientSize.Width - 18 - 38, 18);
            }

            pnl.BringToFront();

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // =====================================================
        //                REGISTRO (FrmRegistro)
        // =====================================================
        static Label NuevaEtiqueta(string texto, float tamano)
        {
            return new Label
            {
                Text = texto,
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Century Gothic", tamano, FontStyle.Bold),
                ForeColor = AzulOsc
            };
        }

        public static void AplicarRegistro(Form f, EventHandler alRegistrar, EventHandler alCancelar)
        {
            Size tam = f.ClientSize;

            // 1) Subir todos los controles al formulario y ocultar los paneles viejos
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => c is Panel || c is GroupBox).ToList();
            foreach (Control c in todos)
            {
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            TextBox txtUsuario = Buscar<TextBox>(f, "txtUsuario");
            TextBox txtClave = Buscar<TextBox>(f, "txtClave");
            Button btnRegistrarme = Buscar<Button>(f, "btnRegistrarme");
            Button btnCancelar = Buscar<Button>(f, "btnCancelar");

            // El logo es la imagen del diseñador; los textos viejos se ocultan y se crean nuevos con el estilo
            PictureBox picLogo = f.Controls.OfType<PictureBox>().OrderByDescending(p => p.Width * p.Height).FirstOrDefault();
            foreach (PictureBox p in f.Controls.OfType<PictureBox>().ToList()) if (p != picLogo) p.Visible = false;
            foreach (Label l in f.Controls.OfType<Label>().ToList()) l.Visible = false;

            // 2) Ventana sin barra, tamaño fijo
            tam = new Size(Math.Max(tam.Width, 760), Math.Max(tam.Height, 520));
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;

            // 3) Logo arriba, sin fondo
            if (picLogo != null)
            {
                picLogo.Visible = true;
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                picLogo.BackColor = Color.Transparent;
                try
                {
                    var bmp = new Bitmap(picLogo.Image);
                    bmp.MakeTransparent(bmp.GetPixel(0, 0));
                    picLogo.Image = bmp;
                }
                catch { }
                picLogo.SetBounds((W - 240) / 2, 36, 240, 110);
            }

            // 4) Texto de apoyo
            Label sub = NuevaEtiqueta("INGRESA UN USUARIO Y CONTRASEÑA", 11f);
            f.Controls.Add(sub);
            sub.Left = (W - sub.PreferredWidth) / 2;
            sub.Top = 36 + 110 + 8;

            // 5) Panel redondeado con los dos campos
            int pw = Math.Min(W - 120, 640), ph = 192;
            PanelRedondeado pnl = new PanelRedondeado
            {
                ColorFondoPadre = Tarjeta,
                ColorPanel = Color.FromArgb(238, 242, 250),
                ColorBorde = Color.FromArgb(200, 208, 225),
                Radio = 36,
                Bounds = new Rectangle((W - pw) / 2, sub.Top + sub.PreferredHeight + 22, pw, ph)
            };
            pnl.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(pnl);

            Label lblUsuario = NuevaEtiqueta("USUARIO", 11f);
            Label lblClave = NuevaEtiqueta("CONTRASEÑA", 11f);

            foreach (TextBox t in new[] { txtUsuario, txtClave })
            {
                t.Visible = true;
                t.BorderStyle = BorderStyle.None;
                t.BackColor = Color.White;
                t.ForeColor = Texto;
                t.Font = new Font("Century Gothic", 12f, FontStyle.Regular);
            }

            // Ojito: la clave se ve mientras se mantiene presionado
            Bitmap ojoCerrado = CrearOjo(false, Texto);
            Bitmap ojoAbierto = CrearOjo(true, AzulOsc);
            PictureBox ojo = new PictureBox
            {
                Size = new Size(26, 26),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Image = ojoCerrado
            };
            txtClave.UseSystemPasswordChar = false;
            txtClave.PasswordChar = '*';
            ojo.MouseDown += (s, a) =>
            {
                if (a.Button != MouseButtons.Left) return;
                txtClave.PasswordChar = '\0';
                ojo.Image = ojoAbierto;
            };
            ojo.MouseUp += (s, a) => { txtClave.PasswordChar = '*'; ojo.Image = ojoCerrado; };
            ojo.MouseLeave += (s, a) => { txtClave.PasswordChar = '*'; ojo.Image = ojoCerrado; };

            foreach (Control c in new Control[] { lblUsuario, lblClave, txtUsuario, txtClave, ojo })
                c.Parent = pnl;

            // Etiqueta a la izquierda y campo redondeado a la derecha (como en el diseñador)
            int campoX = 190, campoW = pw - 36 - campoX;
            int[] filas = { 36, 36 + 46 + 28 };
            TextBox[] cajas = { txtUsuario, txtClave };
            Label[] etiquetas = { lblUsuario, lblClave };
            for (int i = 0; i < 2; i++)
            {
                var rect = new Rectangle(campoX, filas[i], campoW, 46);
                pnl.Campos.Add(rect);

                etiquetas[i].Left = 36;
                etiquetas[i].Top = rect.Top + (rect.Height - etiquetas[i].PreferredHeight) / 2;

                int derecha = (i == 1) ? 44 : 16;
                cajas[i].Left = rect.Left + 16;
                cajas[i].Width = rect.Width - 16 - derecha;
                cajas[i].Top = rect.Top + (rect.Height - cajas[i].Height) / 2;
            }
            ojo.Location = new Point(campoX + campoW - 12 - ojo.Width, filas[1] + (46 - ojo.Height) / 2);

            // 6) Botones: CANCELAR azul, REGISTRARME verde (mismo orden que el diseñador)
            BotonRedondeado btnCan = Reemplazar(f, btnCancelar, Azul, AzulOsc, alCancelar);
            btnCan.Text = "CANCELAR";
            BotonRedondeado btnReg = Reemplazar(f, btnRegistrarme, Verde, VerdeOsc, alRegistrar);
            btnReg.Text = "REGISTRARME";

            int bw = 230, bh = 56, gap = 40;
            int bx = (W - (bw * 2 + gap)) / 2;
            int by = H - 40 - bh;
            btnCan.SetBounds(bx, by, bw, bh);
            btnReg.SetBounds(bx + bw + gap, by, bw, bh);

            // 7) Botón de cerrar (X redonda)
            BotonRedondeado btnCerrar = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                Location = new Point(W - 64, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = Tarjeta
            };
            btnCerrar.Click += (s, a) => System.Windows.Forms.Application.Exit();
            f.Controls.Add(btnCerrar);
            btnCerrar.BringToFront();

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // =====================================================
        //              MENÚ PRINCIPAL (FrmMenuPrincipal)
        // =====================================================

        // Copia el evento Click que el diseñador puso en un control, para no pasarlo a mano
        static EventHandler ObtenerClick(Control c)
        {
            try
            {
                var campo = typeof(Control).GetField("EventClick", BindingFlags.NonPublic | BindingFlags.Static);
                var propEventos = typeof(System.ComponentModel.Component)
                                  .GetProperty("Events", BindingFlags.NonPublic | BindingFlags.Instance);
                var lista = (System.ComponentModel.EventHandlerList)propEventos.GetValue(c, null);
                return lista[campo.GetValue(null)] as EventHandler;
            }
            catch { return null; }
        }

        // Imagen de un botón/picturebox; si no tiene, busca un PictureBox encima (y lo oculta)
        static System.Drawing.Image IconoDe(Form f, Control c, List<Control> ocultar)
        {
            System.Drawing.Image img = null;
            Button b = c as Button;
            PictureBox pb = c as PictureBox;
            if (b != null) img = b.Image;
            else if (pb != null) img = pb.Image;

            if (img == null)
            {
                PictureBox encima = f.Controls.OfType<PictureBox>()
                    .FirstOrDefault(p => p != c && p.Image != null && c.Bounds.Contains(p.Bounds));
                if (encima != null) { img = encima.Image; ocultar.Add(encima); }
            }
            return img == null ? null : new Bitmap(img);
        }

        // Icono de usuario por si el botón de perfil no trae imagen
        static Bitmap CrearUsuario(Color color)
        {
            int s = 64;
            var bmp = new Bitmap(s, s);
            using (var g = Graphics.FromImage(bmp))
            using (var br = new SolidBrush(color))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillEllipse(br, 20, 6, 24, 24);
                g.FillPie(br, 8, 34, 48, 48, 180, 180);
            }
            return bmp;
        }

        public static void AplicarMenu(Form f)
        {
            if (Todos(f).OfType<Button>().Count() < 2) return;

            f.WindowState = FormWindowState.Normal;
            Size tam = f.ClientSize;

            // 1) Subir todos los controles al formulario y ocultar los paneles viejos
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => c is Panel || c is GroupBox).ToList();
            foreach (Control c in todos)
            {
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            // 2) Identificar controles: los 2 botones grandes son las rutas, el otro es el perfil
            var botones = f.Controls.OfType<Button>().OrderByDescending(b => b.Width * b.Height).ToList();
            var rutas = botones.Take(2).OrderBy(b => b.Left).ToList();
            Control perfil = botones.Skip(2).OrderByDescending(b => b.Left).FirstOrDefault();
            if (perfil == null)
                perfil = f.Controls.OfType<PictureBox>()
                          .Where(p => p.Left > tam.Width * 0.7 && p.Top < tam.Height / 4)
                          .OrderByDescending(p => p.Left).FirstOrDefault();

            var ocultar = new List<Control>();
            System.Drawing.Image icoIndeco = IconoDe(f, rutas[0], ocultar);
            System.Drawing.Image icoMiguel = IconoDe(f, rutas[1], ocultar);
            System.Drawing.Image icoPerfil = perfil != null ? IconoDe(f, perfil, ocultar) : null;
            foreach (Control o in ocultar) o.Visible = false;

            EventHandler clickIndeco = ObtenerClick(rutas[0]);
            EventHandler clickMiguel = ObtenerClick(rutas[1]);
            EventHandler clickPerfil = perfil != null ? ObtenerClick(perfil) : null;

            PictureBox picLogo = f.Controls.OfType<PictureBox>()
                .Where(p => p != perfil && !ocultar.Contains(p))
                .OrderByDescending(p => p.Width * p.Height).FirstOrDefault();
            foreach (PictureBox p in f.Controls.OfType<PictureBox>().ToList())
                if (p != picLogo) p.Visible = false;

            var labels = f.Controls.OfType<Label>().ToList();
            Label titulo = labels.OrderByDescending(l => l.Text.Length).FirstOrDefault();
            foreach (Label l in labels) if (l != titulo) l.Visible = false;

            // 3) Ventana sin barra, tamaño fijo
            tam = new Size(Math.Max(tam.Width, 900), Math.Max(tam.Height, 560));
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;
            int y = 36;

            // 4) Logo arriba, sin fondo
            if (picLogo != null)
            {
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                picLogo.BackColor = Color.Transparent;
                try
                {
                    var bmp = new Bitmap(picLogo.Image);
                    bmp.MakeTransparent(bmp.GetPixel(0, 0));
                    picLogo.Image = bmp;
                }
                catch { }
                picLogo.SetBounds((W - 260) / 2, y, 260, 120);
                y += 120 + 14;
            }

            // 5) Texto de instrucción
            if (titulo != null)
            {
                titulo.AutoSize = false;
                titulo.BackColor = Color.Transparent;
                titulo.Text = titulo.Text.ToUpper();
                titulo.Font = new Font("Century Gothic", 14f, FontStyle.Bold);
                titulo.ForeColor = AzulOsc;
                titulo.TextAlign = ContentAlignment.MiddleCenter;
                int tw = W - 240;
                Size medida = TextRenderer.MeasureText(titulo.Text, titulo.Font,
                                                       new Size(tw, int.MaxValue), TextFormatFlags.WordBreak);
                titulo.SetBounds((W - tw) / 2, y, tw, medida.Height + 6);
                y = titulo.Bottom;
            }

            // 6) Botones de ruta (azul = izquierda, verde = derecha)
            BotonRedondeado btnIndeco = Reemplazar(f, rutas[0], Azul, AzulOsc, clickIndeco);
            BotonRedondeado btnMiguel = Reemplazar(f, rutas[1], Verde, VerdeOsc, clickMiguel);

            int gap = 50, bh = 150;
            int bw = Math.Min(420, (W - 120 - gap) / 2);
            int bx = (W - (bw * 2 + gap)) / 2;
            int by = y + Math.Max(20, (H - 40 - y - bh) / 2);

            foreach (BotonRedondeado b in new[] { btnIndeco, btnMiguel })
            {
                b.Font = new Font("Century Gothic", 16f, FontStyle.Bold);
                b.RadioMax = 44;
                b.TamIcono = 56;
            }
            btnIndeco.Icono = icoIndeco;
            btnMiguel.Icono = icoMiguel;
            btnIndeco.SetBounds(bx, by, bw, bh);
            btnMiguel.SetBounds(bx + bw + gap, by, bw, bh);

            // 7) Botones de arriba a la derecha: perfil y cerrar
            BotonRedondeado btnCerrar = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                Location = new Point(W - 64, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = Tarjeta
            };
            btnCerrar.Click += (s, a) => System.Windows.Forms.Application.Exit();

            f.Controls.Add(btnCerrar);

            if (perfil != null)
            {
                f.Controls.Remove(perfil);
                perfil.Dispose();

                BotonRedondeado btnPerfil = new BotonRedondeado
                {
                    Text = "",
                    Size = new Size(46, 46),
                    Location = new Point(W - 64 - 54, 22),
                    ColorNormal = Color.FromArgb(226, 232, 245),
                    ColorHover = Color.FromArgb(200, 208, 225),
                    ColorFondoPadre = Tarjeta,
                    Icono = icoPerfil ?? CrearUsuario(AzulOsc),
                    IconoCentrado = true,
                    TamIcono = 28
                };
                if (clickPerfil != null) btnPerfil.Click += clickPerfil;
                f.Controls.Add(btnPerfil);
                btnPerfil.BringToFront();
            }

            btnCerrar.BringToFront();

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // =====================================================
        //        RUTA (FrmRutaIndeco / FrmRutaSanMiguel ...)
        // =====================================================

        // Vuelve transparente el fondo blanco/casi blanco de un logo (lo reduce antes para que sea rápido)
        static Bitmap QuitarFondoBlanco(Bitmap src)
        {
            int w = Math.Min(src.Width, 320);
            int h = Math.Max(1, src.Height * w / src.Width);
            using (var chico = new Bitmap(src, w, h))
            {
                var bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                for (int yy = 0; yy < h; yy++)
                    for (int xx = 0; xx < w; xx++)
                    {
                        Color c = chico.GetPixel(xx, yy);
                        int m = Math.Min(c.R, Math.Min(c.G, c.B));
                        int a = m >= 235 ? 0 : (m > 200 ? (int)(255 * (235 - m) / 35f) : 255);
                        bmp.SetPixel(xx, yy, Color.FromArgb(Math.Min(a, (int)c.A), c));
                    }
                return bmp;
            }
        }

        // Pin de mapa (círculo + punta) con relleno único para que el alfa no se duplique
        static void DibujarPin(Graphics g, Brush br, float cx, float cy, float r)
        {
            using (var path = new GraphicsPath(FillMode.Winding))
            {
                path.AddEllipse(cx - r, cy - r, r * 2, r * 2);
                path.AddPolygon(new[]
                {
                    new PointF(cx - r * 0.85f, cy + r * 0.5f),
                    new PointF(cx + r * 0.85f, cy + r * 0.5f),
                    new PointF(cx, cy + r * 2.1f)
                });
                g.FillPath(br, path);
            }
        }

        // Iconos de la barra lateral: 0 = perfil, 1 = inicio, 2 = paradas, 3 = rastreo
        static Bitmap CrearIcono(int tipo, Color color)
        {
            int s = 64;
            var bmp = new Bitmap(s, s);
            using (var g = Graphics.FromImage(bmp))
            using (var br = new SolidBrush(color))
            using (var suave = new SolidBrush(Color.FromArgb(150, color)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                switch (tipo)
                {
                    case 0: // perfil
                        g.FillEllipse(br, 4, 4, 56, 56);
                        g.CompositingMode = CompositingMode.SourceCopy;
                        g.FillEllipse(Brushes.Transparent, 23, 14, 18, 18);
                        g.FillPie(Brushes.Transparent, 16, 34, 32, 32, 180, 180);
                        break;

                    case 1: // inicio
                        g.FillPolygon(br, new[]
                        {
                            new PointF(32, 5), new PointF(61, 33), new PointF(52, 33),
                            new PointF(52, 58), new PointF(12, 58), new PointF(12, 33), new PointF(3, 33)
                        });
                        g.CompositingMode = CompositingMode.SourceCopy;
                        g.FillRectangle(Brushes.Transparent, 26, 40, 12, 18);
                        break;

                    case 2: // paradas
                        DibujarPin(g, br, 24, 22, 14);
                        DibujarPin(g, suave, 44, 40, 10);
                        g.CompositingMode = CompositingMode.SourceCopy;
                        g.FillEllipse(Brushes.Transparent, 18, 16, 12, 12);
                        g.FillEllipse(Brushes.Transparent, 40, 36, 8, 8);
                        break;

                    default: // rastreo (camión)
                        using (var body = Ruta(new Rectangle(10, 4, 44, 48), 14))
                            g.FillPath(br, body);
                        g.FillRectangle(br, 14, 50, 9, 10);
                        g.FillRectangle(br, 41, 50, 9, 10);
                        g.CompositingMode = CompositingMode.SourceCopy;
                        g.FillRectangle(Brushes.Transparent, 16, 11, 32, 16);
                        g.FillEllipse(Brushes.Transparent, 17, 36, 7, 7);
                        g.FillEllipse(Brushes.Transparent, 40, 36, 7, 7);
                        break;
                }
            }
            return bmp;
        }

        static bool Dentro(Control padre, Control c)
        {
            for (Control q = c.Parent; q != null; q = q.Parent)
                if (q == padre) return true;
            return false;
        }

        // sanMiguel = false -> azul (Indeco), true -> verde (San Miguel)
        // Los eventos van en este orden: perfil, inicio, paradas, rastreo
        public static void AplicarRuta(Form f, bool sanMiguel,
            EventHandler alPerfil, EventHandler alInicio, EventHandler alParadas, EventHandler alRastreo)
        {
            Color normal = sanMiguel ? Verde : Azul;
            Color osc = sanMiguel ? VerdeOsc : AzulOsc;

            f.WindowState = FormWindowState.Normal;
            Size tam = f.ClientSize;

            // Panel de datos (tiempo total, primera salida...): el más chico que tenga 4+ textos
            Panel datos = Todos(f).OfType<Panel>()
                .Where(p => Todos(p).OfType<Label>().Count() >= 4)
                .OrderBy(p => p.Width * p.Height).FirstOrDefault();

            // 1) Subir los controles al formulario (menos lo de adentro del panel de datos)
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => (c is Panel || c is GroupBox) && c != datos).ToList();
            foreach (Control c in todos)
            {
                if (Dentro(datos, c)) continue;
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            // 2) Ocultar la barra lateral vieja (todo lo que está a la izquierda de los botones)
            string[] nombres = { "btnPerfil", "btnInicio", "btnParadas", "btnRastreo" };
            int limite = nombres.Select(n => Buscar<Control>(f, n)).Where(c => c != null)
                                .Select(c => c.Right).DefaultIfEmpty(115).Max();
            foreach (Control c in f.Controls.Cast<Control>().ToList())
                if (!(c is Panel) && c.Right <= limite + 6) c.Visible = false;

            // 3) Identificar mapa, logo y título
            var pics = f.Controls.OfType<PictureBox>().Where(p => p.Right > limite + 6)
                        .OrderByDescending(p => p.Width * p.Height).ToList();
            PictureBox mapa = pics.FirstOrDefault();
            PictureBox logo = pics.Skip(1).FirstOrDefault();

            var labels = f.Controls.OfType<Label>().Where(l => l.Right > limite + 6).ToList();
            Label titulo = labels.FirstOrDefault(l => l.Text.ToUpper().Contains("RUTA")) ?? labels.FirstOrDefault();

            // 4) Ventana sin barra, tamaño fijo
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;

            // 5) Mapa con esquinas redondeadas
            if (mapa != null)
            {
                mapa.BackColor = Tarjeta;
                if (mapa.Image != null)
                {
                    // Ajustar la caja al tamaño real de la imagen para que no queden franjas
                    float prop = (float)mapa.Image.Width / mapa.Image.Height;
                    int nw = mapa.Width, nh = mapa.Height;
                    if ((float)mapa.Width / mapa.Height > prop) nw = (int)(mapa.Height * prop);
                    else nh = (int)(mapa.Width / prop);
                    mapa.SetBounds(mapa.Left + (mapa.Width - nw) / 2, mapa.Top + (mapa.Height - nh) / 2, nw, nh);
                    mapa.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                mapa.Region = new Region(Ruta(new Rectangle(0, 0, mapa.Width, mapa.Height), 40));
            }

            // 6) Título centrado sobre el mapa
            if (titulo != null)
            {
                titulo.AutoSize = true;
                titulo.BackColor = Color.Transparent;
                titulo.Text = titulo.Text.ToUpper();
                titulo.Font = new Font("Century Gothic", 20f, FontStyle.Bold);
                titulo.ForeColor = Color.FromArgb(55, 65, 85);
                int centro = mapa != null ? mapa.Left + mapa.Width / 2 : W / 2;
                titulo.Location = new Point(centro - titulo.PreferredWidth / 2, 24);
                titulo.BringToFront();
            }

            // 7) Logo sin fondo, a la izquierda del botón de cerrar
            if (logo != null)
            {
                logo.SizeMode = PictureBoxSizeMode.Zoom;
                logo.BackColor = Color.Transparent;
                try { logo.Image = QuitarFondoBlanco(new Bitmap(logo.Image)); }
                catch { }
                logo.Location = new Point(W - 64 - 16 - logo.Width, 20);
                logo.BringToFront();
            }

            // 8) Panel de datos redondeado (mismo color que el menú: azul en Indeco, verde en San Miguel)
            if (datos != null)
            {
                datos.BackColor = normal;
                datos.Region = new Region(Ruta(new Rectangle(0, 0, datos.Width, datos.Height), 40));
                foreach (Label l in Todos(datos).OfType<Label>().ToList())
                {
                    int cx = l.Left + l.Width / 2;
                    bool auto = l.AutoSize;
                    l.BackColor = Color.Transparent;
                    l.ForeColor = Color.White;
                    l.Font = new Font("Century Gothic", l.Font.Size, FontStyle.Bold);
                    if (auto) l.Left = cx - l.PreferredWidth / 2;
                }
            }

            // 9) Barra lateral cuadrada: perfil, inicio, paradas y rastreo.
            //    En blanco al pasar el mouse o si es la página actual; si no, del color de la ruta.
            int barW = 84, btnH = 80;
            Panel barra = new Panel
            {
                BackColor = normal,
                Bounds = new Rectangle(30, 30, barW, H - 60)
            };
            barra.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(barra);

            var def = new[]
            {
                new { Nombre = "btnPerfil",  Tipo = 0, Sel = false, Click = alPerfil },
                new { Nombre = "btnInicio",  Tipo = 1, Sel = true,  Click = alInicio },
                new { Nombre = "btnParadas", Tipo = 2, Sel = false, Click = alParadas },
                new { Nombre = "btnRastreo", Tipo = 3, Sel = false, Click = alRastreo }
            };
            for (int i = 0; i < def.Length; i++)
            {
                Control viejo = Buscar<Control>(f, def[i].Nombre);
                EventHandler click = def[i].Click ?? (viejo != null ? ObtenerClick(viejo) : null);

                BotonRedondeado b = new BotonRedondeado
                {
                    Text = "",
                    Size = new Size(barW, btnH),
                    Location = new Point(0, 20 + i * btnH),
                    RadioMax = 0,
                    ColorFondoPadre = normal,
                    ColorNormal = def[i].Sel ? Color.White : normal,
                    ColorHover = Color.White,
                    Icono = CrearIcono(def[i].Tipo, def[i].Sel ? normal : Color.White),
                    IconoHover = CrearIcono(def[i].Tipo, normal),
                    IconoCentrado = true,
                    TamIcono = 50
                };
                if (click != null && !def[i].Sel) b.Click += click;   // la casita no hace nada
                if (def[i].Sel) b.Cursor = Cursors.Default;
                barra.Controls.Add(b);                                // esta línea muestra los botones
            }

            // 10) Botón de cerrar
            BotonRedondeado btnCerrar = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                Location = new Point(W - 64, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = Tarjeta
            };
            btnCerrar.Click += (s, a) => System.Windows.Forms.Application.Exit();
            f.Controls.Add(btnCerrar);
            btnCerrar.BringToFront();

            // 11) Flecha de regresar al menú principal (a la derecha de la barra lateral)
            //     Usa el mismo evento que el botón de inicio (abre FrmMenuPrincipal)
            BotonRedondeado btnVolver = new BotonRedondeado
            {
                Text = "",
                Size = new Size(38, 38),
                Location = new Point(30 + barW + 20, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(200, 208, 225),
                ColorFondoPadre = Tarjeta,
                Icono = CrearFlecha(osc),
                IconoHover = CrearFlecha(osc),
                IconoCentrado = true,
                TamIcono = 22
            };
            if (alInicio != null) btnVolver.Click += alInicio;
            f.Controls.Add(btnVolver);
            btnVolver.BringToFront();

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // =====================================================
        //        RASTREO (FrmRastreoIndeco / FrmRastreoSanMiguel ...)
        // =====================================================

        // Flecha hacia la izquierda para el botón de regresar
        static Bitmap CrearFlecha(Color color)
        {
            int s = 64;
            var bmp = new Bitmap(s, s);
            using (var g = Graphics.FromImage(bmp))
            using (var pen = new Pen(color, 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.DrawLine(pen, 54, 32, 12, 32);
                g.DrawLines(pen, new[] { new PointF(28, 16), new PointF(12, 32), new PointF(28, 48) });
            }
            return bmp;
        }

        // Deja una etiqueta como "pastilla" de color con esquinas redondeadas
        static void Pastilla(Label l, Color fondo, float tamano, int x, int y, int w, int h)
        {
            l.Visible = true;
            l.AutoSize = false;
            l.BackColor = fondo;
            l.ForeColor = Color.White;
            l.Font = new Font("Century Gothic", tamano, FontStyle.Bold);
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.SetBounds(x, y, w, h);
            l.Region = new Region(Ruta(new Rectangle(0, 0, w, h), 30));
            l.BringToFront();
        }

        // sanMiguel = false -> azul (Indeco), true -> verde (San Miguel)
        // Busca por nombre: cmbCamion, pnlEstado, lblVuelta, dtgParadas y btnRegresar
        // Estructura: cabecera de color arriba (regresar, título, logo y cerrar) y todo lo demás centrado en una columna
        public static void AplicarRastreo(Form f, bool sanMiguel, EventHandler alRegresar)
        {
            Color normal = sanMiguel ? Verde : Azul;
            Color osc = sanMiguel ? VerdeOsc : AzulOsc;

            ComboBox cmb = Buscar<ComboBox>(f, "cmbCamion");
            Panel pnlEstado = Buscar<Panel>(f, "pnlEstado");
            Label lblVuelta = Buscar<Label>(f, "lblVuelta");
            DataGridView dtg = Buscar<DataGridView>(f, "dtgParadas");
            Button btnRegresar = Buscar<Button>(f, "btnRegresar");
            if (cmb == null || pnlEstado == null) return;

            f.WindowState = FormWindowState.Normal;
            f.AutoScroll = false;   // sin barras de desplazamiento del propio formulario
            Size tam = f.ClientSize;

            // 1) Subir los controles al formulario (menos lo de adentro del panel de estado)
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => (c is Panel || c is GroupBox) && c != pnlEstado).ToList();
            foreach (Control c in todos)
            {
                if (Dentro(pnlEstado, c)) continue;
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;
            if (dtg != null) dtg.Visible = false;   // solo se usa para leer las paradas

            // 2) Identificar controles: el logo es la imagen que está más a la derecha, las demás se ocultan
            PictureBox logo = f.Controls.OfType<PictureBox>().Where(p => p.Image != null)
                               .OrderByDescending(p => p.Left).FirstOrDefault();
            foreach (PictureBox p in f.Controls.OfType<PictureBox>().ToList())
                if (p != logo) p.Visible = false;

            var labels = f.Controls.OfType<Label>().ToList();
            Label titulo = labels.FirstOrDefault(l => l.Text.ToUpper().Contains("RASTREO"));
            Label lblEstado = labels.FirstOrDefault(l => l.Text.ToUpper().Trim() == "ESTADO");
            Label lblCamion = labels.FirstOrDefault(l => l.Text.ToUpper().Contains("CAMI"));
            foreach (Label l in labels)
                if (l != titulo && l != lblEstado && l != lblCamion && l != lblVuelta) l.Visible = false;

            // 3) Ventana sin barra, tamaño fijo
            tam = new Size(Math.Max(tam.Width, 900), Math.Max(tam.Height, 660));
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;

            // 4) Cabecera de color con esquinas redondeadas (regresar, título, logo y cerrar)
            Panel cabecera = CrearCabecera(f, normal, osc, titulo, logo, btnRegresar, alRegresar);

            // 5) Selector de camión: etiqueta + combo centrados debajo de la cabecera
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = Color.White;
            cmb.ForeColor = Texto;
            cmb.Font = new Font("Century Gothic", 11f, FontStyle.Regular);
            cmb.Width = 300;

            if (lblCamion != null)
            {
                lblCamion.AutoSize = true;
                lblCamion.BackColor = Color.Transparent;
                lblCamion.Text = lblCamion.Text.ToUpper();
                lblCamion.Font = new Font("Century Gothic", 11f, FontStyle.Bold);
                lblCamion.ForeColor = AzulOsc;
            }

            int yCombo = cabecera.Bottom + 22;
            int anchoSel = (lblCamion != null ? lblCamion.PreferredWidth + 16 : 0) + cmb.Width;
            int xSel = (W - anchoSel) / 2;
            if (lblCamion != null)
            {
                lblCamion.Location = new Point(xSel, yCombo + (cmb.Height - lblCamion.PreferredHeight) / 2);
                xSel += lblCamion.PreferredWidth + 16;
            }
            cmb.Location = new Point(xSel, yCombo);

            // La etiqueta de vuelta ya no se muestra (el código sigue escribiendo en ella, pero queda oculta)
            if (lblVuelta != null)
            {
                lblVuelta.Visible = false;
                lblVuelta.VisibleChanged += (s, a) => { if (lblVuelta.Visible) lblVuelta.Visible = false; };
            }

            // 6) Encabezado "Estado" centrado
            int yEstado = cmb.Bottom + 16;
            int hEstado = 44;
            if (lblEstado != null)
            {
                lblEstado.Text = lblEstado.Text.ToUpper();
                Pastilla(lblEstado, normal, 16f, (W - 320) / 2, yEstado, 320, hEstado);
            }

            // 7) Leyenda: Paso / No paso (mismos colores que MostrarParadas: verde en San Miguel, azul en Indeco)
            int yLeyenda = yEstado + hEstado + 12;
            Label puntoPaso = new Label { Text = "●", AutoSize = true, BackColor = Color.Transparent, Font = new Font("Arial", 18f, FontStyle.Bold), ForeColor = sanMiguel ? Color.FromArgb(0, 200, 83) : Color.FromArgb(13, 71, 161) };
            Label textoPaso = NuevaEtiqueta("PASO", 12f);
            Label puntoNo = new Label { Text = "●", AutoSize = true, BackColor = Color.Transparent, Font = new Font("Arial", 18f, FontStyle.Bold), ForeColor = Color.LightGray };
            Label textoNo = NuevaEtiqueta("NO PASO", 12f);
            f.Controls.AddRange(new Control[] { puntoPaso, textoPaso, puntoNo, textoNo });

            int separacion = 60;
            int anchoLeyenda = puntoPaso.PreferredWidth + textoPaso.PreferredWidth + separacion + puntoNo.PreferredWidth + textoNo.PreferredWidth;
            int xl = (W - anchoLeyenda) / 2;
            Label[][] pares = { new[] { puntoPaso, textoPaso }, new[] { puntoNo, textoNo } };
            foreach (Label[] par in pares)
            {
                par[0].Location = new Point(xl, yLeyenda);
                xl += par[0].PreferredWidth;
                par[1].Location = new Point(xl, yLeyenda + (par[0].PreferredHeight - par[1].PreferredHeight) / 2);
                xl += par[1].PreferredWidth + separacion;
            }

            // 8) Panel de paradas redondeado y centrado (con scroll porque la lista crece)
            int yPanel = yLeyenda + puntoPaso.PreferredHeight + 12;
            int pw = Math.Min(W - 80, 640);
            // Marco redondeado: el panel va dentro (con Region directo su barra de desplazamiento se ve mal)
            PanelRedondeado marco = new PanelRedondeado
            {
                ColorFondoPadre = Tarjeta,
                ColorPanel = Color.FromArgb(238, 242, 250),
                ColorBorde = Color.FromArgb(200, 208, 225),
                Radio = 36,
                Bounds = new Rectangle((W - pw) / 2, yPanel, pw, H - 40 - yPanel)
            };
            marco.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(marco);
            pnlEstado.Parent = marco;
            pnlEstado.Visible = true;
            pnlEstado.BackColor = Color.FromArgb(238, 242, 250);
            pnlEstado.AutoScroll = true;
            pnlEstado.Bounds = new Rectangle(14, 14, marco.Width - 28, marco.Height - 28);

            // 9) Limpieza: ocultar cualquier botón o combo viejo que no sea parte del nuevo diseño
            foreach (Button b in f.Controls.OfType<Button>().ToList())
                if (!(b is BotonRedondeado)) b.Visible = false;
            foreach (ComboBox c in f.Controls.OfType<ComboBox>().ToList())
                if (c != cmb) c.Visible = false;

            // Quitar el resaltado azul del combo y repintar todo al mostrarse la ventana
            f.Shown += (s, a) => { f.ActiveControl = null; f.Invalidate(true); };

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // Cabecera de color con esquinas redondeadas: botón de regresar, título en blanco, logo y botón de cerrar.
        // Devuelve el panel; el resto de la pantalla se acomoda debajo de su borde inferior.
        static Panel CrearCabecera(Form f, Color normal, Color osc, Label titulo, PictureBox logo,
                                   Button btnRegresar, EventHandler alRegresar)
        {
            int hCab = 70;
            Panel cabecera = new Panel
            {
                BackColor = normal,
                Bounds = new Rectangle(30, 26, f.ClientSize.Width - 60, hCab)
            };
            cabecera.Region = new Region(Ruta(new Rectangle(0, 0, cabecera.Width, cabecera.Height), 44));
            cabecera.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(cabecera);

            // Título en blanco, centrado en la cabecera
            if (titulo != null)
            {
                titulo.Parent = cabecera;
                titulo.AutoSize = true;
                titulo.BackColor = Color.Transparent;
                titulo.Text = titulo.Text.ToUpper();
                titulo.Font = new Font("Century Gothic", 20f, FontStyle.Bold);
                titulo.ForeColor = Color.White;
                titulo.Location = new Point((cabecera.Width - titulo.PreferredWidth) / 2,
                                            (hCab - titulo.PreferredHeight) / 2);
                titulo.MouseDown += (s, a) => Arrastrar(f, a);
            }

            // Logo sin fondo sobre una placa blanca redondeada, a la izquierda del botón de cerrar
            if (logo != null)
            {
                logo.Parent = cabecera;
                logo.SizeMode = PictureBoxSizeMode.Zoom;
                logo.BackColor = Color.White;
                logo.Padding = new Padding(8, 4, 8, 4);
                try { logo.Image = QuitarFondoBlanco(new Bitmap(logo.Image)); }
                catch { }
                logo.Size = new Size(140, 56);
                logo.Location = new Point(cabecera.Width - 16 - 38 - 12 - logo.Width, (hCab - logo.Height) / 2);
                logo.Region = new Region(Ruta(new Rectangle(0, 0, logo.Width, logo.Height), 28));
            }

            // Botón de regresar (flecha) y de cerrar, dentro de la cabecera
            EventHandler click = alRegresar ?? (btnRegresar != null ? ObtenerClick(btnRegresar) : null);
            if (btnRegresar != null)
            {
                f.Controls.Remove(btnRegresar);
                btnRegresar.Dispose();
            }

            BotonRedondeado btnVolver = new BotonRedondeado
            {
                Text = "",
                Size = new Size(46, 46),
                Location = new Point(16, (hCab - 46) / 2),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.White,
                ColorFondoPadre = normal,
                Icono = CrearFlecha(osc),
                IconoHover = CrearFlecha(osc),
                IconoCentrado = true,
                TamIcono = 28
            };
            if (click != null) btnVolver.Click += click;
            cabecera.Controls.Add(btnVolver);

            BotonRedondeado btnCerrar = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                Location = new Point(cabecera.Width - 16 - 38, (hCab - 38) / 2),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = normal
            };
            btnCerrar.Click += (s, a) => System.Windows.Forms.Application.Exit();
            cabecera.Controls.Add(btnCerrar);

            return cabecera;
        }

        // =====================================================
        //        PARADAS (FrmParadasIndeco / FrmParadasSanMiguel ...)
        // =====================================================

        // sanMiguel = false -> azul (Indeco), true -> verde (San Miguel)
        // Busca por nombre: cmbUnidad, cmbHorario, cmbHorario2, dtgDatos y btnRegresar
        // Estructura: cabecera de color arriba, los tres filtros centrados en una fila y la tabla debajo
        public static void AplicarParadas(Form f, bool sanMiguel, EventHandler alRegresar)
        {
            Color normal = sanMiguel ? Verde : Azul;
            Color osc = sanMiguel ? VerdeOsc : AzulOsc;

            ComboBox cmbUnidad = Buscar<ComboBox>(f, "cmbUnidad");
            ComboBox cmbH1 = Buscar<ComboBox>(f, "cmbHorario");
            ComboBox cmbH2 = Buscar<ComboBox>(f, "cmbHorario2");
            DataGridView dtg = Buscar<DataGridView>(f, "dtgDatos");
            Button btnRegresar = Buscar<Button>(f, "btnRegresar");
            if (cmbUnidad == null || cmbH1 == null || cmbH2 == null || dtg == null) return;

            f.WindowState = FormWindowState.Normal;
            f.AutoScroll = false;   // sin barras de desplazamiento del propio formulario
            Size tam = f.ClientSize;

            // 1) Subir todos los controles al formulario y ocultar los paneles viejos
            //    (Todos ya no devuelve las barras internas de la tabla)
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => c is Panel || c is GroupBox).ToList();
            foreach (Control c in todos)
            {
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            // 2) Identificar controles: el logo es la imagen que está más a la derecha, las demás se ocultan
            PictureBox logo = f.Controls.OfType<PictureBox>().Where(p => p.Image != null)
                               .OrderByDescending(p => p.Left).FirstOrDefault();
            foreach (PictureBox p in f.Controls.OfType<PictureBox>().ToList())
                if (p != logo) p.Visible = false;

            // Solo se conserva el título; las etiquetas de los filtros se crean de nuevo con el estilo
            var labels = f.Controls.OfType<Label>().ToList();
            Label titulo = labels.FirstOrDefault(l => l.Text.ToUpper().Contains("PARADAS")) ?? labels.FirstOrDefault();
            foreach (Label l in labels)
                if (l != titulo) l.Visible = false;

            // 3) Ventana sin barra, tamaño fijo
            tam = new Size(Math.Max(tam.Width, 900), Math.Max(tam.Height, 600));
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;

            // 4) Cabecera de color con esquinas redondeadas
            Panel cabecera = CrearCabecera(f, normal, osc, titulo, logo, btnRegresar, alRegresar);

            // 5) Filtros: Unidad, Horario 1 y Horario 2 centrados en una fila
            Label[] etiquetas = { NuevaEtiqueta("UNIDAD", 11f), NuevaEtiqueta("HORARIO 1", 11f), NuevaEtiqueta("HORARIO 2", 11f) };
            ComboBox[] combos = { cmbUnidad, cmbH1, cmbH2 };
            f.Controls.AddRange(etiquetas);

            int gapGrupo = 30, gapEtiqueta = 12;
            int anchoTextos = etiquetas.Sum(l => l.PreferredWidth) + gapEtiqueta * 3 + gapGrupo * 2;
            int sobra = Math.Max(0, W - 100 - anchoTextos);
            int wHorario = Math.Min(170, Math.Max(90, sobra / 4));
            int wUnidad = Math.Min(300, Math.Max(140, sobra - wHorario * 2));
            int[] anchos = { wUnidad, wHorario, wHorario };

            int xf = (W - (anchoTextos + anchos.Sum())) / 2;
            int yFiltros = cabecera.Bottom + 22;
            for (int i = 0; i < 3; i++)
            {
                combos[i].FlatStyle = FlatStyle.Flat;
                combos[i].BackColor = Color.White;
                combos[i].ForeColor = Texto;
                combos[i].Font = new Font("Century Gothic", 11f, FontStyle.Regular);
                combos[i].Width = anchos[i];

                etiquetas[i].Location = new Point(xf, yFiltros + (combos[i].Height - etiquetas[i].PreferredHeight) / 2);
                xf += etiquetas[i].PreferredWidth + gapEtiqueta;
                combos[i].Location = new Point(xf, yFiltros);
                xf += anchos[i] + gapGrupo;
            }

            // 6) Tabla: encabezado del color de la ruta, filas alternadas y esquinas redondeadas
            int yTabla = cmbUnidad.Bottom + 22;
            typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                                .SetValue(dtg, true, null);
            dtg.Visible = true;
            // Marco redondeado: la tabla va dentro (con Region directo su barra de desplazamiento se ve mal)
            PanelRedondeado marco = new PanelRedondeado
            {
                ColorFondoPadre = Tarjeta,
                ColorPanel = Color.FromArgb(238, 242, 250),
                ColorBorde = Color.FromArgb(200, 208, 225),
                Radio = 36,
                Bounds = new Rectangle(30, yTabla, W - 60, H - 40 - yTabla)
            };
            marco.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(marco);
            dtg.Parent = marco;
            dtg.Bounds = new Rectangle(14, 14, marco.Width - 28, marco.Height - 28);
            dtg.BorderStyle = BorderStyle.None;
            dtg.BackgroundColor = Color.FromArgb(238, 242, 250);
            dtg.GridColor = Color.FromArgb(214, 221, 235);
            dtg.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dtg.EnableHeadersVisualStyles = false;
            dtg.RowHeadersVisible = false;
            dtg.AllowUserToAddRows = false;
            dtg.AllowUserToResizeRows = false;
            dtg.ReadOnly = true;
            dtg.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dtg.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dtg.ColumnHeadersHeight = 42;
            dtg.ColumnHeadersDefaultCellStyle.BackColor = normal;
            dtg.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dtg.ColumnHeadersDefaultCellStyle.SelectionBackColor = normal;
            dtg.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dtg.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 11f, FontStyle.Bold);
            dtg.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dtg.RowTemplate.Height = 32;
            dtg.DefaultCellStyle.BackColor = Color.White;
            dtg.DefaultCellStyle.ForeColor = Texto;
            dtg.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 225, 245);
            dtg.DefaultCellStyle.SelectionForeColor = AzulOsc;
            dtg.DefaultCellStyle.Font = new Font("Century Gothic", 10.5f, FontStyle.Regular);
            dtg.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dtg.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);

            // 7) Limpieza: ocultar cualquier botón o combo viejo que no sea parte del nuevo diseño
            foreach (Button b in f.Controls.OfType<Button>().ToList())
                if (!(b is BotonRedondeado)) b.Visible = false;
            foreach (ComboBox c in f.Controls.OfType<ComboBox>().ToList())
                if (!combos.Contains(c)) c.Visible = false;

            // El Horario 2 no puede ser anterior al Horario 1
            ValidarHorarios(f, cmbH1, cmbH2);

            // Quitar el resaltado azul del primer combo y repintar todo al mostrarse la ventana
            f.Shown += (s, a) => { f.ActiveControl = null; f.Invalidate(true); };

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // Si el Horario 2 queda antes que el Horario 1, avisa y regresa la selección anterior
        static void ValidarHorarios(Form f, ComboBox h1, ComboBox h2)
        {
            int bien1 = h1.SelectedIndex, bien2 = h2.SelectedIndex;   // última selección correcta
            bool corrigiendo = false;

            Func<bool> alReves = () =>
            {
                DateTime inicio, fin;
                return DateTime.TryParse(h1.GetItemText(h1.SelectedItem), out inicio) &&
                       DateTime.TryParse(h2.GetItemText(h2.SelectedItem), out fin) &&
                       fin.TimeOfDay < inicio.TimeOfDay;
            };

            Action guardar = () => { bien1 = h1.SelectedIndex; bien2 = h2.SelectedIndex; };

            EventHandler revisar = (s, e) =>
            {
                if (corrigiendo) return;
                if (!alReves()) { guardar(); return; }
                if (!f.Visible) return;   // todavía se están cargando los datos

                corrigiendo = true;
                ComboBox cambiado = (ComboBox)s;

                // Se espera a que la lista se cierre antes de mostrar el aviso
                f.BeginInvoke((Action)(() =>
                {
                    MostrarMensaje("El Horario 2 no puede ser anterior al Horario 1",
                                   "ATENCION!!!", TipoMensaje.Advertencia);

                    int anterior = cambiado == h1 ? bien1 : bien2;
                    if (anterior >= 0 && anterior < cambiado.Items.Count)
                        cambiado.SelectedIndex = anterior;

                    // Si aún no es válido, toma el primer Horario 2 que sí lo sea
                    for (int i = 0; i < h2.Items.Count && alReves(); i++)
                        h2.SelectedIndex = i;

                    guardar();
                    corrigiendo = false;
                }));
            };

            h1.SelectedIndexChanged += revisar;
            h2.SelectedIndexChanged += revisar;
            f.Shown += (s, e) => { if (!alReves()) guardar(); };
        }

        // =====================================================
        //                 PERFIL (FrmPerfil)
        // =====================================================

        // Avatar redondo: círculo claro con la silueta de usuario recortada por el borde
        static Bitmap CrearAvatar(int s)
        {
            var bmp = new Bitmap(s, s);
            using (var g = Graphics.FromImage(bmp))
            using (var path = new GraphicsPath())
            using (var fondo = new SolidBrush(Color.FromArgb(226, 232, 245)))
            using (var persona = new SolidBrush(Texto))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                path.AddEllipse(0, 0, s - 1, s - 1);
                g.FillPath(fondo, path);
                g.SetClip(path);
                g.FillEllipse(persona, s * 0.34f, s * 0.20f, s * 0.32f, s * 0.32f);
                g.FillEllipse(persona, s * 0.15f, s * 0.58f, s * 0.70f, s * 0.70f);
            }
            return bmp;
        }

        // Busca por nombre: btnRegresar, btnCerrarSesion, btnEditarDatos, lblUsuario y lblClave
        // Opcional: lblNombre (si existe, se muestra el campo "Nombre completo")
        // Los eventos que puso el diseñador se conservan solos
        public static void AplicarPerfil(Form f)
        {
            Button btnRegresar = Buscar<Button>(f, "btnRegresar");
            Button btnCerrarSesion = Buscar<Button>(f, "btnCerrarSesion");
            Button btnEditarDatos = Buscar<Button>(f, "btnEditarDatos");
            Label lblUsuario = Buscar<Label>(f, "lblUsuario");
            Label lblClave = Buscar<Label>(f, "lblClave");
            Label lblNombre = Buscar<Label>(f, "lblNombre");
            if (btnCerrarSesion == null || btnEditarDatos == null || lblUsuario == null || lblClave == null) return;

            f.WindowState = FormWindowState.Normal;
            f.AutoScroll = false;
            Size tam = f.ClientSize;

            // Los clicks del diseñador se copian antes de reemplazar los botones
            EventHandler clickRegresar = btnRegresar != null ? ObtenerClick(btnRegresar) : null;
            EventHandler clickCerrarSesion = ObtenerClick(btnCerrarSesion);
            EventHandler clickEditar = ObtenerClick(btnEditarDatos);

            // 1) Subir todos los controles al formulario y ocultar los paneles viejos
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => c is Panel || c is GroupBox).ToList();
            foreach (Control c in todos)
            {
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            // 2) Se conserva el título; imágenes y textos viejos se ocultan
            //    (lblUsuario, lblClave y lblNombre siguen recibiendo los datos, pero no se ven)
            foreach (PictureBox p in f.Controls.OfType<PictureBox>().ToList()) p.Visible = false;
            var labels = f.Controls.OfType<Label>().ToList();
            Label titulo = labels.FirstOrDefault(l => l != lblUsuario && l != lblClave && l != lblNombre &&
                                                      l.Text.ToUpper().Contains("PERFIL"));
            foreach (Label l in labels)
                if (l != titulo) l.Visible = false;

            // 3) Ventana sin barra, tamaño fijo
            tam = new Size(Math.Max(tam.Width, 760), Math.Max(tam.Height, 500));
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;

            // 4) Arriba: botón de regresar (pastilla azul), título centrado y cerrar
            if (titulo != null)
            {
                titulo.Visible = true;
                titulo.AutoSize = true;
                titulo.BackColor = Color.Transparent;
                titulo.Text = titulo.Text.ToUpper();
                titulo.Font = new Font("Century Gothic", 20f, FontStyle.Bold);
                titulo.ForeColor = Color.FromArgb(55, 65, 85);
                titulo.Location = new Point((W - titulo.PreferredWidth) / 2, 45 - titulo.PreferredHeight / 2);
                titulo.MouseDown += (s, a) => Arrastrar(f, a);
            }

            if (btnRegresar != null)
            {
                f.Controls.Remove(btnRegresar);
                btnRegresar.Dispose();
            }
            BotonRedondeado btnVolver = new BotonRedondeado
            {
                Text = "",
                Size = new Size(38, 38),
                Location = new Point(26, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(200, 208, 225),
                ColorFondoPadre = Tarjeta,
                Icono = CrearFlecha(AzulOsc),
                IconoHover = CrearFlecha(AzulOsc),
                IconoCentrado = true,
                TamIcono = 22
            };
            if (clickRegresar != null) btnVolver.Click += clickRegresar;
            f.Controls.Add(btnVolver);

            BotonRedondeado btnCerrarX = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                Location = new Point(W - 64, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = Tarjeta
            };
            btnCerrarX.Click += (s, a) => System.Windows.Forms.Application.Exit();
            f.Controls.Add(btnCerrarX);

            // 5) Botones de abajo: EDITAR DATOS (verde) y CERRAR SESIÓN (azul)
            BotonRedondeado btnEditar = Reemplazar(f, btnEditarDatos, Verde, VerdeOsc, clickEditar);
            btnEditar.Text = "EDITAR DATOS";
            BotonRedondeado btnCerrar = Reemplazar(f, btnCerrarSesion, Azul, AzulOsc, clickCerrarSesion);
            btnCerrar.Text = "CERRAR SESIÓN";

            int bw = 230, bh = 56, gap = 40;
            int bx = (W - (bw * 2 + gap)) / 2;
            int by = H - 40 - bh;
            btnEditar.SetBounds(bx, by, bw, bh);
            btnCerrar.SetBounds(bx + bw + gap, by, bw, bh);

            // 6) Campos del panel: [Nombre completo], Usuario y Contraseña
            bool hayNombre = lblNombre != null;
            string[] textos = hayNombre
                ? new[] { "NOMBRE COMPLETO", "USUARIO", "CONTRASEÑA" }
                : new[] { "USUARIO", "CONTRASEÑA" };
            Label[] origen = hayNombre
                ? new[] { lblNombre, lblUsuario, lblClave }
                : new[] { lblUsuario, lblClave };
            int n = origen.Length;

            Label[] etiquetas = textos.Select(t => NuevaEtiqueta(t, 11f)).ToArray();
            int hEti = etiquetas[0].PreferredHeight, hCampo = 46, gapF = 14, pad = 26;
            int filaH = hEti + 4 + hCampo;
            int ph = n * filaH + (n - 1) * gapF + pad * 2;

            int yTop = 84;
            int yBody = yTop + Math.Max(0, (by - 20 - yTop - ph) / 2);
            int margenL = 60, colAvW = 240;
            int infoX = margenL + colAvW + 20;
            int infoW = W - 60 - infoX;

            PanelRedondeado pnlInfo = new PanelRedondeado
            {
                ColorFondoPadre = Tarjeta,
                ColorPanel = Color.FromArgb(238, 242, 250),
                ColorBorde = Color.FromArgb(200, 208, 225),
                Radio = 36,
                Bounds = new Rectangle(infoX, yBody, infoW, ph)
            };
            pnlInfo.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(pnlInfo);

            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se eliminó el PictureBox del ojo, sus eventos y la variable 'mostrando' en AplicarPerfil.
            // POR QUÉ: Como la contraseña ahora se guarda cifrada con SHA-256 (irreversible), en el perfil solo se muestran
            // puntos fijos ("••••••••"). Dejar el ojo sin función sería un control muerto (mala práctica de UX).
            int campoX = 24, campoW = infoW - 48;

            for (int i = 0; i < n; i++)
            {
                int yFila = pad + i * (filaH + gapF);
                var rect = new Rectangle(campoX, yFila + hEti + 4, campoW, hCampo);
                pnlInfo.Campos.Add(rect);

                etiquetas[i].Parent = pnlInfo;
                etiquetas[i].Left = campoX + 8;
                etiquetas[i].Top = yFila;

                Label fuente = origen[i];
                bool esClave = fuente == lblClave;

                Label disp = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    BackColor = Color.White,
                    ForeColor = Texto,
                    Font = new Font("Century Gothic", 12f, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Bounds = new Rectangle(rect.Left + 16, rect.Top + 4, rect.Width - 32, rect.Height - 8)
                };
                disp.Parent = pnlInfo;

                Action refrescar = () =>
                    disp.Text = esClave ? new string('•', fuente.Text.Length) : fuente.Text;
                fuente.TextChanged += (s, a) => refrescar();
                refrescar();
            }
            // --------------------- FIN DE CAMBIO ----------------------

            // 7) Avatar redondo con el usuario debajo (a la izquierda del panel)
            int dAv = 170;
            int altoAv = dAv + 12 + 28;
            int yAv = yBody + Math.Max(0, (ph - altoAv) / 2);
            int cxAv = margenL + colAvW / 2;

            PictureBox avatar = new PictureBox
            {
                Image = CrearAvatar(dAv),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Size = new Size(dAv, dAv),
                Location = new Point(cxAv - dAv / 2, yAv)
            };
            f.Controls.Add(avatar);

            Label usuarioAv = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                ForeColor = Texto,
                Font = new Font("Century Gothic", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(cxAv - colAvW / 2, yAv + dAv + 12, colAvW, 28),
                Text = lblUsuario.Text
            };
            lblUsuario.TextChanged += (s, a) => usuarioAv.Text = lblUsuario.Text;
            f.Controls.Add(usuarioAv);

            // 8) Limpieza: ocultar botones viejos que no sean del nuevo diseño
            foreach (Button b in f.Controls.OfType<Button>().ToList())
                if (!(b is BotonRedondeado)) b.Visible = false;

            f.Shown += (s, a) => { f.ActiveControl = null; f.Invalidate(true); };

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // =====================================================
        //              EDITAR DATOS (FrmEditarDatos)
        // =====================================================
        // Busca por nombre: txtUsuario, txtClave, btnConfirmar y btnCancelar
        // Es una ventana modal, por eso la ✕ solo la cierra (no cierra toda la aplicación)
        public static void AplicarEditarDatos(Form f)
        {
            TextBox txtUsuario = Buscar<TextBox>(f, "txtUsuario");
            TextBox txtClave = Buscar<TextBox>(f, "txtClave");
            Button btnConfirmar = Buscar<Button>(f, "btnConfirmar");
            Button btnCancelar = Buscar<Button>(f, "btnCancelar");
            if (txtUsuario == null || txtClave == null || btnConfirmar == null || btnCancelar == null) return;

            f.WindowState = FormWindowState.Normal;
            f.AutoScroll = false;
            Size tam = f.ClientSize;

            // Los clicks del diseñador se copian antes de reemplazar los botones
            EventHandler clickConfirmar = ObtenerClick(btnConfirmar);
            EventHandler clickCancelar = ObtenerClick(btnCancelar);

            // 1) Subir todos los controles al formulario y ocultar los paneles viejos
            var todos = Todos(f).ToList();
            var viejos = todos.Where(c => c is Panel || c is GroupBox).ToList();
            foreach (Control c in todos)
            {
                if (c.Parent != f) CambiarPadre(f, c, f);
                c.Dock = DockStyle.None;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            foreach (Control p in viejos) p.Visible = false;

            // 2) Se conserva el título; las etiquetas de los campos se crean de nuevo con el estilo
            foreach (PictureBox p in f.Controls.OfType<PictureBox>().ToList()) p.Visible = false;
            var labels = f.Controls.OfType<Label>().ToList();
            Label titulo = labels.FirstOrDefault(l => l.Text.ToUpper().Contains("MODIFICA"))
                           ?? labels.OrderByDescending(l => l.Text.Length).FirstOrDefault();
            foreach (Label l in labels)
                if (l != titulo) l.Visible = false;

            // 3) Ventana sin barra, tamaño fijo
            tam = new Size(Math.Max(tam.Width, 760), Math.Max(tam.Height, 480));
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = tam;
            f.MinimumSize = f.Size;
            f.MaximumSize = f.Size;
            f.BackColor = FondoVentana;
            ActivarDobleBuffer(f);

            int W = tam.Width, H = tam.Height;

            // 4) Título centrado
            int yTituloFin = 70;
            if (titulo != null)
            {
                titulo.Visible = true;
                titulo.AutoSize = true;
                titulo.BackColor = Color.Transparent;
                titulo.Text = titulo.Text.ToUpper();
                titulo.Font = new Font("Century Gothic", 20f, FontStyle.Bold);
                titulo.ForeColor = Color.FromArgb(55, 65, 85);
                titulo.Location = new Point((W - titulo.PreferredWidth) / 2, 45 - titulo.PreferredHeight / 2);
                titulo.MouseDown += (s, a) => Arrastrar(f, a);
                yTituloFin = titulo.Bottom;
            }

            // 5) Botones de abajo: CONFIRMAR (verde) y CANCELAR (azul), mismo orden que el diseñador
            BotonRedondeado btnOk = Reemplazar(f, btnConfirmar, Verde, VerdeOsc, clickConfirmar);
            btnOk.Text = "CONFIRMAR";
            BotonRedondeado btnNo = Reemplazar(f, btnCancelar, Azul, AzulOsc, clickCancelar);
            btnNo.Text = "CANCELAR";

            int bw = 230, bh = 56, gap = 40;
            int bx = (W - (bw * 2 + gap)) / 2;
            int by = H - 40 - bh;
            btnOk.SetBounds(bx, by, bw, bh);
            btnNo.SetBounds(bx + bw + gap, by, bw, bh);

            // 6) Panel redondeado con los dos campos (etiqueta a la izquierda, campo a la derecha)
            int pw = Math.Min(W - 120, 640), ph = 192;
            int yPanel = yTituloFin + Math.Max(20, (by - yTituloFin - ph) / 2);
            PanelRedondeado pnl = new PanelRedondeado
            {
                ColorFondoPadre = Tarjeta,
                ColorPanel = Color.FromArgb(238, 242, 250),
                ColorBorde = Color.FromArgb(200, 208, 225),
                Radio = 36,
                Bounds = new Rectangle((W - pw) / 2, yPanel, pw, ph)
            };
            pnl.MouseDown += (s, a) => Arrastrar(f, a);
            f.Controls.Add(pnl);

            Label lblUsuario = NuevaEtiqueta("USUARIO NUEVO", 11f);
            Label lblClave = NuevaEtiqueta("CLAVE NUEVA", 11f);

            foreach (TextBox t in new[] { txtUsuario, txtClave })
            {
                t.Visible = true;
                t.BorderStyle = BorderStyle.None;
                t.BackColor = Color.White;
                t.ForeColor = Texto;
                t.Font = new Font("Century Gothic", 12f, FontStyle.Regular);
            }

            // Ojito: la clave se ve mientras se mantiene presionado
            Bitmap ojoCerrado = CrearOjo(false, Texto);
            Bitmap ojoAbierto = CrearOjo(true, AzulOsc);
            PictureBox ojo = new PictureBox
            {
                Size = new Size(26, 26),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Image = ojoCerrado
            };
            txtClave.UseSystemPasswordChar = false;
            txtClave.PasswordChar = '*';
            ojo.MouseDown += (s, a) =>
            {
                if (a.Button != MouseButtons.Left) return;
                txtClave.PasswordChar = '\0';
                ojo.Image = ojoAbierto;
            };
            ojo.MouseUp += (s, a) => { txtClave.PasswordChar = '*'; ojo.Image = ojoCerrado; };
            ojo.MouseLeave += (s, a) => { txtClave.PasswordChar = '*'; ojo.Image = ojoCerrado; };

            foreach (Control c in new Control[] { lblUsuario, lblClave, txtUsuario, txtClave, ojo })
                c.Parent = pnl;

            int campoX = 215, campoW = pw - 36 - campoX;
            int[] filas = { 36, 36 + 46 + 28 };
            TextBox[] cajas = { txtUsuario, txtClave };
            Label[] etiquetas = { lblUsuario, lblClave };
            for (int i = 0; i < 2; i++)
            {
                var rect = new Rectangle(campoX, filas[i], campoW, 46);
                pnl.Campos.Add(rect);

                etiquetas[i].Left = 36;
                etiquetas[i].Top = rect.Top + (rect.Height - etiquetas[i].PreferredHeight) / 2;

                int derecha = (i == 1) ? 44 : 16;
                cajas[i].Left = rect.Left + 16;
                cajas[i].Width = rect.Width - 16 - derecha;
                cajas[i].Top = rect.Top + (rect.Height - cajas[i].Height) / 2;
            }
            ojo.Location = new Point(campoX + campoW - 12 - ojo.Width, filas[1] + (46 - ojo.Height) / 2);

            // 7) Botón de cerrar (X redonda): solo cierra esta ventana
            BotonRedondeado btnX = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Size = new Size(38, 38),
                Location = new Point(W - 64, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = Tarjeta
            };
            btnX.Click += (s, a) => f.Close();
            f.Controls.Add(btnX);
            btnX.BringToFront();

            f.Shown += (s, a) => { f.ActiveControl = txtUsuario; f.Invalidate(true); };

            f.Paint += (s, a) => DibujarTarjeta(f, a.Graphics);
            f.MouseDown += (s, a) => Arrastrar(f, a);
            f.Invalidate();
        }

        // Etiqueta + caja de texto dentro de un campo redondeado
        static void ColocarCampo(PanelRedondeado pnl, Label lbl, TextBox txt, Control extra, int cx, int ancho, ref int y)
        {
            int izq = cx - ancho / 2;
            if (lbl != null)
            {
                lbl.Left = izq + 8;
                lbl.Top = y;
                y += lbl.PreferredHeight + 4;
            }

            var rect = new Rectangle(izq, y, ancho, 46);
            pnl.Campos.Add(rect);

            int derecha = extra != null ? 44 : 16;
            txt.Left = rect.Left + 16;
            txt.Width = rect.Width - 16 - derecha;
            txt.Top = rect.Top + (rect.Height - txt.Height) / 2;

            if (extra != null)
                extra.Location = new Point(rect.Right - 12 - extra.Width, rect.Top + (rect.Height - extra.Height) / 2);

            y += rect.Height;
        }

        // Cambia un botón del diseñador por uno redondeado en la misma posición
        static BotonRedondeado Reemplazar(Form f, Button viejo, Color normal, Color hover, EventHandler click)
        {
            var nuevo = new BotonRedondeado
            {
                Text = viejo.Text.ToUpper(),
                Font = new Font("Century Gothic", 12f, FontStyle.Bold),
                Bounds = viejo.Bounds,
                ColorNormal = normal,
                ColorHover = hover,
                ColorFondoPadre = Tarjeta
            };
            nuevo.Click += click;
            f.Controls.Remove(viejo);
            viejo.Dispose();
            f.Controls.Add(nuevo);
            return nuevo;
        }

        // =====================================================
        //          MENSAJES (en lugar de MessageBox)
        // =====================================================
        static readonly Color Rojo = Color.FromArgb(202, 6, 6);   // #CA0606 para la ventana

        public static void MostrarMensaje(string mensaje, string titulo = "ATENCION!!!",
                                          TipoMensaje tipo = TipoMensaje.Error)
        {
            using (Form f = CrearMensaje(mensaje, titulo, tipo, false))
                f.ShowDialog();
        }

        // Devuelve true si el usuario elige SÍ
        public static bool Confirmar(string mensaje, string titulo = "CONFIRMAR")
        {
            using (Form f = CrearMensaje(mensaje, titulo, TipoMensaje.Advertencia, true))
                return f.ShowDialog() == DialogResult.Yes;
        }

        static Form CrearMensaje(string mensaje, string titulo, TipoMensaje tipo, bool pregunta)
        {
            Color color = tipo == TipoMensaje.Exito ? VerdeOsc : Rojo;
            Color colorTitulo = Color.FromArgb(55, 65, 85);   // el de los títulos del proyecto

            Font fuenteTitulo = new Font("Century Gothic", 15f, FontStyle.Bold, GraphicsUnit.Pixel);
            Font fuenteTexto = new Font("Century Gothic", 11.5f, FontStyle.Bold, GraphicsUnit.Pixel);

            int W = 330;
            int anchoTexto = W - 60;
            TextFormatFlags formato = TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak |
                                      TextFormatFlags.NoPrefix;
            int hTexto = TextRenderer.MeasureText(mensaje, fuenteTexto,
                                                  new Size(anchoTexto, int.MaxValue), formato).Height;

            var franja = new Rectangle(22, 18, W - 44, 30);
            var panel = new Rectangle(22, franja.Bottom + 7, W - 44, 43 + hTexto);   // crece con el texto
            int yBotones = panel.Bottom + 8;
            int H = yBotones + 28 + 19;

            Form f = new Form
            {
                Text = titulo,
                AutoScaleMode = AutoScaleMode.None,
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                ShowInTaskbar = false,
                BackColor = FondoVentana,
                ClientSize = new Size(W, H)
            };
            ActivarDobleBuffer(f);

            f.Paint += (s, a) =>
            {
                Graphics g = a.Graphics;
                DibujarTarjeta(f, g);

                // Franja de color redondeada
                using (var path = Ruta(franja, 10))
                using (var br = new SolidBrush(color))
                    g.FillPath(br, path);

                // Panel igual al de las demás pantallas
                using (var path = Ruta(panel, 20))
                using (var br = new SolidBrush(Color.FromArgb(238, 242, 250)))
                using (var pen = new Pen(Color.FromArgb(200, 208, 225), 1.5f))
                {
                    g.FillPath(br, path);
                    g.DrawPath(pen, path);
                }

                // Icono y título centrados juntos
                int anchoTitulo = TextRenderer.MeasureText(g, titulo, fuenteTitulo, Size.Empty,
                                      TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
                int x = (W - (28 + 7 + anchoTitulo)) / 2;
                DibujarIconoMensaje(g, tipo, color, new Rectangle(x, panel.Y + 8, 28, 19));

                TextRenderer.DrawText(g, titulo, fuenteTitulo,
                    new Rectangle(x + 35, panel.Y + 8, anchoTitulo + 4, 19),
                    colorTitulo, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                                 TextFormatFlags.NoPrefix);

                // Mensaje
                TextRenderer.DrawText(g, mensaje, fuenteTexto,
                    new Rectangle((W - anchoTexto) / 2, panel.Y + 34, anchoTexto, hTexto),
                    Texto, formato);
            };

            // Botón X en la franja
            BotonRedondeado btnX = new BotonRedondeado
            {
                Text = "✕",
                Font = new Font("Segoe UI Symbol", 7f, FontStyle.Bold),
                Size = new Size(22, 22),
                Location = new Point(franja.Right - 28, franja.Y + 4),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorTextoHover = Color.White,
                ColorFondoPadre = color,
                DialogResult = pregunta ? DialogResult.No : DialogResult.Cancel
            };
            f.Controls.Add(btnX);

            Button principal;
            if (pregunta)
            {
                Button si = BotonMensaje("SÍ", Verde, VerdeOsc, DialogResult.Yes);
                Button no = BotonMensaje("NO", Azul, AzulOsc, DialogResult.No);
                si.Location = new Point(W / 2 - si.Width - 8, yBotones);
                no.Location = new Point(W / 2 + 8, yBotones);
                f.Controls.Add(si);
                f.Controls.Add(no);
                principal = no;   // por seguridad, Enter responde NO
            }
            else
            {
                Button ok = BotonMensaje("ACEPTAR", Azul, AzulOsc, DialogResult.OK);
                ok.Location = new Point((W - ok.Width) / 2, yBotones);
                f.Controls.Add(ok);
                principal = ok;
            }
            f.AcceptButton = principal;   // Enter
            f.CancelButton = principal;   // Esc
            f.Shown += (s, a) => f.ActiveControl = principal;
            f.MouseDown += (s, a) => Arrastrar(f, a);

            f.Disposed += (s, a) => { fuenteTitulo.Dispose(); fuenteTexto.Dispose(); };
            return f;
        }

        static BotonRedondeado BotonMensaje(string texto, Color normal, Color hover, DialogResult resultado)
        {
            return new BotonRedondeado
            {
                Text = texto,
                Font = new Font("Century Gothic", 9f, FontStyle.Bold),
                Size = new Size(96, 28),
                ColorNormal = normal,
                ColorHover = hover,
                ColorFondoPadre = Tarjeta,
                DialogResult = resultado
            };
        }

        // Óvalo de color con X, palomita, ! o i
        static void DibujarIconoMensaje(Graphics g, TipoMensaje tipo, Color color, Rectangle r)
        {
            using (var br = new SolidBrush(color))
                g.FillEllipse(br, r);

            var estado = g.Save();
            g.TranslateTransform(r.X + r.Width / 2f, r.Y + r.Height / 2f);
            g.ScaleTransform(r.Height / 27f, r.Height / 27f);
            float cx = 0, cy = 0;
            using (var pen = new Pen(Color.White, 3.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                switch (tipo)
                {
                    case TipoMensaje.Error:
                        g.DrawLine(pen, cx - 6, cy - 5, cx + 6, cy + 5);
                        g.DrawLine(pen, cx + 6, cy - 5, cx - 6, cy + 5);
                        break;
                    case TipoMensaje.Exito:
                        g.DrawLines(pen, new[] { new PointF(cx - 7, cy), new PointF(cx - 2, cy + 5), new PointF(cx + 7, cy - 5) });
                        break;
                    case TipoMensaje.Advertencia:
                        g.DrawLine(pen, cx, cy - 7, cx, cy + 1);
                        g.DrawLine(pen, cx, cy + 6.5f, cx, cy + 7);
                        break;
                    default:
                        g.DrawLine(pen, cx, cy - 7, cx, cy - 6.5f);
                        g.DrawLine(pen, cx, cy - 1, cx, cy + 7);
                        break;
                }
            }
            g.Restore(estado);
        }

        // Dibujo del ojito (abierto / cerrado)
        static Bitmap CrearOjo(bool abierto, Color color)
        {
            int s = 64;
            var bmp = new Bitmap(s, s);
            using (var g = Graphics.FromImage(bmp))
            using (var pen = new Pen(color, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            using (var br = new SolidBrush(color))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                PointF izq = new PointF(5, s / 2f);
                PointF der = new PointF(s - 5, s / 2f);

                if (abierto)
                {
                    using (var path = new GraphicsPath())
                    {
                        path.AddBezier(izq, new PointF(20, 10), new PointF(44, 10), der);
                        path.AddBezier(der, new PointF(44, 54), new PointF(20, 54), izq);
                        path.CloseFigure();
                        g.DrawPath(pen, path);
                    }
                    g.FillEllipse(br, s / 2f - 11, s / 2f - 11, 22, 22);
                    using (var blanco = new SolidBrush(Color.White))
                        g.FillEllipse(blanco, s / 2f - 4, s / 2f - 8, 7, 7);
                }
                else
                {
                    g.DrawBezier(pen, izq, new PointF(20, 46), new PointF(44, 46), der);
                    g.DrawLine(pen, 32, 40, 32, 50);
                    g.DrawLine(pen, 18, 36, 13, 45);
                    g.DrawLine(pen, 46, 36, 51, 45);
                }
            }
            return bmp;
        }

        // =====================================================
        //                 BIENVENIDA (FrmBienvenida)
        // =====================================================
        readonly Form form;
        PictureBox pic;
        Timer timer;
        int destinoX, baseY;
        float x;

        public ManejadorDiseno(Form f, EventHandler alIngresar)
        {
            form = f;

            PictureBox viejo = form.Controls.OfType<PictureBox>().FirstOrDefault();
            System.Drawing.Image logo = viejo != null ? viejo.Image : null;
            form.Controls.Clear();

            Size tam = (form.ClientSize.Width < 400 || form.ClientSize.Height < 300)
                       ? new Size(820, 520) : form.ClientSize;
            form.FormBorderStyle = FormBorderStyle.None;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ClientSize = tam;
            form.MinimumSize = form.Size;
            form.MaximumSize = form.Size;
            form.BackColor = FondoVentana;
            ActivarDobleBuffer(form);

            int W = form.ClientSize.Width;
            int H = form.ClientSize.Height;

            pic = new PictureBox
            {
                Image = logo,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Size = new Size(260, 200)
            };
            pic.Location = new Point((W - pic.Width) / 2, 50);

            Label titulo = new Label
            {
                Text = "BIENVENIDO",
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Black", 28f, FontStyle.Italic),
                ForeColor = VerdeOsc
            };
            Label sub = new Label
            {
                Text = "ACCEDE PARA CONSULTAR PARADAS, RUTAS Y HORARIOS",
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Century Gothic", 11f, FontStyle.Bold),
                ForeColor = AzulOsc
            };

            BotonRedondeado btn = new BotonRedondeado
            {
                Text = "INGRESAR",
                Size = new Size(340, 70),
                Font = new Font("Century Gothic", 16f, FontStyle.Bold),
                ColorNormal = Azul,
                ColorHover = AzulOsc,
                ColorFondoPadre = Tarjeta
            };
            btn.Location = new Point((W - btn.Width) / 2, H - 45 - btn.Height);
            btn.Click += alIngresar;

            BotonRedondeado cerrar = new BotonRedondeado
            {
                Text = "✕",
                Size = new Size(38, 38),
                Font = new Font("Segoe UI Symbol", 11f, FontStyle.Bold),
                Location = new Point(W - 64, 26),
                ColorNormal = Color.FromArgb(226, 232, 245),
                ColorHover = Color.FromArgb(214, 64, 64),
                ForeColor = AzulOsc,
                ColorFondoPadre = Tarjeta
            };
            cerrar.Click += (s, a) => System.Windows.Forms.Application.Exit();

            form.Controls.AddRange(new Control[] { pic, titulo, sub, btn, cerrar });
            titulo.Location = new Point((W - titulo.Width) / 2, 265);
            sub.Location = new Point((W - sub.Width) / 2, 330);

            form.Paint += (s, a) => DibujarTarjeta(form, a.Graphics);
            form.MouseDown += (s, a) => Arrastrar(form, a);
            form.Shown += AnimarLogo;
        }

        // El logo entra desde la izquierda como un camión llegando
        void AnimarLogo(object s, EventArgs e)
        {
            destinoX = pic.Left;
            baseY = pic.Top;
            x = -pic.Width;
            pic.Left = (int)x;

            timer = new Timer { Interval = 15 };
            timer.Tick += (t, u) =>
            {
                float falta = destinoX - x;
                x += Math.Max(falta * 0.07f, 0.8f);
                double vaiven = Math.Sin(Environment.TickCount / 60.0) * Math.Min(3f, falta / 60f);
                if (falta < 1f) { x = destinoX; vaiven = 0; timer.Stop(); }
                pic.Left = (int)x;
                pic.Top = baseY + (int)vaiven;
            };
            timer.Start();
        }

    }
}