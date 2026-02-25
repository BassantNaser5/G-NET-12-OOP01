using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
	public class Ticket
	{
		public String MovieName;
		public TicketType Type;
		public Seat Seat;
		private double Price;

		public Ticket (String movieName , TicketType type ,Seat seat ,double price)
		{
			MovieName = movieName;
				Type = type;
				Seat = seat;
				Price = price;
		}
		public Ticket(String movieName) : this(movieName, 0, new Seat('A', 1), 50)
		{

		}

	    public double CalcTotal(double taxPercent)
        {
            double taxAmount = Price * (taxPercent / 100);
            double total = Price + taxAmount;
            return total;
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0; // consumed
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine("----- Ticket Info -----");
            Console.WriteLine($"Movie Name : {MovieName}");
            Console.WriteLine($"Type       : {Type}");
            Console.WriteLine($"Seat       : {Seat}");
            Console.WriteLine($"Price      : {Price}");
            Console.WriteLine("------------------------");
        }

        public double GetPrice()
        {
            return Price;
        }


    }
}
