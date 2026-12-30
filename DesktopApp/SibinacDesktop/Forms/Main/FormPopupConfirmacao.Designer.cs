using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.Main;

partial class FormPopupConfirmacao
{
    private System.ComponentModel.IContainer components;
    private Panel pnlAcento;
    private Panel pnlIcone;
    private Label lblTitulo;
    private Label lblMensagem;
    private Panel pnlSeparador;
    private Button btnContinuar;
    private Button btnConfirmar;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPopupConfirmacao));
            this.pnlAcento = new System.Windows.Forms.Panel();
            this.pnlIcone = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblMensagem = new System.Windows.Forms.Label();
            this.pnlSeparador = new System.Windows.Forms.Panel();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // pnlAcento
            // 
            this.pnlAcento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.pnlAcento.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcento.Location = new System.Drawing.Point(0, 0);
            this.pnlAcento.Name = "pnlAcento";
            this.pnlAcento.Size = new System.Drawing.Size(476, 4);
            this.pnlAcento.TabIndex = 6;
            // 
            // pnlIcone
            // 
            this.pnlIcone.BackColor = System.Drawing.Color.Transparent;
            this.pnlIcone.Location = new System.Drawing.Point(24, 44);
            this.pnlIcone.Name = "pnlIcone";
            this.pnlIcone.Size = new System.Drawing.Size(48, 48);
            this.pnlIcone.TabIndex = 5;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoEllipsis = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTitulo.Location = new System.Drawing.Point(86, 40);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(366, 28);
            this.lblTitulo.TabIndex = 4;
            // 
            // lblMensagem
            // 
            this.lblMensagem.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            this.lblMensagem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblMensagem.Location = new System.Drawing.Point(87, 72);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(365, 52);
            this.lblMensagem.TabIndex = 3;
            // 
            // pnlSeparador
            // 
            this.pnlSeparador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(214)))), ((int)(((byte)(200)))));
            this.pnlSeparador.Location = new System.Drawing.Point(24, 147);
            this.pnlSeparador.Name = "pnlSeparador";
            this.pnlSeparador.Size = new System.Drawing.Size(428, 1);
            this.pnlSeparador.TabIndex = 2;
            // 
            // btnContinuar
            // 
            this.btnContinuar.BackColor = System.Drawing.Color.White;
            this.btnContinuar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnContinuar.DialogResult = System.Windows.Forms.DialogResult.No;
            this.btnContinuar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnContinuar.FlatAppearance.BorderSize = 0;
            this.btnContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinuar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.3F, System.Drawing.FontStyle.Bold);
            this.btnContinuar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.btnContinuar.Location = new System.Drawing.Point(170, 160);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(110, 36);
            this.btnContinuar.TabIndex = 1;
            this.btnContinuar.Text = "Não";
            this.btnContinuar.UseVisualStyleBackColor = false;
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmar.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.btnConfirmar.FlatAppearance.BorderSize = 0;
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.3F, System.Drawing.FontStyle.Bold);
            this.btnConfirmar.ForeColor = System.Drawing.Color.White;
            this.btnConfirmar.Location = new System.Drawing.Point(290, 160);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(162, 36);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "Sim, Sair do Sistema";
            this.btnConfirmar.UseVisualStyleBackColor = false;
            // 
            // FormPopupConfirmacao
            // 
            this.AcceptButton = this.btnConfirmar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnContinuar;
            this.ClientSize = new System.Drawing.Size(476, 216);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.btnContinuar);
            this.Controls.Add(this.pnlSeparador);
            this.Controls.Add(this.lblMensagem);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlIcone);
            this.Controls.Add(this.pnlAcento);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPopupConfirmacao";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SIBINAC — Confirmação";
            this.ResumeLayout(false);

    }
}
