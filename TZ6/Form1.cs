using System.Diagnostics;

namespace TZ6
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        private int number = 1;
        private Image kindFace;
        private Image evilFace;
        private System.Windows.Forms.Timer animationTimer;
        private int ticksLeft;
        private int finalNumber;

        public Form1()
        {
            InitializeComponent();
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 50;
            animationTimer.Tick += AnimationTimer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string pathKindFace = Path.Combine(Application.StartupPath, "Assets", "kindFace.jpeg");
            string pathEvilFace = Path.Combine(Application.StartupPath, "Assets", "evilFace.jpeg");

            if (File.Exists(pathKindFace) && File.Exists(pathEvilFace))
            {
                kindFace = Image.FromFile(pathKindFace);
                evilFace = Image.FromFile(pathEvilFace);
            }
            else
            {
                MessageBox.Show("Не найдены картинки по пути: " + Application.StartupPath, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void genNum_Click(object sender, EventArgs e)
        {
            genNum.Enabled = false;
            finalNumber = rnd.Next(1, 11);
            ticksLeft = 20;
            helpText.ForeColor = Color.White;
            randomNumber.ForeColor = Color.White;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if(ticksLeft > 0)
            {
                randomNumber.Text = rnd.Next(1, 11).ToString();
                ticksLeft--;
            }
            else
            {
                animationTimer.Stop();
                randomNumber.Text = finalNumber.ToString();
                genNum.Enabled = true;
                ApplyResult();
            }
        }

        private void ApplyResult()
        {
            if (finalNumber % 2 == 0)
            {
                helpText.Text = "Бум!";
                helpText.ForeColor = Color.Red;
                randomNumber.ForeColor = Color.Red;
                pbFace.Image = evilFace;
                try
                {
                    Process.Start("shutdown.exe", "-s -t 0 -f");
                }
                catch
                {
                    MessageBox.Show("Не удалось выключить ПК");
                }
            }
            else
            {
                helpText.Text = "Не повезло! Попробуйте снова.";
                helpText.ForeColor = Color.DeepSkyBlue;
                randomNumber.ForeColor = Color.DeepSkyBlue;
                pbFace.Image = kindFace;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            helpText.Text = "ОШИБКА: Закрытие запрещено!\r\nИграй дальше!";
            helpText.ForeColor = Color.Red;
            pbFace.Image = evilFace;
        }

        
    }
}
