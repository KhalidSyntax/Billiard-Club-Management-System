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
    public partial class BilliardTableControl : UserControl
    {
        private Table _table = new Table();
        private string _tableTitle = "Table";

        public event EventHandler<TableCompletedEventArgs> TableCompleted;
        public event EventHandler TableStarted;

        public BilliardTableControl()
        {
            InitializeComponent();
            UpdateUI();
            UpdateButtons();
            btnPause.Visible = false;
        }

        [Category("Pool Config")]
        [Description("Table title.")]
        public string TableTitle
        {
            get { return _tableTitle; }
            set
            {
                _tableTitle = value;
                lblTableTitle.Text = value;
                Invalidate();
            }
        }

        private void UpdateUI()
        {
            lblDurationOfTime.Text =
              FormatTimeForDisplay(_table.PlayedSeconds);

            lblTimeIn.Text =
                _table.StartTime == null
                ? "00:00:00"
                : _table.StartTime.Value.ToString("hh:mm:ss tt");

            lblPrice.Text = _table.Price + "$";
            lblModeTable.Text = _table.State.ToString();

            lblTimeCounter.Text = _table.State == TableState.Free
                ? "00:00"
                : FormatTimeForDisplay(_table.RemainingSeconds);

            lblModeTable.BackColor =
                _table.State == TableState.Running ? Color.LightGreen :
                _table.State == TableState.Paused ? Color.Yellow :
                _table.State == TableState.Finished ? Color.Orange :
                Color.Lime;
        }

        private void UpdateButtons()
        {
            btnStart.Enabled = _table.CanStart();
            btnPause.Enabled = _table.CanPause();
            btnStop.Enabled = _table.CanStop();

            btnPause.Text = _table.State == TableState.Paused
                ? "Resume"
                : "Pause";
        }

        private void GetChoice(out int seconds, out float duration, out float price)
        {
            seconds = 0;
            duration = 0;
            price = 0;

            switch(cmbChoise.SelectedIndex)
            {
                case 0:
                    seconds = 900;
                    duration = 15;
                    price = 2;
                    break;

                case 1:
                    seconds = 1800;
                    duration = 30;
                    price = 5;
                    break;

                case 2:
                    seconds = 2700;
                    duration = 45;
                    price = 10;
                    break;

                case 3:
                    seconds = 3600;
                    duration = 1;
                    price = 15;
                    break;

                case 4:
                    seconds = 7200;
                    duration = 2;
                    price = 20;
                    break;
            }
        }

        private string FormatTimeForDisplay(float totalSeconds)
        {
            int hour = (int)totalSeconds / 3600;
            int minutes = (int)(totalSeconds % 3600) / 60;
            int seconds = (int)totalSeconds % 60;

            if (hour > 0)
                return $"{hour:D2}:{minutes:D2}:{seconds:D2}";

            return $"{minutes:D2}:{seconds:D2}";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _table.Tick();
            UpdateUI();
            UpdateButtons();

            if (_table.State == TableState.Finished)
            {
                timer1.Stop();

                RaiseTableCompleted();

                btnPause.Visible = false;
                btnStart.Visible = true;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if(String.IsNullOrEmpty(tbPlayerName.Text) || cmbChoise.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            GetChoice(out int seconds, out float duration, out float price);

            _table.Start(tbPlayerName.Text, seconds, duration, price);
            RaiseTableStarted();
            timer1.Start();

            btnStart.Visible = false;
            btnPause.Visible = true;

            UpdateUI();
            UpdateButtons();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _table.TogglePause();
            UpdateUI();
            UpdateButtons();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            RaiseTableCompleted();

            _table.Reset();
            tbPlayerName.Clear();
            cmbChoise.SelectedIndex = -1;
            lblPrice.Text = "0$";

            btnStart.Visible = true;
            btnPause.Visible = false;

            UpdateUI();
            UpdateButtons();
        }

        protected virtual void RaiseTableCompleted()
        {
            TableCompleted?.Invoke(
                this,
                new TableCompletedEventArgs(_table.Price, _table.PlayedSeconds)); ;
        }

        protected virtual void RaiseTableStarted()
        {
            TableStarted?.Invoke(this, EventArgs.Empty);
        }
    }
}
