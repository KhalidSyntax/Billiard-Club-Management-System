using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BilliardClub
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Table[] Tables;
        private ClubSummary Summary;

        private Label[] lblTablesCase;
        private Label[] lblTimesIn;
        private Label[] lblDurationOfTimes;
        private Label[] lblTimeCounters;
        private Label[] lblPrices;

        private TextBox[] tbPlayerNames;
        private ComboBox[] cmbChoises;
        private Button[] btnStarts;
        private Button[] btnPauses;
        private Button[] btnStops;

        private void Form1_Load(object sender, EventArgs e)
        {
            Summary = new ClubSummary(9);

            InitUIArrays();     
            InitTables();       

            timer1.Start();
            ShowOnlineTables();
        }

        private void InitUIArrays()
        {
            lblTablesCase = new Label[]
            {
                lblModeTable1,lblModeTable2,lblModeTable3,
                lblModeTable4,lblModeTable5,lblModeTable6,
                lblModeTable7,lblModeTable8,lblModeTable9
            };

            lblTimesIn = new Label[]
            {
                lblTimeIn1,lblTimeIn2,lblTimeIn3,
                lblTimeIn4,lblTimeIn5,lblTimeIn6,
                lblTimeIn7,lblTimeIn8,lblTimeIn9
            };

            lblDurationOfTimes = new Label[]
            {
                lblDurationOfTime1,lblDurationOfTime2,lblDurationOfTime3,
                lblDurationOfTime4,lblDurationOfTime5,lblDurationOfTime6,
                lblDurationOfTime7,lblDurationOfTime8,lblDurationOfTime9
            };

            lblTimeCounters = new Label[]
            {
                lblTimeCounter1,lblTimeCounter2,lblTimeCounter3,
                lblTimeCounter4,lblTimeCounter5,lblTimeCounter6,
                lblTimeCounter7,lblTimeCounter8,lblTimeCounter9
            };

            lblPrices = new Label[]
            {
                lblPrice1,lblPrice2,lblPrice3,
                lblPrice4,lblPrice5,lblPrice6,
                lblPrice7,lblPrice8,lblPrice9
            };

            tbPlayerNames = new TextBox[]
            {
                tbPlayerName1,tbPlayerName2,tbPlayerName3,
                tbPlayerName4,tbPlayerName5,tbPlayerName6,
                tbPlayerName7,tbPlayerName8,tbPlayerName9
            };

            cmbChoises = new ComboBox[]
            {
                cmbChoise1,cmbChoise2,cmbChoise3,
                cmbChoise4,cmbChoise5,cmbChoise6,
                cmbChoise7,cmbChoise8,cmbChoise9
            };

            btnStarts = new Button[]
            {
                btnStart1,btnStart2,btnStart3,
                btnStart4,btnStart5,btnStart6,
                btnStart7,btnStart8,btnStart9
            };

            btnPauses = new Button[]
            {
                btnPause1,btnPause2,btnPause3,
                btnPause4,btnPause5,btnPause6,
                btnPause7,btnPause8,btnPause9
            };

            btnStops = new Button[]
            {
                btnStop1,btnStop2,btnStop3,
                btnStop4,btnStop5,btnStop6,
                btnStop7,btnStop8,btnStop9
            };
        }

        private void InitTables()
        {
            Tables = new Table[9];

            for (byte i = 0; i < Tables.Length; i++)
                Tables[i] = new Table();
        }

        private void MessageError()
        {
            MessageBox.Show(
                "Please fill in all required fields before starting.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private string FormatTimeForDisplay(float TotalSeconds)
        {
            int Hour = (int)TotalSeconds / 3600;
            int Minuts = (int)(TotalSeconds % 3600) / 60;
            int Seconds = (int)TotalSeconds % 60;

            if (Hour > 0)
                return $"{Hour:D2}:{Minuts:D2}:{Seconds:D2}";
            else
                return $"{Minuts:D2}:{Seconds:D2}";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateNow.Text = DateTime.Now.ToString("hh:mm:ss tt");

            for (byte i = 0; i < Tables.Length; i++)
            {
                Tables[i].Tick();
                UpdateTableUI(i);
                UpdateButtons(i);
            }
        }

        private void UpdateTableUI(byte i)
        {
            var table = Tables[i];

            if (lblTablesCase == null || table == null)
                return;

            lblDurationOfTimes[i].Text = FormatTimeForDisplay(table.PlayedSeconds);
            lblTimesIn[i].Text = table.StartTime == null ? "00:00:00" : table.StartTime.Value.ToString("hh:mm:ss tt");
            lblPrices[i].Text = table.Price + "$";
            lblTablesCase[i].Text = table.State.ToString();
            lblTimeCounters[i].Text = table.State == TableState.Free ? "00:00" : FormatTimeForDisplay(table.RemainingSeconds);

            lblTablesCase[i].BackColor =
                Tables[i].State == TableState.Running ? Color.LightGreen :
                Tables[i].State == TableState.Paused ? Color.Yellow :
                Tables[i].State == TableState.Finished ? Color.Orange : Color.Lime; 
        }

        private void UpdateButtons(byte i)
        {
            var table = Tables[i];

            btnStarts[i].Enabled = table.CanStart();
            btnPauses[i].Enabled = table.CanPause();
            btnStops[i].Enabled = table.CanStop();

            btnPauses[i].Text = table.State == TableState.Paused ? "Resume" : "Pause";
        }

        private void ShowOnlineTables()
        {
            lblOnlineTables.Text = Summary.OnlineTables.ToString();
        }

        private void ShowSelectedTablesNow()
        {
            lblSelectedTableNow.Text = Summary.SelectedTables.ToString();
        }

        private void ShowTotalCustomersToday()
        {
            lblTotalCustomersToday.Text = Summary.TotalCustomersToday.ToString();
        }

        private void ShowTotalIncomeToday()
        {
            lblTotalIncomeToday.Text = Summary.TotalIncomeToday.ToString() + "$";
        }

        private void GetChoice(byte index, out int seconds, out float duration, out float price)
        {
            seconds = 0;
            duration = 0;
            price = 0;

            switch(cmbChoises[index].SelectedIndex)
            {
                case 0: seconds = 900; duration = 15; price = 2; break;
                case 1: seconds = 1800; duration = 30; price = 5; break;
                case 2: seconds = 2700; duration = 45; price = 10; break;
                case 3: seconds = 3600; duration = 1; price = 15; break;
                case 4: seconds = 7200; duration = 2; price = 20; break;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            byte index = Convert.ToByte(((Button)sender).Tag);
            Table table = Tables[index];

            if (string.IsNullOrEmpty(tbPlayerNames[index].Text) ||
                cmbChoises[index].SelectedIndex == -1)
            {
                MessageError();
                return;
            }

            GetChoice(index, out int seconds, out float duration, out float price);
            table.Start(tbPlayerNames[index].Text, seconds, duration, price);

            Summary.TableStarted();

            btnStarts[index].Visible = false;
            btnPauses[index].Visible = true;

            UpdateTableUI(index);
            UpdateButtons(index);
            ShowSelectedTablesNow();
            ShowTotalCustomersToday();
            ShowTotalIncomeToday();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            byte index = Convert.ToByte(((Button)sender).Tag);
            Tables[index].TogglePause();
            UpdateTableUI(index);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            byte index = Convert.ToByte(((Button)sender).Tag);
            Table table = Tables[index];

            Summary.AddIncome(table.Price);
            Summary.TableStopped();

            Tables[index].Reset(); 

            tbPlayerNames[index].Clear();
            cmbChoises[index].SelectedIndex = -1; 

            lblPrices[index].Text = "0$";

            btnStarts[index].Visible = true;
            btnPauses[index].Visible = false;

            UpdateTableUI(index);
            UpdateButtons(index);

            ShowSelectedTablesNow();
            ShowTotalIncomeToday();
        }
    }
}
