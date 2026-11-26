using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IFSP_BET.UserControls.Jogos
{
    internal static class EstiloTigrinho
    {
        public static readonly FontFamily Familia = CriarFamilia();

        private static FontFamily CriarFamilia()
        {
            try
            {
                return new FontFamily("Arial Black");
            }
            catch (ArgumentException)
            {
                return FontFamily.GenericSansSerif;
            }
        }

        public static Color Misturar(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        public static GraphicsPath Arredondado(RectangleF r, float raio)
        {
            float d = raio * 2f;
            var caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 180, 90);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            caminho.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            return caminho;
        }

        public static StringAlignment Horizontal(ContentAlignment a)
        {
            if (a == ContentAlignment.TopLeft || a == ContentAlignment.MiddleLeft || a == ContentAlignment.BottomLeft)
                return StringAlignment.Near;
            if (a == ContentAlignment.TopRight || a == ContentAlignment.MiddleRight || a == ContentAlignment.BottomRight)
                return StringAlignment.Far;
            return StringAlignment.Center;
        }

        public static StringAlignment Vertical(ContentAlignment a)
        {
            if (a == ContentAlignment.TopLeft || a == ContentAlignment.TopCenter || a == ContentAlignment.TopRight)
                return StringAlignment.Near;
            if (a == ContentAlignment.BottomLeft || a == ContentAlignment.BottomCenter || a == ContentAlignment.BottomRight)
                return StringAlignment.Far;
            return StringAlignment.Center;
        }

        public static void Estrela(Graphics g, float x, float y, float s, Color cor)
        {
            var pontos = new[]
            {
                new PointF(x, y - s),            new PointF(x + s * 0.25f, y - s * 0.25f),
                new PointF(x + s, y),            new PointF(x + s * 0.25f, y + s * 0.25f),
                new PointF(x, y + s),            new PointF(x - s * 0.25f, y + s * 0.25f),
                new PointF(x - s, y),            new PointF(x - s * 0.25f, y - s * 0.25f)
            };

            using (var pincel = new SolidBrush(cor))
                g.FillPolygon(pincel, pontos);
        }

        public static RectangleF TextoDourado(Graphics g, string texto, float tamanhoPx, RectangleF area,
                                              StringAlignment horizontal, StringAlignment vertical,
                                              Color claro, Color escuro, Color contorno, bool halo)
        {
            if (string.IsNullOrEmpty(texto) || tamanhoPx < 4f || area.Width < 8f)
                return RectangleF.Empty;

            using (var formato = new StringFormat(StringFormat.GenericTypographic))
            {
                formato.Alignment = horizontal;
                formato.LineAlignment = vertical;
                formato.FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
                formato.Trimming = StringTrimming.None;

                float ajustado = tamanhoPx;
                using (var medida = new GraphicsPath())
                {
                    medida.AddString(texto, Familia, (int)FontStyle.Regular, tamanhoPx, area, formato);
                    RectangleF limites = medida.GetBounds();
                    float disponivel = area.Width * 0.97f;

                    if (limites.Width > disponivel && limites.Width > 0f)
                        ajustado = tamanhoPx * disponivel / limites.Width;
                }

                using (var caminho = new GraphicsPath())
                {
                    caminho.AddString(texto, Familia, (int)FontStyle.Regular, ajustado, area, formato);
                    RectangleF limites = caminho.GetBounds();

                    using (var deslocamento = new Matrix())
                    using (var sombra = (GraphicsPath)caminho.Clone())
                    using (var pincelSombra = new SolidBrush(Color.FromArgb(140, 0, 0, 0)))
                    {
                        deslocamento.Translate(ajustado * 0.04f, ajustado * 0.05f);
                        sombra.Transform(deslocamento);
                        g.FillPath(pincelSombra, sombra);
                    }

                    if (halo)
                    {
                        using (var halo1 = new Pen(Color.FromArgb(32, 255, 190, 40), ajustado * 0.34f))
                        using (var halo2 = new Pen(Color.FromArgb(48, 255, 210, 80), ajustado * 0.20f))
                        {
                            halo1.LineJoin = LineJoin.Round;
                            halo2.LineJoin = LineJoin.Round;
                            g.DrawPath(halo1, caminho);
                            g.DrawPath(halo2, caminho);
                        }
                    }

                    using (var caneta = new Pen(contorno, Math.Max(2f, ajustado * 0.10f)))
                    {
                        caneta.LineJoin = LineJoin.Round;
                        g.DrawPath(caneta, caminho);
                    }

                    RectangleF faixa = limites;
                    if (faixa.Height < 1f) faixa.Height = 1f;
                    if (faixa.Width < 1f) faixa.Width = 1f;

                    using (var pincel = new LinearGradientBrush(faixa, claro, escuro, LinearGradientMode.Vertical))
                        g.FillPath(pincel, caminho);

                    return limites;
                }
            }
        }
    }

    public class BotaoGirar : Button
    {
        private bool _hover;
        private bool _pressionado;
        private bool _mostrarTexto;

        [Category("Aparência"), DefaultValue(false)]
        public bool MostrarTexto
        {
            get { return _mostrarTexto; }
            set
            {
                _mostrarTexto = value;
                Invalidate();
            }
        }

        public BotaoGirar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        private void AtualizarRegiao()
        {
            int d = Math.Min(Width, Height);
            if (d < 4) return;

            using (var caminho = new GraphicsPath())
            {
                caminho.AddEllipse((Width - d) / 2, (Height - d) / 2, d, d);
                Region = new Region(caminho);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AtualizarRegiao();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressionado = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressionado = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressionado = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float d = Math.Min(Width, Height);
            if (d < 20f) return;

            float cx = Width / 2f;
            float cy = Height / 2f;
            float raio = d / 2f * 0.88f;
            if (_pressionado && Enabled) raio *= 0.96f;

            Color verdeClaro = Color.FromArgb(150, 245, 90);
            Color verdeEscuro = Color.FromArgb(18, 120, 38);
            Color douradoClaro = Color.FromArgb(255, 240, 150);
            Color douradoEscuro = Color.FromArgb(190, 120, 10);
            Color anel = Color.FromArgb(10, 70, 20);
            Color seta = Color.White;
            int brilhoFora = 110;

            if (!Enabled)
            {
                verdeClaro = Color.FromArgb(150, 165, 150);
                verdeEscuro = Color.FromArgb(70, 85, 70);
                douradoClaro = Color.FromArgb(185, 185, 170);
                douradoEscuro = Color.FromArgb(95, 95, 85);
                anel = Color.FromArgb(50, 60, 50);
                seta = Color.FromArgb(200, 215, 200);
                brilhoFora = 0;
            }
            else if (_pressionado)
            {
                verdeClaro = EstiloTigrinho.Misturar(verdeClaro, Color.Black, 0.18f);
                verdeEscuro = EstiloTigrinho.Misturar(verdeEscuro, Color.Black, 0.25f);
            }
            else if (_hover)
            {
                verdeClaro = EstiloTigrinho.Misturar(verdeClaro, Color.White, 0.30f);
                verdeEscuro = EstiloTigrinho.Misturar(verdeEscuro, Color.White, 0.15f);
                brilhoFora = 170;
            }

            if (brilhoFora > 0)
            {
                using (var caminho = new GraphicsPath())
                {
                    caminho.AddEllipse(cx - d / 2f, cy - d / 2f, d, d);
                    using (var pincel = new PathGradientBrush(caminho))
                    {
                        pincel.CenterColor = Color.FromArgb(brilhoFora, 120, 255, 60);
                        pincel.SurroundColors = new[] { Color.FromArgb(0, 120, 255, 60) };
                        pincel.FocusScales = new PointF(0.84f, 0.84f);
                        g.FillPath(pincel, caminho);
                    }
                }
            }

            var caixaOuro = new RectangleF(cx - raio, cy - raio, raio * 2f, raio * 2f);
            using (var pincel = new LinearGradientBrush(caixaOuro, douradoClaro, douradoEscuro, LinearGradientMode.Vertical))
                g.FillEllipse(pincel, caixaOuro);

            float raioAnel = raio * 0.93f;
            using (var pincel = new SolidBrush(anel))
                g.FillEllipse(pincel, cx - raioAnel, cy - raioAnel, raioAnel * 2f, raioAnel * 2f);

            float rc = raio * 0.88f;
            using (var corpo = new GraphicsPath())
            {
                corpo.AddEllipse(cx - rc, cy - rc, rc * 2f, rc * 2f);

                using (var pincel = new PathGradientBrush(corpo))
                {
                    pincel.CenterPoint = new PointF(cx - rc * 0.15f, cy - rc * 0.25f);
                    pincel.CenterColor = verdeClaro;
                    pincel.SurroundColors = new[] { verdeEscuro };
                    g.FillPath(pincel, corpo);
                }

                g.SetClip(corpo);
                var caixaBrilho = new RectangleF(cx - rc * 0.75f, cy - rc * 0.95f, rc * 1.5f, rc * 0.95f);
                using (var pincel = new LinearGradientBrush(caixaBrilho,
                                                            Color.FromArgb(Enabled ? 150 : 70, 255, 255, 255),
                                                            Color.FromArgb(0, 255, 255, 255),
                                                            LinearGradientMode.Vertical))
                    g.FillEllipse(pincel, caixaBrilho);
                g.ResetClip();
            }

            if (_mostrarTexto)
            {
                var areaTexto = new RectangleF(cx - rc * 0.85f, cy - rc * 0.5f, rc * 1.7f, rc);
                EstiloTigrinho.TextoDourado(g, Text, rc * 0.52f, areaTexto,
                                            StringAlignment.Center, StringAlignment.Center,
                                            Color.White, Color.FromArgb(225, 255, 225),
                                            Color.FromArgb(10, 70, 20), false);
            }
            else
            {
                float ar = rc * 0.48f;
                float espessura = rc * 0.15f;
                DesenharSetas(g, cx, cy + rc * 0.035f, ar, espessura, Color.FromArgb(110, 0, 40, 0));
                DesenharSetas(g, cx, cy, ar, espessura, seta);
            }
        }

        private static void DesenharSetas(Graphics g, float cx, float cy, float ar, float espessura, Color cor)
        {
            var caixa = new RectangleF(cx - ar, cy - ar, ar * 2f, ar * 2f);
            float[] inicios = { 215f, 35f };
            const float varredura = 120f;

            using (var caneta = new Pen(cor, espessura))
            using (var pincel = new SolidBrush(cor))
            {
                caneta.StartCap = LineCap.Round;
                caneta.EndCap = LineCap.Round;

                foreach (float inicio in inicios)
                {
                    g.DrawArc(caneta, caixa, inicio, varredura);

                    double fim = (inicio + varredura) * Math.PI / 180.0;
                    float px = cx + ar * (float)Math.Cos(fim);
                    float py = cy + ar * (float)Math.Sin(fim);
                    float tx = -(float)Math.Sin(fim);
                    float ty = (float)Math.Cos(fim);
                    float nx = (float)Math.Cos(fim);
                    float ny = (float)Math.Sin(fim);
                    float s = espessura * 1.35f;

                    var cabeca = new[]
                    {
                        new PointF(px + tx * s * 1.1f, py + ty * s * 1.1f),
                        new PointF(px + nx * s * 0.85f - tx * s * 0.2f, py + ny * s * 0.85f - ty * s * 0.2f),
                        new PointF(px - nx * s * 0.85f - tx * s * 0.2f, py - ny * s * 0.85f - ty * s * 0.2f)
                    };
                    g.FillPolygon(pincel, cabeca);
                }
            }
        }
    }

    public class BotaoDourado : Button
    {
        private bool _hover;
        private bool _pressionado;
        private bool _seta;

        [Category("Aparência"), DefaultValue(false)]
        public bool Seta
        {
            get { return _seta; }
            set
            {
                _seta = value;
                Invalidate();
            }
        }

        public BotaoDourado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressionado = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressionado = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressionado = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var area = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
            if (area.Width < 24f || area.Height < 16f) return;

            float raio = area.Height * 0.36f;

            Color fundoTopo = Color.FromArgb(110, 28, 80);
            Color fundoBaixo = Color.FromArgb(48, 8, 42);
            Color bordaClara = Color.FromArgb(255, 232, 130);
            Color bordaEscura = Color.FromArgb(190, 125, 15);
            Color textoClaro = Color.FromArgb(255, 245, 170);
            Color textoEscuro = Color.FromArgb(235, 170, 20);

            if (!Enabled)
            {
                fundoTopo = Color.FromArgb(85, 85, 85);
                fundoBaixo = Color.FromArgb(45, 45, 45);
                bordaClara = Color.FromArgb(150, 150, 140);
                bordaEscura = Color.FromArgb(90, 90, 85);
                textoClaro = Color.FromArgb(170, 170, 165);
                textoEscuro = Color.FromArgb(120, 120, 115);
            }
            else if (_pressionado)
            {
                fundoTopo = Color.FromArgb(60, 14, 50);
                fundoBaixo = Color.FromArgb(95, 24, 70);
            }
            else if (_hover)
            {
                fundoTopo = Color.FromArgb(150, 45, 110);
                fundoBaixo = Color.FromArgb(75, 16, 62);
                bordaClara = Color.FromArgb(255, 245, 170);
                bordaEscura = Color.FromArgb(225, 160, 25);
            }

            if (_pressionado && Enabled)
                g.TranslateTransform(0f, 1.5f);

            using (var caminho = EstiloTigrinho.Arredondado(area, raio))
            {
                using (var pincel = new LinearGradientBrush(area, fundoTopo, fundoBaixo, LinearGradientMode.Vertical))
                    g.FillPath(pincel, caminho);

                g.SetClip(caminho);
                var brilho = new RectangleF(area.X, area.Y, area.Width, area.Height * 0.5f);
                using (var pincel = new LinearGradientBrush(brilho,
                                                            Color.FromArgb(Enabled ? 70 : 30, 255, 255, 255),
                                                            Color.FromArgb(0, 255, 255, 255),
                                                            LinearGradientMode.Vertical))
                    g.FillRectangle(pincel, brilho);
                g.ResetClip();

                using (var borda = new LinearGradientBrush(area, bordaClara, bordaEscura, LinearGradientMode.Vertical))
                using (var caneta = new Pen(borda, 2.5f))
                    g.DrawPath(caneta, caminho);
            }

            var interno = new RectangleF(area.X + 4f, area.Y + 4f, area.Width - 8f, area.Height - 8f);
            if (interno.Width > 10f && interno.Height > 10f)
            {
                using (var caminho = EstiloTigrinho.Arredondado(interno, Math.Max(2f, raio - 4f)))
                using (var caneta = new Pen(Color.FromArgb(Enabled ? 45 : 20, 255, 255, 255), 1f))
                    g.DrawPath(caneta, caminho);
            }

            var areaTexto = new RectangleF(area.X + 6f, area.Y, area.Width - 12f, area.Height);

            if (_seta)
            {
                float s = area.Height * 0.17f;
                float ax = area.X + area.Height * 0.55f;
                float ay = area.Y + area.Height / 2f;

                var triangulo = new[]
                {
                    new PointF(ax - s, ay),
                    new PointF(ax + s * 0.8f, ay - s),
                    new PointF(ax + s * 0.8f, ay + s)
                };
                var caixaSeta = new RectangleF(ax - s, ay - s, s * 2f, s * 2f);

                using (var pincel = new LinearGradientBrush(caixaSeta, textoClaro, textoEscuro, LinearGradientMode.Vertical))
                    g.FillPolygon(pincel, triangulo);

                float inicioTexto = ax + s * 1.6f;
                areaTexto = new RectangleF(inicioTexto, area.Y, area.Right - inicioTexto - 8f, area.Height);
            }

            EstiloTigrinho.TextoDourado(g, Text, area.Height * 0.40f, areaTexto,
                                        StringAlignment.Center, StringAlignment.Center,
                                        textoClaro, textoEscuro, Color.FromArgb(70, 20, 0), true);
        }
    }

    public class RotuloDourado : Label
    {
        private bool _ornamentos;

        [Category("Aparência"), DefaultValue(false)]
        public bool Ornamentos
        {
            get { return _ornamentos; }
            set
            {
                _ornamentos = value;
                Invalidate();
            }
        }

        public RotuloDourado()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);

            BackColor = Color.Transparent;
            AutoSize = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float margem = _ornamentos ? Height * 0.6f : 4f;
            var area = new RectangleF(margem, 0f, Width - margem * 2f, Height);
            if (area.Width < 10f) return;

            float tamanho = Font.SizeInPoints * g.DpiY / 72f;

            RectangleF limites = EstiloTigrinho.TextoDourado(
                g, Text, tamanho, area,
                EstiloTigrinho.Horizontal(TextAlign), EstiloTigrinho.Vertical(TextAlign),
                Color.FromArgb(255, 245, 170), Color.FromArgb(240, 175, 25),
                Color.FromArgb(110, 40, 0), true);

            if (_ornamentos && limites.Width > 1f)
            {
                float s = Height * 0.22f;
                float cy = limites.Top + limites.Height / 2f;
                Color ouro = Color.FromArgb(255, 255, 215, 70);
                Color branco = Color.FromArgb(235, 255, 255, 255);

                EstiloTigrinho.Estrela(g, limites.Left - s * 1.6f, cy, s, ouro);
                EstiloTigrinho.Estrela(g, limites.Right + s * 1.6f, cy, s, ouro);
                EstiloTigrinho.Estrela(g, limites.Left - s * 0.6f, cy - s * 1.1f, s * 0.5f, branco);
                EstiloTigrinho.Estrela(g, limites.Right + s * 0.6f, cy + s * 1.1f, s * 0.5f, branco);
            }
        }
    }
}