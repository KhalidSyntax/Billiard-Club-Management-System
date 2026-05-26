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
        private ClubSummary Summary;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Summary = new ClubSummary(9);

            CreateTables();
            ShowOnlineTables();
        }

        private void CreateTables()
        {
            for (int i = 1; i <= 11; i++)
            {
                BilliardTableControl tableControl =
                    new BilliardTableControl();

                tableControl.TableTitle = $"Table {i}";
                tableControl.TableStarted += HandleTableStarted;
                tableControl.TableCompleted += HandleTableCompleted;

                flowLayoutPanelTables.Controls.Add(tableControl);
            }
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

        private void HandleTableStarted(object sender, EventArgs e)
        {
            Summary.TableStarted();

            ShowSelectedTablesNow();
            ShowTotalCustomersToday();
        }

        private void HandleTableCompleted(object sender, TableCompletedEventArgs e)
        {
            Summary.AddIncome(e.TotalPrice);
            Summary.TableStopped();

            ShowSelectedTablesNow();
            ShowTotalIncomeToday();
        }
    }
}
