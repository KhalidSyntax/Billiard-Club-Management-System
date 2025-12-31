

using System;
using System.Diagnostics;

namespace BilliardClub
{
    public class ClubSummary
    {
        public int OnlineTables { get; private set; }
        public int SelectedTables { get; private set; }
        public int TotalCustomersToday { get; private set; }
        public float TotalIncomeToday { get; private set; }

        public ClubSummary(int onlineTables)
        {
            OnlineTables = onlineTables;
        }

        public void TableStarted()
        {
            SelectedTables++;
            TotalCustomersToday++;
        }

        public void AddIncome(float amount)
        {
            TotalIncomeToday += amount;
        }

        public void TableStopped()
        {
            if (SelectedTables > 0)
                SelectedTables--;
        }
    }
}
