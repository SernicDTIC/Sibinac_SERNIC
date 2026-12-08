using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SibinacDesktop.Controls
{
    /// <summary>
    /// Fábrica de ícones vetoriais 16x16 gerados em runtime (nítidos em
    /// qualquer DPI) + heurística que escolhe o ícone pelo nome do controlo.
    /// </summary>
    public static class Icones
    {
        private static readonly System.Collections.Generic.Dictionary<string, Bitmap> _cache =
            new System.Collections.Generic.Dictionary<string, Bitmap>();

        /// <summary>Ícone pelo tipo ("parametros", "imagens", "navegador", ...).</summary>
        public static Bitmap Obter(string tipo)
        {
            string chave = string.IsNullOrEmpty(tipo) ? "padrao" : tipo.ToLowerInvariant();
            lock (_cache)
            {
                Bitmap bmp;
                if (_cache.TryGetValue(chave, out bmp))
                    return bmp;
                bmp = Gerar(chave);
                _cache[chave] = bmp;
                return bmp;
            }
        }

        /// <summary>Escolhe o ícone mais adequado a partir do nome do controlo.</summary>
        public static Bitmap PorNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return Obter("padrao");

            string n = nome.ToLowerInvariant();

            if (Contem(n, "isenc")) return Obter("isencoes");
            if (Contem(n, "zona") || Contem(n, "segment") || Contem(n, "dedo") || Contem(n, "roi")) return Obter("zonas");
            if (Contem(n, "navegador") || Contem(n, "mini") || Contem(n, "mapa")) return Obter("navegador");
            if (Contem(n, "zoom") || Contem(n, "lupa")) return Obter("zoom");
            if (Contem(n, "imagem") || Contem(n, "foto") || Contem(n, "picture") || Contem(n, "slot") || Contem(n, "cartao")) return Obter("imagens");
            if (Contem(n, "pesquisa") || Contem(n, "busca") || Contem(n, "procur")) return Obter("pesquisa");
            if (Contem(n, "parametro") || Contem(n, "config") || Contem(n, "defini") || Contem(n, "opcao")) return Obter("parametros");
            if (Contem(n, "scanner") || Contem(n, "scan") || Contem(n, "aquisic") || Contem(n, "captura")) return Obter("scanner");
            if (Contem(n, "impress") || Contem(n, "print")) return Obter("impressao");
            if (Contem(n, "demograf") || Contem(n, "pessoa") || Contem(n, "nome") || Contem(n, "civil") || Contem(n, "nacional")) return Obter("pessoa");
            if (Contem(n, "utilizador") || Contem(n, "usuario") || Contem(n, "user") || Contem(n, "operador") || Contem(n, "login")) return Obter("utilizador");
            if (Contem(n, "boletim") || Contem(n, "documento") || Contem(n, "ficha") || Contem(n, "registo")) return Obter("documento");
            if (Contem(n, "relatorio") || Contem(n, "estatistica") || Contem(n, "resumo") || Contem(n, "lista") || Contem(n, "total")) return Obter("lista");
            if (Contem(n, "base") || Contem(n, "bd") || Contem(n, "sql") || Contem(n, "dados")) return Obter("base");
            if (Contem(n, "controlo") || Contem(n, "monitor") || Contem(n, "status")) return Obter("controlo");
            return Obter("padrao");
        }

        private static bool Contem(string texto, string termo)
        {
            return texto.IndexOf(termo, StringComparison.Ordinal) >= 0;
        }

        private static Bitmap Gerar(string tipo)
        {
            var bmp = new Bitmap(16, 16, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var pen = new Pen(Color.FromArgb(70, 90, 110), 1.4f))
                {
                    switch (tipo)
                    {
                        case "parametros": DesenharEngrenagem(g, pen); break;
                        case "controlo": DesenharMonitor(g, pen); break;
                        case "imagens": DesenharImagem(g, pen); break;
                        case "navegador": DesenharMapa(g, pen); break;
                        case "zoom": DesenharLupa(g, pen); break;
                        case "pessoa": DesenharPessoa(g, pen); break;
                        case "zonas": DesenharZonas(g, pen); break;
                        case "isencoes": DesenharEscudo(g, pen); break;
                        case "pesquisa": DesenharPesquisa(g, pen); break;
                        case "scanner": DesenharScanner(g, pen); break;
                        case "impressao": DesenharImpressora(g, pen); break;
                        case "utilizador": DesenharUtilizador(g, pen); break;
                        case "documento": DesenharDocumento(g, pen); break;
                        case "lista": DesenharLista(g, pen); break;
                        case "base": DesenharBase(g, pen); break;
                        default: DesenharQuadrado(g, pen); break;
                    }
                }
            }
            return bmp;
        }

        private static void DesenharEngrenagem(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 5, 5, 6, 6);
            g.DrawLine(pen, 8, 1, 8, 3); g.DrawLine(pen, 8, 13, 8, 15);
            g.DrawLine(pen, 1, 8, 3, 8); g.DrawLine(pen, 13, 8, 15, 8);
            g.DrawLine(pen, 3.5f, 3.5f, 4.8f, 4.8f); g.DrawLine(pen, 11.2f, 11.2f, 12.5f, 12.5f);
            g.DrawLine(pen, 12.5f, 3.5f, 11.2f, 4.8f); g.DrawLine(pen, 4.8f, 11.2f, 3.5f, 12.5f);
        }

        private static void DesenharMonitor(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 2, 2, 12, 9);
            g.DrawLine(pen, 6, 13, 10, 13); g.DrawLine(pen, 8, 11, 8, 13);
        }

        private static void DesenharImagem(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 2, 3, 12, 10);
            g.DrawEllipse(pen, 5, 6, 3, 3);
            g.DrawLine(pen, 3, 12, 7, 8); g.DrawLine(pen, 7, 8, 10, 11); g.DrawLine(pen, 10, 11, 13, 9);
        }

        private static void DesenharMapa(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 1, 3, 14, 10);
            g.DrawLine(pen, 1, 7, 15, 7); g.DrawLine(pen, 6, 3, 6, 13); g.DrawLine(pen, 11, 3, 11, 13);
        }

        private static void DesenharLupa(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 2, 2, 8, 8);
            g.DrawLine(pen, 8.5f, 8.5f, 13.5f, 13.5f);
        }

        private static void DesenharPessoa(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 5, 2, 6, 6);
            g.DrawArc(pen, 2, 9, 12, 8, 200, 140);
        }

        private static void DesenharUtilizador(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 5, 1, 6, 6);
            g.DrawArc(pen, 3, 8, 10, 7, 200, 140);
            g.DrawLine(pen, 12, 3, 14, 1); g.DrawLine(pen, 14, 1, 15, 4);
        }

        private static void DesenharZonas(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 2, 2, 12, 12);
            g.DrawLine(pen, 2, 8, 14, 8); g.DrawLine(pen, 8, 2, 8, 14);
        }

        private static void DesenharEscudo(Graphics g, Pen pen)
        {
            g.DrawLine(pen, 8, 2, 13, 4); g.DrawLine(pen, 13, 4, 13, 9);
            g.DrawLine(pen, 13, 9, 8, 14); g.DrawLine(pen, 8, 14, 3, 9);
            g.DrawLine(pen, 3, 9, 3, 4); g.DrawLine(pen, 3, 4, 8, 2);
        }

        private static void DesenharPesquisa(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 6, 2, 8, 8);
            g.DrawLine(pen, 12, 8, 15, 11);
        }

        private static void DesenharScanner(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 1, 5, 14, 8);
            g.DrawRectangle(pen, 4, 2, 8, 3);
            g.DrawLine(pen, 3, 8, 13, 8);
            g.DrawLine(pen, 3, 11, 13, 11);
        }

        private static void DesenharImpressora(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 4, 6, 8, 5);
            g.DrawRectangle(pen, 2, 11, 12, 4);
            g.DrawLine(pen, 6, 2, 10, 2); g.DrawLine(pen, 6, 2, 6, 5); g.DrawLine(pen, 10, 2, 10, 5);
            g.DrawLine(pen, 5, 13, 11, 13);
        }

        private static void DesenharDocumento(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 4, 1, 8, 14);
            g.DrawLine(pen, 6, 5, 10, 5); g.DrawLine(pen, 6, 8, 10, 8); g.DrawLine(pen, 6, 11, 9, 11);
        }

        private static void DesenharLista(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 2, 2, 12, 12);
            g.DrawLine(pen, 5, 6, 11, 6); g.DrawLine(pen, 5, 9, 11, 9); g.DrawLine(pen, 5, 12, 9, 12);
        }

        private static void DesenharBase(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 3, 2, 10, 4);
            g.DrawLine(pen, 3, 4, 13, 4); g.DrawLine(pen, 3, 7, 13, 7); g.DrawLine(pen, 3, 10, 13, 10); g.DrawLine(pen, 3, 13, 13, 13);
            g.DrawLine(pen, 3, 6, 13, 6); g.DrawLine(pen, 3, 9, 13, 9); g.DrawLine(pen, 3, 12, 13, 12);
        }

        private static void DesenharQuadrado(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, 3, 3, 10, 10);
        }
    }
}
