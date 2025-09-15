namespace KvadratickaRovnice
{
    partial class Form1
    {
        /// <summary>
        /// Vyčištění zdrojů.
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.ComponentModel.IContainer components = null;

        #region Kód generovaný návrhářem Windows Form

        private void InitializeComponent()
        {
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblC = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.btnSolve = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResultCaption = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Form
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Kvadratická rovnice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; // hezčí s Help
            this.MaximizeBox = true;  // tvoje knihovna to pak přepne dle potřeby
            this.MinimizeBox = true;  // dto
            this.ClientSize = new System.Drawing.Size(440, 265);
            this.AcceptButton = this.btnSolve;
            this.CancelButton = this.btnClear;

            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(24, 24);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(76, 15);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "Koeficient a:";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(24, 60);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(76, 15);
            this.lblB.TabIndex = 1;
            this.lblB.Text = "Koeficient b:";
            // 
            // lblC
            // 
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(24, 96);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(76, 15);
            this.lblC.TabIndex = 2;
            this.lblC.Text = "Koeficient c:";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(120, 21);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(120, 23);
            this.txtA.TabIndex = 3;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(120, 57);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(120, 23);
            this.txtB.TabIndex = 4;
            // 
            // txtC
            // 
            this.txtC.Location = new System.Drawing.Point(120, 93);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(120, 23);
            this.txtC.TabIndex = 5;
            // 
            // btnSolve
            // 
            this.btnSolve.Location = new System.Drawing.Point(270, 21);
            this.btnSolve.Name = "btnSolve";
            this.btnSolve.Size = new System.Drawing.Size(140, 32);
            this.btnSolve.TabIndex = 6;
            this.btnSolve.Text = "Vypočítat";
            this.btnSolve.UseVisualStyleBackColor = true;
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // btnClear
            // 
            this.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClear.Location = new System.Drawing.Point(270, 61);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 32);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Vymazat";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblResultCaption
            // 
            this.lblResultCaption.AutoSize = true;
            this.lblResultCaption.Location = new System.Drawing.Point(24, 140);
            this.lblResultCaption.Name = "lblResultCaption";
            this.lblResultCaption.Size = new System.Drawing.Size(57, 15);
            this.lblResultCaption.TabIndex = 8;
            this.lblResultCaption.Text = "Výsledek:";
            // 
            // lblResult
            // 
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(24, 160);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(386, 80);
            this.lblResult.TabIndex = 9;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // 
            // Add controls
            // 
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.lblC);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtC);
            this.Controls.Add(this.btnSolve);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblResultCaption);
            this.Controls.Add(this.lblResult);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResultCaption;
        private System.Windows.Forms.Label lblResult;
    }
}
