using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace R_Movie_Ticket_Booking_System
{
    public enum TicketType
    {
        Regular,
        VIP,
        Premium
    }
    public struct SeatLocation
    {
        public int Row;
        public int SeatNumber;

        public SeatLocation(int row, int seat)
        {
            Row = row;
            SeatNumber = seat;
        }

        public override string ToString()
        {
            return $"Row: {Row}, Seat: {SeatNumber}";
        }
    }

    public class Ticket
    {
        private string movieName;
        private double price;

        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }

        private static int ticketCounter = 0;

        public int TicketId { get; private set; }

        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    movieName = value;
            }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get { return price * 1.14; }
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;

            ticketCounter++;
            TicketId = ticketCounter;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }
}
