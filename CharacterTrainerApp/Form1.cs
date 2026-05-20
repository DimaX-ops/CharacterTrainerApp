using System;
using System.Drawing;
using System.Windows.Forms;

namespace CharacterTrainerApp
{
    public partial class Form1 : Form
    {
        private int strength = 5;
        private int agility = 5;
        private int gold = 20;
        private int energy = 20;

        private Label lblStats;
        private Label lblEnergy;
        private Button btnTrain;
        private Button btnWork;
        private Button btnRest;
        private ComboBox cmbShop;
        private Label lblPrice;
        private Button btnBuy;
        private Button btnGoBattle;

        // Четко указываем тип таймера, чтобы не было ошибок
        private System.Windows.Forms.Timer energyTimer;

        public Form1()
        {
            this.Text = "Тренировка героя";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 250);

            lblStats = new Label { Location = new Point(30, 20), Size = new Size(340, 60), Font = new Font("Arial", 11, FontStyle.Bold) };
            lblEnergy = new Label { Location = new Point(30, 85), Size = new Size(340, 25), Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.DarkRed };

            btnTrain = new Button { Text = "Тренироваться (+1 Сила)", Location = new Point(30, 120), Size = new Size(160, 40), BackColor = Color.LightBlue, FlatStyle = FlatStyle.Flat };
            btnTrain.Click += BtnTrain_Click;

            btnWork = new Button { Text = "Работать (+10 Золота)", Location = new Point(210, 120), Size = new Size(160, 40), BackColor = Color.Khaki, FlatStyle = FlatStyle.Flat };
            btnWork.Click += BtnWork_Click;

            btnRest = new Button { Text = "Отдохнуть (+10 Энергии | 5$)", Location = new Point(30, 170), Size = new Size(340, 35), BackColor = Color.LightPink, FlatStyle = FlatStyle.Flat };
            btnRest.Click += BtnRest_Click;

            cmbShop = new ComboBox { Location = new Point(30, 240), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbShop.Items.AddRange(new string[] { "Гантели (+5 Силы)", "Витамины (+5 Ловкости)" });
            cmbShop.SelectedIndex = 0;
            cmbShop.SelectedIndexChanged += CmbShop_SelectedIndexChanged;

            lblPrice = new Label { Location = new Point(240, 243), Size = new Size(130, 20), Font = new Font("Arial", 10, FontStyle.Italic) };

            btnBuy = new Button { Text = "Купить предмет", Location = new Point(30, 280), Size = new Size(340, 35), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
            btnBuy.Click += BtnBuy_Click;

            btnGoBattle = new Button { Text = "В БОЙ!", Location = new Point(30, 370), Size = new Size(340, 50), BackColor = Color.Tomato, ForeColor = Color.White, Font = new Font("Arial", 14, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnGoBattle.Click += BtnGoBattle_Click;

            // Создаем таймер правильно
            energyTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            energyTimer.Tick += EnergyTimer_Tick;
            energyTimer.Start();

            this.Controls.AddRange(new Control[] { lblStats, lblEnergy, btnTrain, btnWork, btnRest, cmbShop, lblPrice, btnBuy, btnGoBattle });
            UpdateUI();
        }

        private void UpdateUI()
        {
            lblStats.Text = $"Сила: {strength}\nЛовкость: {agility}\nЗолото: {gold} $";
            lblEnergy.Text = $"Энергия: {energy} (Таймер тикает!)";

            if (energy <= 0)
            {
                btnTrain.Enabled = false;
                btnWork.Enabled = false;
            }
            else
            {
                btnTrain.Enabled = true;
                btnWork.Enabled = true;
            }
        }

        private void EnergyTimer_Tick(object sender, EventArgs e)
        {
            if (energy > 0)
            {
                energy--;
                UpdateUI();
            }
        }

        private void BtnTrain_Click(object sender, EventArgs e)
        {
            strength += 1;
            energy--;
            UpdateUI();
        }

        private void BtnWork_Click(object sender, EventArgs e)
        {
            gold += 10;
            energy--;
            UpdateUI();
        }

        private void BtnRest_Click(object sender, EventArgs e)
        {
            if (gold >= 5)
            {
                gold -= 5;
                energy += 10;
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Не хватает золота на отдых!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CmbShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbShop.SelectedIndex == 0) lblPrice.Text = "Цена: 15 $";
            else if (cmbShop.SelectedIndex == 1) lblPrice.Text = "Цена: 25 $";
        }

        private void BtnBuy_Click(object sender, EventArgs e)
        {
            if (cmbShop.SelectedIndex == 0)
            {
                if (gold >= 15) { gold -= 15; strength += 5; }
                else { MessageBox.Show("Мало золота!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else if (cmbShop.SelectedIndex == 1)
            {
                if (gold >= 25) { gold -= 25; agility += 5; }
                else { MessageBox.Show("Мало золота!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            UpdateUI();
        }

        private void BtnGoBattle_Click(object sender, EventArgs e)
        {
            energyTimer.Stop();
            BattleForm battle = new BattleForm(this, strength, agility);
            battle.Show();
            this.Hide();
        }

        public void ResumeTimer()
        {
            energyTimer.Start();
            UpdateUI();
        }
    }
}
