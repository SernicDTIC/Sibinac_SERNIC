using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Npgsql;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Utilitários partilhados para os ecrãs dos módulos do SIBINAC (SERNIC):
    /// consultas seguras ao PostgreSQL com fallback offline, exportação CSV,
    /// ícones e formatação consistente de grelhas.
    /// </summary>
    public static class SernicUiHelper
    {
        public static DataTable ConsultarTabelaSegura(string sql, out string erro, int timeoutSegundos = 4)
        {
            erro = null;
            var dt = new DataTable();
            try
            {
                var builder = new NpgsqlConnectionStringBuilder(DatabaseService.ConnectionString)
                {
                    Timeout = Math.Max(1, timeoutSegundos),
                    CommandTimeout = Math.Max(1, timeoutSegundos)
                };
                using (var conn = new NpgsqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SET search_path TO sibinac, pg_catalog;";
                        cmd.ExecuteNonQuery();
                    }
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                erro = ex.Message;
            }
            return dt;
        }

        public static long ContarSeguro(string sql, out bool sucesso, int timeoutSegundos = 3)
        {
            sucesso = false;
            try
            {
                var builder = new NpgsqlConnectionStringBuilder(DatabaseService.ConnectionString)
                {
                    Timeout = Math.Max(1, timeoutSegundos),
                    CommandTimeout = Math.Max(1, timeoutSegundos)
                };
                using (var conn = new NpgsqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SET search_path TO sibinac, pg_catalog;";
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        var val = cmd.ExecuteScalar();
                        sucesso = true;
                        if (val == null || val == DBNull.Value) return 0;
                        return Convert.ToInt64(val);
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        public static long MedirLatenciaPostgresMs(out bool online)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var builder = new NpgsqlConnectionStringBuilder(DatabaseService.ConnectionString)
                {
                    Timeout = 3,
                    CommandTimeout = 3
                };
                using (var conn = new NpgsqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT 1;";
                        cmd.ExecuteScalar();
                    }
                }
                sw.Stop();
                online = true;
                return sw.ElapsedMilliseconds;
            }
            catch
            {
                sw.Stop();
                online = false;
                return -1;
            }
        }

        public static void EstilizarGrid(DataGridView dgv)
        {
            if (dgv == null) return;
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Paleta.Cartao;
            dgv.GridColor = Paleta.Borda;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 28;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.ForeColor = Paleta.Texto;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 175);
            dgv.DefaultCellStyle.SelectionForeColor = Paleta.CastanhoPetroleo;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 246, 233);
        }

        public static void ExportarGridParaCsv(IWin32Window owner, DataGridView dgv, string nomeSugerido)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show(owner, "Não há dados para exportar.", "SIBINAC — Exportação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = $"{nomeSugerido}_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Exportar dados para CSV"
            })
            {
                if (sfd.ShowDialog(owner) != DialogResult.OK) return;

                var sb = new StringBuilder();
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(';');
                    sb.Append(EscaparCsv(dgv.Columns[c].HeaderText));
                }
                sb.AppendLine();

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    for (int c = 0; c < dgv.Columns.Count; c++)
                    {
                        if (c > 0) sb.Append(';');
                        sb.Append(EscaparCsv(Convert.ToString(row.Cells[c].Value)));
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                MessageBox.Show(owner, $"Exportação concluída com sucesso:\n{sfd.FileName}", "SIBINAC — Exportação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string EscaparCsv(string valor)
        {
            var s = valor ?? string.Empty;
            if (s.Contains(";") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        public static void AbrirJanelaFilha(Form pai, Form filha)
        {
            if (filha == null) return;
            var area = AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea);
            filha.StartPosition = FormStartPosition.Manual;
            filha.Location = area.Location;
            filha.Size = area.Size;
            ConfirmacaoFecho.Registar(filha);
            filha.Show();
        }
    }
}
