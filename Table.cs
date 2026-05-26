using System;

namespace BilliardClub
{
    public class Table
    {
        public string PlayerName { get; private set; }
        public int RemainingSeconds { get; private set; }
        public float Duration { get; private set; }
        public float Price { get; private set; }
        public TableState State { get; private set; } = TableState.Free;
        public DateTime? StartTime { get; private set; }
        public int PlayedSeconds { get; private set; }

        public Table()
        {
            Reset();
        }

        public void Start(string playerName, int seconds, float duration, float price)
        {
            if (State != TableState.Free)
                return;

            PlayerName = playerName;
            RemainingSeconds = seconds;
            Duration = duration;
            Price = price;
            StartTime = DateTime.Now;
            State = TableState.Running;
        }

        public void Stop()
        {
            if (State == TableState.Running || State == TableState.Paused)
                State = TableState.Finished;
        }

        public bool CanStart()
        {
            return State == TableState.Free;
        }

        public bool CanPause()
        {
            return State == TableState.Running || State == TableState.Paused;
        }

        public bool CanStop()
        {
            return
                State == TableState.Running ||
                State == TableState.Paused ||
                State == TableState.Finished;
        }

        public void TogglePause()
        {
            if (State == TableState.Running)
                State = TableState.Paused;
            else if (State == TableState.Paused)
                State = TableState.Running;
        }

        public void Tick()
        {
            if (State != TableState.Running)
                return;

            RemainingSeconds--;
            PlayedSeconds++;

            if (RemainingSeconds <= 0)
            {
                RemainingSeconds = 0;
                State = TableState.Finished;
            }
        }

        public void Reset()
        {
            PlayerName = "";
            RemainingSeconds = 0;
            Duration = 0;
            Price = 0;
            StartTime = null;
            State = TableState.Free;
            PlayedSeconds = 0;
        }
    }
}
