namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        private FrmSunucu? _sunucuPenceresi;
        private int _istemciSayaci = 0;

        public Form1()
        {
            InitializeComponent();
            GorunumuAyarla();

            btnSunucuAc.Click += BtnSunucuAc_Click;
            btnIstemciAc.Click += BtnIstemciAc_Click;
        }

        private void GorunumuAyarla()
        {
            Tema.FormuAyarla(this, "YMH219 Chat - Başlangıç", 440, 330);

            Tema.Baslik(lblBaslik, 18F);
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(36, 22);

            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 10F);
            lblAltBaslik.ForeColor = Tema.Gri;
            lblAltBaslik.Location = new Point(39, 66);

            Tema.Buton(btnSunucuAc, Tema.Mavi);
            btnSunucuAc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSunucuAc.Size = new Size(360, 56);
            btnSunucuAc.Location = new Point(40, 110);

            Tema.Buton(btnIstemciAc, Tema.Yesil);
            btnIstemciAc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIstemciAc.Size = new Size(360, 56);
            btnIstemciAc.Location = new Point(40, 180);

            lblBilgi.AutoSize = false;
            lblBilgi.Size = new Size(360, 50);
            lblBilgi.Location = new Point(40, 254);
            lblBilgi.ForeColor = Tema.Gri;
        }

        private void BtnSunucuAc_Click(object? sender, EventArgs e)
        {
            // Sunucu penceresi zaten açıksa ikincisini açmak yerine öne getirilir
            if (_sunucuPenceresi == null || _sunucuPenceresi.IsDisposed)
            {
                _sunucuPenceresi = new FrmSunucu();
                _sunucuPenceresi.Show();
            }
            else
            {
                _sunucuPenceresi.WindowState = FormWindowState.Normal;
                _sunucuPenceresi.Activate();
            }
        }

        private void BtnIstemciAc_Click(object? sender, EventArgs e)
        {
            // Her yeni istemci penceresi biraz kaydırılarak açılır, üst üste binmez
            _istemciSayaci++;
            FrmIstemci istemci = new FrmIstemci("Kullanici" + _istemciSayaci);
            istemci.StartPosition = FormStartPosition.Manual;
            int kaydirma = 40 * ((_istemciSayaci - 1) % 6);
            istemci.Location = new Point(120 + kaydirma, 80 + kaydirma);
            istemci.Show();
        }
    }
}