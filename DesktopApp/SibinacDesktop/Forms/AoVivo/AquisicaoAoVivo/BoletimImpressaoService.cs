using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public static class BoletimImpressaoService
    {
        public static void VisualizarEImprimirFrenteVerso(RegistoAquisicaoAoVivo reg, IWin32Window owner)
        {
            if (reg == null) return;
            AquisicaoStorageService.CarregarImagensRegisto(reg);

            using (var formBoletim = new FormBoletimRegistoPolicial(reg))
            {
                formBoletim.ShowDialog(owner);
            }
        }

        private static void DesenharFrenteModeloBip(Graphics g, Rectangle area, RegistoAquisicaoAoVivo reg)
        {
            using (var penBorda = new Pen(Color.Black, 1.1f))
            using (var fPeq = new Font("Segoe UI", 7.2F))
            using (var fPeqB = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (var fTit = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (var fSub = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                int y = area.Top;
                g.DrawString("MODELO-BIP", fPeqB, Brushes.Black, area.Left, y);

                // Emblema institucional minimalista no topo
                Rectangle logoRect = new Rectangle(area.Left + (area.Width - 48) / 2, y, 48, 48);
                g.DrawEllipse(penBorda, logoRect);
                using (var fLogo = new Font("Segoe UI", 6.5F, FontStyle.Bold))
                    g.DrawString("SERNIC\nDIRP", fLogo, Brushes.Black, logoRect, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });

                y += 50;
                var sfC = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("SERVIÇO NACIONAL DE INVESTIGAÇÃO CRIMINAL", fSub, Brushes.Black, new RectangleF(area.Left, y, area.Width, 16), sfC);
                y += 15;
                g.DrawString("IDENTIFICAÇÃO E REGISTO POLICIAL", fSub, Brushes.Black, new RectangleF(area.Left, y, area.Width, 16), sfC);
                y += 15;
                g.DrawString("BOLETIM DE REGISTO POLICIAL", fTit, Brushes.Black, new RectangleF(area.Left, y, area.Width, 20), sfC);
                y += 24;

                // 3 Fotos Faciais logo abaixo da descrição "BOLETIM DE REGISTO POLICIAL" e antes da tabela das impressões digitais
                int fotoW = 76, fotoH = 88, gap = 14;
                int startFotosX = area.Left + (area.Width - (fotoW * 3 + gap * 2)) / 2;
                EtapaAquisicao[] faces = { EtapaAquisicao.FaceFrontal, EtapaAquisicao.FaceLateralEsquerda, EtapaAquisicao.FaceLateralDireita };
                string[] legFaces = { "Frontal", "Lateral Esq.", "Lateral Dir." };

                for (int i = 0; i < 3; i++)
                {
                    var rf = new Rectangle(startFotosX + i * (fotoW + gap), y, fotoW, fotoH);
                    g.DrawRectangle(penBorda, rf);
                    DesenharImagemNoSlot(g, reg, faces[i], rf);
                    g.DrawString(legFaces[i], fPeq, Brushes.Black, new RectangleF(rf.Left, rf.Bottom + 1, rf.Width, 12), sfC);
                }
                y += fotoH + 18;

                // Nº Cadastro e Nº Registo
                g.DrawString($"Nº DE CADASTRO: {reg.NumeroCadastro}", fPeqB, Brushes.Black, area.Left, y);
                g.DrawString($"Nº DE REGISTO: {reg.NumeroRegisto}", fPeqB, Brushes.Black, area.Left + area.Width / 2, y);
                y += 18;

                // Tabela Mão Direita
                int rowH = 122;
                g.DrawRectangle(penBorda, area.Left, y, area.Width, 18);
                g.DrawString("MÃO DIREITA", fSub, Brushes.Black, new RectangleF(area.Left, y + 1, area.Width, 16), sfC);
                y += 18;
                DesenharLinhaCincoSlots(g, penBorda, fPeq, area.Left, y, area.Width, rowH, reg, EtapaAquisicao.MaoDireitaRoladas,
                    new[] { "1. Polegar", "2. Indicador", "3. Médio", "4. Anelar", "5. Auricular" });
                y += rowH;

                // Tabela Mão Esquerda
                g.DrawRectangle(penBorda, area.Left, y, area.Width, 18);
                g.DrawString("MÃO ESQUERDA", fSub, Brushes.Black, new RectangleF(area.Left, y + 1, area.Width, 16), sfC);
                y += 18;
                DesenharLinhaCincoSlots(g, penBorda, fPeq, area.Left, y, area.Width, rowH, reg, EtapaAquisicao.MaoEsquerdaRoladas,
                    new[] { "6. Polegar", "7. Indicador", "8. Médio", "9. Anelar", "10. Auricular" });
                y += rowH;

                // Tabela Chapa e Simultâneas
                int chapaH = 148;
                int wL = (int)(area.Width * 0.36f);
                int wM = (int)(area.Width * 0.28f);
                int wR = area.Width - wL - wM;

                var rL = new Rectangle(area.Left, y, wL, chapaH);
                var rM = new Rectangle(area.Left + wL, y, wM, chapaH);
                var rR = new Rectangle(area.Left + wL + wM, y, wR, chapaH);
                g.DrawRectangle(penBorda, rL);
                g.DrawRectangle(penBorda, rM);
                g.DrawRectangle(penBorda, rR);

                g.DrawString("4 Dedos — Mão Esquerda (Chapa)", fPeqB, Brushes.Black, new RectangleF(rL.Left, rL.Top + 3, rL.Width, 14), sfC);
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.QuatroDedosEsquerda, new Rectangle(rL.Left + 4, rL.Top + 20, rL.Width - 8, rL.Height - 24));

                g.DrawString("Polegares (de Chapa)", fPeqB, Brushes.Black, new RectangleF(rM.Left, rM.Top + 3, rM.Width, 14), sfC);
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.DoisPolegares, new Rectangle(rM.Left + 4, rM.Top + 20, rM.Width - 8, rM.Height - 24));

                g.DrawString("4 Dedos — Mão Direita (Chapa)", fPeqB, Brushes.Black, new RectangleF(rR.Left, rR.Top + 3, rR.Width, 14), sfC);
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.QuatroDedosDireita, new Rectangle(rR.Left + 4, rR.Top + 20, rR.Width - 8, rR.Height - 24));

                y += chapaH + 14;

                // Dados Demográficos completos
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width, "Nome Completo:", reg.NomeCompleto); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width / 2, "Filho de:", reg.NomePai);
                DesenharCampo(g, fPeqB, fPeq, area.Left + area.Width / 2, y, area.Width / 2, "e de:", reg.NomeMae); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width / 3, "Data de nasc.:", reg.DataNascimento);
                DesenharCampo(g, fPeqB, fPeq, area.Left + area.Width / 3, y, area.Width / 3, "Nacionalidade:", reg.Nacionalidade);
                DesenharCampo(g, fPeqB, fPeq, area.Left + (area.Width * 2) / 3, y, area.Width / 3, "Natural de:", reg.NaturalDe); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width / 3, "Província:", reg.Provincia);
                DesenharCampo(g, fPeqB, fPeq, area.Left + area.Width / 3, y, area.Width / 3, "Distrito:", reg.Distrito);
                DesenharCampo(g, fPeqB, fPeq, area.Left + (area.Width * 2) / 3, y, area.Width / 3, "Posto Admin.:", reg.PostoAdministrativo); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width / 3, "Localidade:", reg.Localidade);
                DesenharCampo(g, fPeqB, fPeq, area.Left + area.Width / 3, y, area.Width / 3, "B.I. Nº:", reg.NumeroBI);
                DesenharCampo(g, fPeqB, fPeq, area.Left + (area.Width * 2) / 3, y, area.Width / 3, "Sexo:", reg.Sexo); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width / 2, "Residência:", reg.Residencia);
                DesenharCampo(g, fPeqB, fPeq, area.Left + area.Width / 2, y, area.Width / 2, "Estado Civil:", reg.EstadoCivil); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width / 2, "Local de Trabalho:", reg.LocalTrabalho);
                DesenharCampo(g, fPeqB, fPeq, area.Left + area.Width / 2, y, area.Width / 2, "Data Identif.:", reg.DataIdentificacao); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width, "Entidade Identificadora:", reg.EntidadeIdentificadora); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width, "Endereço do Local de Trabalho:", reg.EnderecoLocalTrabalho); y += 20;
                DesenharCampo(g, fPeqB, fPeq, area.Left, y, area.Width, "Motivo do Boletim:", reg.MotivoBoletim);
            }
        }

        private static void DesenharVersoFormulaPalmar(Graphics g, Rectangle area, RegistoAquisicaoAoVivo reg)
        {
            using (var penBorda = new Pen(Color.Black, 1.1f))
            using (var fTit = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (var fSub = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var fPeq = new Font("Segoe UI", 7.2F))
            {
                var sfC = new StringFormat { Alignment = StringAlignment.Center };
                int y = area.Top + 6;
                g.DrawString("Fórmula Palmar", fTit, Brushes.Black, new RectangleF(area.Left, y, area.Width, 28), sfC);
                y += 32;

                int meioH = (area.Bottom - y - 42) / 2;
                int wGrande = (int)(area.Width * 0.62f);
                int wLat = area.Width - wGrande;

                // Linha superior: Palma Direita | Lateral da Palma Direita
                var rPD = new Rectangle(area.Left, y, wGrande, meioH);
                var rLPD = new Rectangle(area.Left + wGrande, y, wLat, meioH);
                g.DrawRectangle(penBorda, rPD);
                g.DrawRectangle(penBorda, rLPD);
                g.DrawString("Palma Direita", fSub, Brushes.Black, rPD.Left + 6, rPD.Top + 4);
                g.DrawString("Lateral da Palma Direita", fSub, Brushes.Black, rLPD.Left + 6, rLPD.Top + 4);
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.PalmaDireita, new Rectangle(rPD.Left + 8, rPD.Top + 26, rPD.Width - 16, rPD.Height - 34));
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.LateralPalmaDireita, new Rectangle(rLPD.Left + 8, rLPD.Top + 26, rLPD.Width - 16, rLPD.Height - 34));

                y += meioH;

                // Linha inferior: Lateral da Palma Esquerda | Palma Esquerda
                var rLPE = new Rectangle(area.Left, y, wLat, meioH);
                var rPE = new Rectangle(area.Left + wLat, y, wGrande, meioH);
                g.DrawRectangle(penBorda, rLPE);
                g.DrawRectangle(penBorda, rPE);
                g.DrawString("Lateral da Palma Esquerda", fSub, Brushes.Black, rLPE.Left + 6, rLPE.Top + 4);
                g.DrawString("Palma Esquerda", fSub, Brushes.Black, rPE.Left + 6, rPE.Top + 4);
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.LateralPalmaEsquerda, new Rectangle(rLPE.Left + 8, rLPE.Top + 26, rLPE.Width - 16, rLPE.Height - 34));
                DesenharImagemNoSlot(g, reg, EtapaAquisicao.PalmaEsquerda, new Rectangle(rPE.Left + 8, rPE.Top + 26, rPE.Width - 16, rPE.Height - 34));

                y += meioH + 10;
                g.DrawString($"Registo: {reg.NumeroRegisto}  |  Nome: {reg.NomeCompleto}  |  SHA-256: {(reg.HashIntegridadeGeral ?? "").Substring(0, Math.Min(24, (reg.HashIntegridadeGeral ?? "").Length))}...",
                    fPeq, Brushes.Black, area.Left, y);
            }
        }

        private static void DesenharLinhaCincoSlots(Graphics g, Pen pen, Font f, int x, int y, int width, int height,
            RegistoAquisicaoAoVivo reg, EtapaAquisicao etapa, string[] titulos)
        {
            int slotW = width / 5;
            var sfC = new StringFormat { Alignment = StringAlignment.Center };
            for (int i = 0; i < 5; i++)
            {
                var r = new Rectangle(x + i * slotW, y, i == 4 ? width - slotW * 4 : slotW, height);
                g.DrawRectangle(pen, r);
                g.DrawString(titulos[i], f, Brushes.Black, new RectangleF(r.Left, r.Bottom - 16, r.Width, 14), sfC);
            }
            DesenharImagemNoSlot(g, reg, etapa, new Rectangle(x + 4, y + 4, width - 8, height - 22));
        }

        private static void DesenharImagemNoSlot(Graphics g, RegistoAquisicaoAoVivo reg, EtapaAquisicao etapa, Rectangle dest)
        {
            if (!reg.Capturas.TryGetValue(etapa, out var cap) || cap?.PngBytes == null) return;
            using (var bmp = ImagemProcessamentoService.DeBytes(cap.PngBytes))
            {
                if (bmp == null) return;
                float scale = Math.Min((float)dest.Width / bmp.Width, (float)dest.Height / bmp.Height);
                int w = Math.Max(1, (int)(bmp.Width * scale));
                int h = Math.Max(1, (int)(bmp.Height * scale));
                int x = dest.Left + (dest.Width - w) / 2;
                int y = dest.Top + (dest.Height - h) / 2;
                g.DrawImage(bmp, x, y, w, h);
            }
        }

        private static void DesenharCampo(Graphics g, Font fLbl, Font fVal, int x, int y, int w, string rotulo, string valor)
        {
            SizeF s = g.MeasureString(rotulo, fLbl);
            g.DrawString(rotulo, fLbl, Brushes.Black, x + 2, y);
            g.DrawString(valor ?? "", fVal, Brushes.Black, x + s.Width + 4, y);
            g.DrawLine(Pens.Gray, x + s.Width + 2, y + 14, x + w - 8, y + 14);
        }
    }
}
