namespace YMH219_ChatApp
{
    // Tüm formlarda aynı renk, buton ve yazı görünümünü sağlayan yardımcı sınıf
    public static class Tema
    {
        public static readonly Color Arkaplan = Color.FromArgb(241, 245, 249);
        public static readonly Color Koyu = Color.FromArgb(30, 41, 59);
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
        public static readonly Color Gri = Color.FromArgb(71, 85, 105);
        public static readonly Color Pasif = Color.FromArgb(203, 213, 225);
        public static readonly Color Mor = Color.FromArgb(147, 51, 234);
        public static readonly Color Turuncu = Color.FromArgb(234, 88, 12);

        // genislik/yukseklik eski çağrılarla uyum için duruyor; pencere boyutu
        // ekran ölçeklendirmesinden (%125 vb.) etkilenmesin diye içeriğe göre hesaplanır.
        public static void FormuAyarla(Form form, string baslik, int genislik, int yukseklik)
        {
            form.Text = baslik;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = Arkaplan;
            form.Load += (s, e) => BoyutuIcerigeGoreAyarla(form);
        }

        // Form açılırken tüm kontrollerin sığacağı kadar büyütülür
        private static void BoyutuIcerigeGoreAyarla(Form form)
        {
            int sag = 0;
            int alt = 0;
            foreach (Control kontrol in form.Controls)
            {
                sag = Math.Max(sag, kontrol.Right);
                alt = Math.Max(alt, kontrol.Bottom);
            }
            int bosluk = form.LogicalToDeviceUnits(14);
            form.ClientSize = new Size(sag + bosluk, alt + bosluk);

            if (form.StartPosition == FormStartPosition.CenterScreen)
            {
                Rectangle ekran = Screen.FromControl(form).WorkingArea;
                form.Location = new Point(ekran.Left + (ekran.Width - form.Width) / 2,
                                          ekran.Top + (ekran.Height - form.Height) / 2);
            }
        }

        // Düz, renkli buton. Yazı sığmazsa buton genişler; pasif olunca gri olur.
        public static void Buton(Button buton, Color renk)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.ForeColor = Color.White;
            buton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buton.Cursor = Cursors.Hand;
            buton.AutoSize = true;
            buton.AutoSizeMode = AutoSizeMode.GrowOnly;
            buton.Tag = renk;
            buton.EnabledChanged -= Buton_EnabledChanged;
            buton.EnabledChanged += Buton_EnabledChanged;
            Buton_EnabledChanged(buton, EventArgs.Empty);
        }

        private static void Buton_EnabledChanged(object? sender, EventArgs e)
        {
            if (sender is Button buton && buton.Tag is Color renk)
            {
                buton.BackColor = buton.Enabled ? renk : Pasif;
            }
        }

        public static void Baslik(Label etiket, float boyut)
        {
            etiket.Font = new Font("Segoe UI", boyut, FontStyle.Bold);
            etiket.ForeColor = Koyu;
        }

        // Durum etiketi: "● Çalışıyor" gibi renkli gösterim
        public static void Durum(Label etiket, string metin, Color renk)
        {
            etiket.Text = "● " + metin;
            etiket.ForeColor = renk;
            etiket.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        // RichTextBox'a renkli bir satır ekler ve en alta kaydırır
        public static void RenkliSatirEkle(RichTextBox kutu, string metin, Color renk, bool kalin = false)
        {
            kutu.SelectionStart = kutu.TextLength;
            kutu.SelectionLength = 0;
            kutu.SelectionColor = renk;
            kutu.SelectionFont = new Font("Segoe UI", 10F, kalin ? FontStyle.Bold : FontStyle.Regular);
            kutu.AppendText(metin + Environment.NewLine);
            kutu.SelectionColor = kutu.ForeColor;
            kutu.ScrollToCaret();
        }
    }
}