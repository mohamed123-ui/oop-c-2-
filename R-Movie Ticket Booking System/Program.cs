using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace R_Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for ticket {i + 1}");

                Console.Write("Movie Name: ");
                string movie = Console.ReadLine();

                Console.Write("Ticket Type (0=Regular,1=VIP,2=Premium): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row: ");
                int row = int.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int seatNum = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                SeatLocation seat = new SeatLocation(row, seatNum);

                Ticket t = new Ticket(movie, type, seat, price);

                cinema.AddTicket(t);
            }

            Console.WriteLine("\n--- Tickets ---");

            for (int i = 0; i < 3; i++)
            {
                var t = cinema[i];

                if (t != null)
                {
                    Console.WriteLine($"ID: {t.TicketId}");
                    Console.WriteLine($"Movie: {t.MovieName}");
                    Console.WriteLine($"Type: {t.Type}");
                    Console.WriteLine($"Seat: {t.Seat}");
                    Console.WriteLine($"Price: {t.Price}");
                    Console.WriteLine($"Price After Tax: {t.PriceAfterTax}");
                    Console.WriteLine();
                }
            }

            Console.Write("Enter movie name to search: ");
            string search = Console.ReadLine();

            var found = cinema.GetMovieByName(search);

            if (found != null)
                Console.WriteLine($"Found Ticket ID: {found.TicketId}");
            else
                Console.WriteLine("Movie not found");

            Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine(BookingHelper.GenerateBookingReference());
            Console.WriteLine(BookingHelper.GenerateBookingReference());

            double discount = BookingHelper.CalcGroupDiscount(5, 80);

            Console.WriteLine($"Group price for 5 tickets: {discount}");
    }
    }
}
