using System.Drawing;
using System.Windows.Forms;

namespace SIBINAC.Pericia
{
    partial class ParametrosPesquisaForm
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.lblModo = new Label();
            this.cmbModoPesquisa = new ComboBox();
            this.lblScore = new Label();
            this.numScore = new NumericUpDown();
            this.lblRotacao = new Label();
            this.numRotacao = new NumericUpDown();
            this.lblCandidatos = new Label();
            this.numMaxCandidatos = new NumericUpDown();
            this.btnAplicar = new Button();
            this.btnCancelar = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.numScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRotacao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxCandidatos)).BeginInit();
            this.SuspendLayout();

            this.lblModo.Location = new Point(20, 22);
            this.lblModo.Size = new Size(180, 22);
            this.lblModo.Text = "Modo de Pesquisa:";

            this.cmbModoPesquisa.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbModoPesquisa.Items.AddRange(new object[] { "1:N Tenprint / Latent", "1:1 Verificação Identidade", "Latente x Decadactilar" });
            this.cmbModoPesquisa.Location = new Point(210, 20);
            this.cmbModoPesquisa.Size = new Size(230, 24);

            this.lblScore.Location = new Point(20, 62);
            this.lblScore.Size = new Size(180, 22);
            this.lblScore.Text = "Limiar Mínimo de Score:";

            this.numScore.Maximum = 1000000;
            this.numScore.Location = new Point(210, 60);
            this.numScore.Size = new Size(230, 24);

            this.lblRotacao.Location = new Point(20, 102);
            this.lblRotacao.Size = new Size(180, 22);
            this.lblRotacao.Text = "Rotação Máxima (± Graus):";

            this.numRotacao.Maximum = 180;
            this.numRotacao.Location = new Point(210, 100);
            this.numRotacao.Size = new Size(230, 24);

            this.lblCandidatos.Location = new Point(20, 142);
            this.lblCandidatos.Size = new Size(180, 22);
            this.lblCandidatos.Text = "Máx. Candidatos Retornados:";

            this.numMaxCandidatos.Minimum = 1;
            this.numMaxCandidatos.Maximum = 500;
            this.numMaxCandidatos.Location = new Point(210, 140);
            this.numMaxCandidatos.Size = new Size(230, 24);

            this.btnAplicar.Location = new Point(240, 195);
            this.btnAplicar.Size = new Size(95, 32);
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);

            this.btnCancelar.Location = new Point(345, 195);
            this.btnCancelar.Size = new Size(95, 32);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            this.ClientSize = new Size(465, 248);
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "ParametrosPesquisaForm";
            this.Text = "SIBINAC — Parâmetros de Pesquisa AFIS/ABIS";
            this.Controls.Add(this.lblModo);
            this.Controls.Add(this.cmbModoPesquisa);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.numScore);
            this.Controls.Add(this.lblRotacao);
            this.Controls.Add(this.numRotacao);
            this.Controls.Add(this.lblCandidatos);
            this.Controls.Add(this.numMaxCandidatos);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.btnCancelar);

            ((System.ComponentModel.ISupportInitialize)(this.numScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRotacao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxCandidatos)).EndInit();
            this.Load += new System.EventHandler(this.ParametrosPesquisaForm_Load);
            this.ResumeLayout(false);
        }

        private Label lblModo;
        private ComboBox cmbModoPesquisa;
        private Label lblScore;
        private NumericUpDown numScore;
        private Label lblRotacao;
        private NumericUpDown numRotacao;
        private Label lblCandidatos;
        private NumericUpDown numMaxCandidatos;
        private Button btnAplicar;
        private Button btnCancelar;
    }
}
