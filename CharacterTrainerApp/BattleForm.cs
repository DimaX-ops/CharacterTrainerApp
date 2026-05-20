using System;
using System.Drawing;
using System.Windows.Forms;

namespace CharacterTrainerApp
{
    public class BattleForm : Form
    {
        private Form _mainMenu;
        private int _heroStrength;
        private int _heroAgility;
        private int bossHP = 100;

        private Label lblBossHP;
        private Label lblLog;
        private Button btnHit;
        private PictureBox picHero;
        private PictureBox picBoss;
        private Random rnd = new Random();

        public BattleForm(Form mainMenu, int strength, int agility)
        {
            _mainMenu = mainMenu;
            _heroStrength = strength;
            _heroAgility = agility;

            this.Text = "АРЕНА С БОССОМ";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 40);

            picHero = new PictureBox { Location = new Point(50, 50), Size = new Size(80, 80), BackColor = Color.DodgerBlue };
            Label lblHeroName = new Label { Text = "Твой Герой", Location = new Point(50, 140), Size = new Size(80, 20), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };

            picBoss = new PictureBox { Location = new Point(350, 50), Size = new Size(100, 100), BackColor = Color.Crimson };
            Label lblBossName = new Label { Text = "МЕГА БОСС", Location = new Point(350, 160), Size = new Size(100, 20), ForeColor = Color.Red, Font = new Font("Arial", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

            lblBossHP = new Label { Location = new Point(200, 50), Size = new Size(130, 30), Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.Lime, TextAlign = ContentAlignment.MiddleCenter };
            lblLog = new Label { Location = new Point(50, 200), Size = new Size(400, 40), Font = new Font("Arial", 11, FontStyle.Italic), ForeColor = Color.Orange, TextAlign = ContentAlignment.MiddleCenter };

            btnHit = new Button { Text = "УДАРИТЬ!", Location = new Point(50, 260), Size = new Size(400, 50), BackColor = Color.DarkOrange, ForeColor = Color.Black, Font = new Font("Arial", 14, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnHit.Click += BtnHit_Click;

            this.Controls.AddRange(new Control[] { picHero, lblHeroName, picBoss, lblBossName, lblBossHP, lblLog, btnHit });
            UpdateBattleUI();
        }

        private void UpdateBattleUI()
        {
            lblBossHP.Text = $"HP Босса: {bossHP}";
        }

        private void BtnHit_Click(object sender, EventArgs e)
        {
            int damage = _heroStrength * 2;
            bool isCrit = false;

            int chance = rnd.Next(1, 101);
            if (chance <= _heroAgility)
            {
                damage *= 2;
                isCrit = true;
            }

            bossHP -= damage;
            if (bossHP < 0) bossHP = 0;

            if (isCrit)
                lblLog.Text = $"КРИТИЧЕСКИЙ УДАР! Вы нанесли {damage} урона боссу!";
            else
                lblLog.Text = $"Вы нанесли {damage} урона боссу.";

            UpdateBattleUI();

            if (bossHP <= 0)
            {
                MessageBox.Show("ПОБЕДА! Главный boss повержен!", "Ура!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReturnToMenu();
            }
        }

        private void ReturnToMenu()
        {
            if (_mainMenu is Form1 menu) menu.ResumeTimer();
            _mainMenu.Show();
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (_mainMenu is Form1 menu) menu.ResumeTimer();
                _mainMenu.Show();
            }
        }
    }
}
