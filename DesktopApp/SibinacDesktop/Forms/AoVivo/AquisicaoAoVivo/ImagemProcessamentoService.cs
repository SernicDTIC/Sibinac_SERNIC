using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public static class ImagemProcessamentoService
    {
        public static byte[] ParaPngBytes(Image img)
        {
            if (img == null) return null;
            using (var ms = new MemoryStream())
            {
                img.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public static Bitmap DeBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var ms = new MemoryStream(bytes))
            using (var temp = new Bitmap(ms))
            {
                return new Bitmap(temp);
            }
        }

        public static Bitmap AjustarBrilhoContrasteSaturacao(Bitmap origem, int brilho, int contraste, int saturacao)
        {
            var destino = new Bitmap(origem.Width, origem.Height, PixelFormat.Format32bppArgb);
            float b = brilho / 100f;
            float c = (100f + contraste) / 100f;
            float s = (100f + saturacao) / 100f;
            float t = (1f - c) / 2f + b;

            float lumR = 0.3086f, lumG = 0.6094f, lumB = 0.0820f;
            float sr = (1f - s) * lumR;
            float sg = (1f - s) * lumG;
            float sb = (1f - s) * lumB;

            var matrix = new ColorMatrix(new[]
            {
                new[] { (sr + s) * c, sr * c, sr * c, 0f, 0f },
                new[] { sg * c, (sg + s) * c, sg * c, 0f, 0f },
                new[] { sb * c, sb * c, (sb + s) * c, 0f, 0f },
                new[] { 0f, 0f, 0f, 1f, 0f },
                new[] { t, t, t, 0f, 1f }
            });

            using (var g = Graphics.FromImage(destino))
            using (var ia = new ImageAttributes())
            {
                ia.SetColorMatrix(matrix);
                g.DrawImage(origem, new Rectangle(0, 0, destino.Width, destino.Height),
                    0, 0, origem.Width, origem.Height, GraphicsUnit.Pixel, ia);
            }
            return destino;
        }

        public static Bitmap AplicarNitidez(Bitmap origem, float intensidade = 1.0f)
        {
            var clone = Clonar32bpp(origem);
            var rect = new Rectangle(0, 0, clone.Width, clone.Height);
            var data = clone.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var saida = new Bitmap(clone.Width, clone.Height, PixelFormat.Format32bppArgb);
            var outData = saida.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int bytes = Math.Abs(data.Stride) * clone.Height;
            byte[] src = new byte[bytes];
            byte[] dst = new byte[bytes];
            Marshal.Copy(data.Scan0, src, 0, bytes);
            Array.Copy(src, dst, bytes);

            int w = clone.Width;
            int h = clone.Height;
            int stride = data.Stride;
            float center = 1f + 4f * intensidade;

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int idx = y * stride + x * 4;
                    for (int ch = 0; ch < 3; ch++)
                    {
                        float val = src[idx + ch] * center
                            - src[idx - 4 + ch] * intensidade
                            - src[idx + 4 + ch] * intensidade
                            - src[idx - stride + ch] * intensidade
                            - src[idx + stride + ch] * intensidade;
                        dst[idx + ch] = ClampByte(val);
                    }
                    dst[idx + 3] = 255;
                }
            }

            Marshal.Copy(dst, 0, outData.Scan0, bytes);
            clone.UnlockBits(data);
            saida.UnlockBits(outData);
            clone.Dispose();
            return saida;
        }

        public static Bitmap MelhorarImpressaoDigital(Bitmap origem)
        {
            var cinza = AjustarBrilhoContrasteSaturacao(origem, 6, 48, -100);
            var nitida = AplicarNitidez(cinza, 0.85f);
            cinza.Dispose();
            return RemoverFundoClaro(nitida, 212);
        }

        public static Bitmap RemoverFundoClaro(Bitmap origem, int limiar = 220)
        {
            var bmp = Clonar32bpp(origem);
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var data = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            int bytes = Math.Abs(data.Stride) * bmp.Height;
            byte[] buf = new byte[bytes];
            Marshal.Copy(data.Scan0, buf, 0, bytes);

            for (int i = 0; i < bytes; i += 4)
            {
                int b = buf[i];
                int g = buf[i + 1];
                int r = buf[i + 2];
                int lum = (r * 30 + g * 59 + b * 11) / 100;
                if (lum >= limiar)
                {
                    buf[i] = 255;
                    buf[i + 1] = 255;
                    buf[i + 2] = 255;
                }
            }

            Marshal.Copy(buf, 0, data.Scan0, bytes);
            bmp.UnlockBits(data);
            return bmp;
        }

        public static Bitmap Recortar(Bitmap origem, Rectangle area)
        {
            var seguro = Rectangle.Intersect(area, new Rectangle(0, 0, origem.Width, origem.Height));
            if (seguro.Width < 16 || seguro.Height < 16)
                return Clonar32bpp(origem);

            var saida = new Bitmap(seguro.Width, seguro.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(saida))
            {
                g.DrawImage(origem, new Rectangle(0, 0, seguro.Width, seguro.Height), seguro, GraphicsUnit.Pixel);
            }
            return saida;
        }

        /// <summary>
        /// Calcula uma pontuação real de qualidade (0–100) combinando contraste, nitidez e cobertura útil.
        /// </summary>
        public static int AvaliarQualidade(Bitmap img, bool ehFacial)
        {
            if (img == null || img.Width < 20 || img.Height < 20) return 0;

            int passoX = Math.Max(1, img.Width / 80);
            int passoY = Math.Max(1, img.Height / 80);
            double soma = 0, somaSq = 0, gradiente = 0;
            int n = 0, pixelsEscuros = 0;

            for (int y = passoY; y < img.Height - passoY; y += passoY)
            {
                for (int x = passoX; x < img.Width - passoX; x += passoX)
                {
                    Color c = img.GetPixel(x, y);
                    double l = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                    soma += l;
                    somaSq += l * l;
                    if (l < 210) pixelsEscuros++;

                    Color cr = img.GetPixel(x + passoX, y);
                    Color cd = img.GetPixel(x, y + passoY);
                    double lr = 0.299 * cr.R + 0.587 * cr.G + 0.114 * cr.B;
                    double ld = 0.299 * cd.R + 0.587 * cd.G + 0.114 * cd.B;
                    gradiente += Math.Abs(l - lr) + Math.Abs(l - ld);
                    n++;
                }
            }

            if (n == 0) return 0;
            double media = soma / n;
            double variancia = Math.Max(0, (somaSq / n) - (media * media));
            double desvio = Math.Sqrt(variancia);
            double nitidez = gradiente / n;
            double cobertura = (double)pixelsEscuros / n;

            double scoreContraste = Math.Min(1.0, desvio / (ehFacial ? 52.0 : 48.0));
            double scoreNitidez = Math.Min(1.0, nitidez / (ehFacial ? 26.0 : 32.0));
            double scoreCobertura = ehFacial
                ? (cobertura > 0.15 && cobertura < 0.96 ? 1.0 : 0.45)
                : (cobertura > 0.08 && cobertura < 0.92 ? 1.0 : 0.40);

            int resultado = (int)Math.Round((scoreContraste * 38 + scoreNitidez * 42 + scoreCobertura * 20));
            return Math.Max(15, Math.Min(99, resultado));
        }

        private static Bitmap Clonar32bpp(Bitmap origem)
        {
            var bmp = new Bitmap(origem.Width, origem.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
                g.DrawImage(origem, 0, 0, origem.Width, origem.Height);
            return bmp;
        }

        private static byte ClampByte(float v)
        {
            if (v < 0) return 0;
            if (v > 255) return 255;
            return (byte)v;
        }
    }
}
