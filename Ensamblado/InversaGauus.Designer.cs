namespace Ensamblado
{
    partial class InversaGauus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InversaGauus));
            this.lblMenu4 = new System.Windows.Forms.Label();
            this.lblMenu3 = new System.Windows.Forms.Label();
            this.lblMenu2 = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.btnmenu = new System.Windows.Forms.Button();
            this.rbtn2x2 = new System.Windows.Forms.RadioButton();
            this.rbtnMatriz3x3 = new System.Windows.Forms.RadioButton();
            this.img2x2 = new System.Windows.Forms.PictureBox();
            this.img3x3 = new System.Windows.Forms.PictureBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.img2x2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img3x3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMenu4
            // 
            this.lblMenu4.AutoSize = true;
            this.lblMenu4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu4.Location = new System.Drawing.Point(12, 245);
            this.lblMenu4.Name = "lblMenu4";
            this.lblMenu4.Size = new System.Drawing.Size(822, 32);
            this.lblMenu4.TabIndex = 20;
            this.lblMenu4.Text = "Elija su opción preferida y posteriormente, presione Enviar";
            // 
            // lblMenu3
            // 
            this.lblMenu3.AutoSize = true;
            this.lblMenu3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu3.Location = new System.Drawing.Point(186, 186);
            this.lblMenu3.Name = "lblMenu3";
            this.lblMenu3.Size = new System.Drawing.Size(407, 32);
            this.lblMenu3.TabIndex = 19;
            this.lblMenu3.Text = "¿Qué matriz desea resolver?";
            // 
            // lblMenu2
            // 
            this.lblMenu2.AutoSize = true;
            this.lblMenu2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu2.Location = new System.Drawing.Point(132, 111);
            this.lblMenu2.Name = "lblMenu2";
            this.lblMenu2.Size = new System.Drawing.Size(553, 39);
            this.lblMenu2.TabIndex = 18;
            this.lblMenu2.Text = "siga las siguientes instrucciones";
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.Location = new System.Drawing.Point(59, 22);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(762, 39);
            this.lblMenu.TabIndex = 17;
            this.lblMenu.Text = "Bienvenido al programa de matrices inversas";
            // 
            // btnmenu
            // 
            this.btnmenu.Location = new System.Drawing.Point(912, 96);
            this.btnmenu.Name = "btnmenu";
            this.btnmenu.Size = new System.Drawing.Size(93, 70);
            this.btnmenu.TabIndex = 21;
            this.btnmenu.Text = "Menu";
            this.btnmenu.UseVisualStyleBackColor = true;
            this.btnmenu.Click += new System.EventHandler(this.btnmenu_Click);
            // 
            // rbtn2x2
            // 
            this.rbtn2x2.AutoSize = true;
            this.rbtn2x2.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn2x2.Location = new System.Drawing.Point(698, 440);
            this.rbtn2x2.Name = "rbtn2x2";
            this.rbtn2x2.Size = new System.Drawing.Size(145, 31);
            this.rbtn2x2.TabIndex = 25;
            this.rbtn2x2.TabStop = true;
            this.rbtn2x2.Text = "Matriz 2x2";
            this.rbtn2x2.UseVisualStyleBackColor = true;
            // 
            // rbtnMatriz3x3
            // 
            this.rbtnMatriz3x3.AutoSize = true;
            this.rbtnMatriz3x3.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMatriz3x3.Location = new System.Drawing.Point(157, 446);
            this.rbtnMatriz3x3.Name = "rbtnMatriz3x3";
            this.rbtnMatriz3x3.Size = new System.Drawing.Size(145, 31);
            this.rbtnMatriz3x3.TabIndex = 24;
            this.rbtnMatriz3x3.TabStop = true;
            this.rbtnMatriz3x3.Text = "Matriz 3x3";
            this.rbtnMatriz3x3.UseVisualStyleBackColor = true;
            // 
            // img2x2
            // 
            this.img2x2.Image = ((System.Drawing.Image)(resources.GetObject("img2x2.Image")));
            this.img2x2.Location = new System.Drawing.Point(586, 282);
            this.img2x2.Name = "img2x2";
            this.img2x2.Size = new System.Drawing.Size(346, 195);
            this.img2x2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img2x2.TabIndex = 23;
            this.img2x2.TabStop = false;
            // 
            // img3x3
            // 
            this.img3x3.Image = ((System.Drawing.Image)(resources.GetObject("img3x3.Image")));
            this.img3x3.Location = new System.Drawing.Point(103, 330);
            this.img3x3.Name = "img3x3";
            this.img3x3.Size = new System.Drawing.Size(228, 141);
            this.img3x3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img3x3.TabIndex = 22;
            this.img3x3.TabStop = false;
            // 
            // btnEnviar
            // 
            this.btnEnviar.BackColor = System.Drawing.Color.Brown;
            this.btnEnviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviar.FlatAppearance.BorderSize = 0;
            this.btnEnviar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnEnviar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnEnviar.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviar.ForeColor = System.Drawing.Color.Black;
            this.btnEnviar.Location = new System.Drawing.Point(417, 531);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(124, 44);
            this.btnEnviar.TabIndex = 26;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = false;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // InversaGauus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 601);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.rbtn2x2);
            this.Controls.Add(this.rbtnMatriz3x3);
            this.Controls.Add(this.img2x2);
            this.Controls.Add(this.img3x3);
            this.Controls.Add(this.btnmenu);
            this.Controls.Add(this.lblMenu4);
            this.Controls.Add(this.lblMenu3);
            this.Controls.Add(this.lblMenu2);
            this.Controls.Add(this.lblMenu);
            this.Name = "InversaGauus";
            this.Text = "InversaGauus";
            ((System.ComponentModel.ISupportInitialize)(this.img2x2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img3x3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMenu4;
        private System.Windows.Forms.Label lblMenu3;
        private System.Windows.Forms.Label lblMenu2;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Button btnmenu;
        private System.Windows.Forms.RadioButton rbtn2x2;
        private System.Windows.Forms.RadioButton rbtnMatriz3x3;
        private System.Windows.Forms.PictureBox img2x2;
        private System.Windows.Forms.PictureBox img3x3;
        private System.Windows.Forms.Button btnEnviar;
    }
}