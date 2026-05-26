using System;

namespace BilliardClub
{
    public class TableCompletedEventArgs : EventArgs
    {
        public float TotalPrice { get; }
        public int PlayedSeconds { get; }

        public TableCompletedEventArgs(float totalPrice, int playedSeconds)
        {
            TotalPrice = totalPrice;
            PlayedSeconds = playedSeconds;
        }
    }
}
