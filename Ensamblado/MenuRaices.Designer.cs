namespace Ensamblado
{
    partial class MenuRaices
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
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnBiseccion = new System.Windows.Forms.Button();
            this.btnRegula = new System.Windows.Forms.Button();
            this.btnNewton = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMenu
            // 
            this.btnMenu.Location = new System.Drawing.Point(606, 81);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(129, 76);
            this.btnMenu.TabIndex = 0;
            this.btnMenu.Text = "Menu";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnBiseccion
            // 
            this.btnBiseccion.Location = new System.Drawing.Point(12, 250);
            this.btnBiseccion.Name = "btnBiseccion";
            this.btnBiseccion.Size = new System.Drawing.Size(129, 76);
            this.btnBiseccion.TabIndex = 1;
            this.btnBiseccion.Text = "Metodo\r\nBisección o Bolzano";
            this.btnBiseccion.UseVisualStyleBackColor = true;
            this.btnBiseccion.Click += new System.EventHandler(this.btnBiseccion_Click);
            // 
            // btnRegula
            // 
            this.btnRegula.Location = new System.Drawing.Point(201, 250);
            this.btnRegula.Name = "btnRegula";
            this.btnRegula.Size = new System.Drawing.Size(129, 76);
            this.btnRegula.TabIndex = 2;
            this.btnRegula.Text = "Metodo Regula Falsi";
            this.btnRegula.UseVisualStyleBackColor = true;
            this.btnRegula.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnNewton
            // 
            this.btnNewton.Location = new System.Drawing.Point(413, 250);
            this.btnNewton.Name = "btnNewton";
            this.btnNewton.Size = new System.Drawing.Size(129, 76);
            this.btnNewton.TabIndex = 3;
            this.btnNewton.Text = "Metodo Newton Rapshon";
            this.btnNewton.UseVisualStyleBackColor = true;
            this.btnNewton.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(606, 250);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(129, 76);
            this.button5.TabIndex = 4;
            this.button5.Text = "button5";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // MenuRaices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.btnNewton);
            this.Controls.Add(this.btnRegula);
            this.Controls.Add(this.btnBiseccion);
            this.Controls.Add(this.btnMenu);
            this.Name = "MenuRaices";
            this.Text = "MenuRaices";
            this.Load += new System.EventHandler(this.MenuRaices_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnBiseccion;
        private System.Windows.Forms.Button btnRegula;
        private System.Windows.Forms.Button btnNewton;
        private System.Windows.Forms.Button button5;
    }
}