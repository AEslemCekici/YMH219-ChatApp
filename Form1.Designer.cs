namespace YMH219_ChatApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnIstemciAc = new Button();
            btnSunucuAc = new Button();
            lblBilgi = new Label();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            SuspendLayout();
            // 
            // btnIstemciAc
            // 
            btnIstemciAc.Location = new Point(129, 260);
            btnIstemciAc.Name = "btnIstemciAc";
            btnIstemciAc.Size = new Size(360, 56);
            btnIstemciAc.TabIndex = 9;
            btnIstemciAc.Text = "Yeni İstemci Penceresi Aç\t";
            btnIstemciAc.UseVisualStyleBackColor = true;
            // 
            // btnSunucuAc
            // 
            btnSunucuAc.Location = new Point(129, 190);
            btnSunucuAc.Name = "btnSunucuAc";
            btnSunucuAc.Size = new Size(360, 56);
            btnSunucuAc.TabIndex = 8;
            btnSunucuAc.Text = "Sunucu Penceresini Aç";
            btnSunucuAc.UseVisualStyleBackColor = true;
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Location = new Point(129, 333);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(553, 20);
            lblBilgi.TabIndex = 7;
            lblBilgi.Text = "İpucu: Önce sunucuyu başlatın, ardından bir veya daha fazla istemci penceresi açın.\t";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(122, 140);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(242, 20);
            lblAltBaslik.TabIndex = 6;
            lblAltBaslik.Text = "TCP istemci - sunucu sohbet sistemi";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(119, 97);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(120, 20);
            lblBaslik.TabIndex = 5;
            lblBaslik.Text = "Chat Uygulaması";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnIstemciAc);
            Controls.Add(btnSunucuAc);
            Controls.Add(lblBilgi);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIstemciAc;
        private Button btnSunucuAc;
        private Label lblBilgi;
        private Label lblAltBaslik;
        private Label lblBaslik;
    }
}
