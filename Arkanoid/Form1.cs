using Arkanoid.Properties;
using Microsoft.VisualBasic.Logging;

namespace Arkanoid
{
    public partial class Form1 : Form
    {

        public int speed = 3;
        Keys keys;
        PictureBox logo;
        public bool collisione = false;
        List<PictureBox> Blocchi = new List<PictureBox>()
        {
            
            //test

        };
        public Form1()
        {
            InitializeComponent();
        }

        private void SchermataIniziale()
        {
            logo = new PictureBox();
            logo.Image=Resources.logo95;
            logo.BackColor = System.Drawing.Color.Transparent;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Height = this.ClientSize.Height / 3;
            logo.Width = this.ClientSize.Width / 2;
            logo.Top = this.ClientSize.Height / 4;
            logo.Left = (this.ClientSize.Width - logo.Width) / 2;
            this.Controls.Add(logo);
            Barra.Visible = false;
            palla.Visible = false;
        }
        public record Movimento(int left, int right, int up, int down);
        private void Barra_Movimento()
        {

            Barra.Left = (this.ClientSize.Width - Barra.Width) / 2;
            Barra.Visible = true;
            IProgress<Movimento> progress = new Progress<Movimento>(
                valore =>
                {
                    if (keys == Keys.Left && Barra.Left > 0)
                    {
                        Barra.Left -= speed;
                    }
                    else if (keys == Keys.Right && Barra.Right < this.ClientSize.Width)
                    {
                        Barra.Left += speed;
                    }
                }
            );
            var task = Task.Run(() =>
            {
                while (true)
                {
                    progress.Report(new Movimento(speed, speed, 0, 0));
                    Task.Delay(10).Wait();
                }
            });
        }
        private void Pallina()
        {
            palla.Left = (this.ClientSize.Width - Barra.Width) / 2;
            palla.Visible = true;
            IProgress<Movimento> progress = new Progress<Movimento>(
                valore =>
                {
                    palla.Left -= speed;
                }
            );
            var task = Task.Run(() =>
            {
                while (true)
                {
                    progress.Report(new Movimento(speed, speed, 0, 0));
                    Task.Delay(10).Wait();
                }
            });
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            SchermataIniziale();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (logo != null)
            {
                this.Controls.Remove(logo);
                single_p.Visible = false;
                Barra_Movimento();
                Pallina();
            }
        }
        private void button1_KeyDown(object sender, KeyEventArgs e)
        {
            keys = e.KeyCode;
        }
        private void button1_KeyUp(object sender, KeyEventArgs e)
        {
            keys = Keys.None;
        }
    }
}
