namespace Ensamblado
{
    partial class MenuMatrices
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.bnMenu = new System.Windows.Forms.Button();
            this.btnCramer = new System.Windows.Forms.Button();
            this.btnGauss = new System.Windows.Forms.Button();
            this.btnInversa = new System.Windows.Forms.Button();
            this.btnCofactores = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bnMenu
            // 
            this.bnMenu.Location = new System.Drawing.Point(622, 51);
            this.bnMenu.Name = "bnMenu";
            this.bnMenu.Size = new System.Drawing.Size(127, 67);
            this.bnMenu.TabIndex = 0;
            this.bnMenu.Text = "Menu\r\nPrincipal\r\n";
            this.bnMenu.UseVisualStyleBackColor = true;
            this.bnMenu.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCramer
            // 
            this.btnCramer.Location = new System.Drawing.Point(36, 236);
            this.btnCramer.Name = "btnCramer";
            this.btnCramer.Size = new System.Drawing.Size(127, 67);
            this.btnCramer.TabIndex = 1;
            this.btnCramer.Text = "Cramer";
            this.btnCramer.UseVisualStyleBackColor = true;
            this.btnCramer.Click += new System.EventHandler(this.btnCramer_Click);
            // 
            // btnGauss
            // 
            this.btnGauss.Location = new System.Drawing.Point(230, 236);
            this.btnGauss.Name = "btnGauss";
            this.btnGauss.Size = new System.Drawing.Size(127, 67);
            this.btnGauss.TabIndex = 2;
            this.btnGauss.Text = "Gauss";
            this.btnGauss.UseVisualStyleBackColor = true;
            this.btnGauss.Click += new System.EventHandler(this.btnGauss_Click);
            // 
            // btnInversa
            // 
            this.btnInversa.Location = new System.Drawing.Point(435, 236);
            this.btnInversa.Name = "btnInversa";
            this.btnInversa.Size = new System.Drawing.Size(127, 67);
            this.btnInversa.TabIndex = 3;
            this.btnInversa.Text = "Inversa\r\nGauss\r\n";
            this.btnInversa.UseVisualStyleBackColor = true;
            this.btnInversa.Click += new System.EventHandler(this.btnInversa_Click);
            // 
            // btnCofactores
            // 
            this.btnCofactores.Location = new System.Drawing.Point(622, 236);
            this.btnCofactores.Name = "btnCofactores";
            this.btnCofactores.Size = new System.Drawing.Size(127, 67);
            this.btnCofactores.TabIndex = 4;
            this.btnCofactores.Text = "Inversa\r\nCofactores\r\n";
            this.btnCofactores.UseVisualStyleBackColor = true;
            this.btnCofactores.Click += new System.EventHandler(this.btnCofactores_Click);
            // 
            // MenuMatrices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCofactores);
            this.Controls.Add(this.btnInversa);
            this.Controls.Add(this.btnGauss);
            this.Controls.Add(this.btnCramer);
            this.Controls.Add(this.bnMenu);
            this.Name = "MenuMatrices";
            this.Text = "MenuMatrices";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bnMenu;
        private System.Windows.Forms.Button btnCramer;
        private System.Windows.Forms.Button btnGauss;
        private System.Windows.Forms.Button btnInversa;
        private System.Windows.Forms.Button btnCofactores;
    }
}