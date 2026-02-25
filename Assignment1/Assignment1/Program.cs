namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region part1
            #region Q1
            //// class is reference type and struct is value type
            ////struct have a copy of the data and class have a reference to the data
            //// struct is faster than class because it is stored in stack and class is stored in heap

            //Class1 c1 = new Class1();
            //c1.name = "John";
            //Console.WriteLine(c1.name);
            //Class1 c2 = c1;
            //c2.name = "Smith";
            //Console.WriteLine(c1.name); // Output: Smith because c1 and c2 reference the same object in memory

            //Struct1 s1 = new Struct1();
            //s1.name = "Doe";
            //Console.WriteLine(s1.name);
            //Struct1 s2 = s1;
            //s2.name = "Jane";
            //Console.WriteLine(s1.name); // Output: Doe because s1 and s2 are different objects in memory
            #endregion
            #region Q2
            //public access modifier allows the class to be accessed from other classes and assemblies ,we can access the class from anywhere in the code
            //Class1 c1 = new Class1();
            //c1.name = "John";
            //private access modifier allows the class to be accessed only within the same class , we can access the class only within the same class
            //c1.num = 10; // Error: 'Class1.num' is inaccessible 
            #endregion
            #region Q3
            //describtion of create class library in visual studio:
            /*
             1. Open Visual Studio and create a new project.
                2. Select "Class Library" from the list of project templates and click "Next."
                3. Name your project and click "Create."
                4. In the Solution Explorer, right-click on the project and select "Add" , "Class" to add a new class to the library.
                5. Write your code in the class file and build the project to create the class library.
             */

            #endregion
            #region Q4
            //class library is a collection of classes and methods that can be used by other applications , it is a reusable code that can be used in multiple projects and making the code more organized 
            #endregion
            #endregion
            #region part2
            //Console.Write("Enter movie name:");
            //String movieName = Console.ReadLine();

            //Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            //int tecketype = int.Parse(Console.ReadLine());
            //TicketType type = (TicketType)tecketype;

            //Console.Write("Enter Seat Row (A, B, C...): ");
            //char row = char.Parse(Console.ReadLine());

            //Console.Write("Enter Seat Number: ");
            //int number = int.Parse(Console.ReadLine());

            //Seat seat = new Seat(row, number);

            //Console.Write("Enter Price: ");
            //double price = double.Parse(Console.ReadLine());

            //Ticket ticket = new Ticket(movieName, type, seat, price);
            //ticket.PrintTicket();

            //double totalBefore = ticket.CalcTotal(14);
            //Console.WriteLine($"Total (14% tax) : {totalBefore:F2}");

            //Console.Write("Enter discount amount:");
            //double discountAmount = double.Parse(Console.ReadLine());
            //ticket.ApplyDiscount(ref discountAmount);

            //Console.WriteLine("--After Discount--");

            //ticket.PrintTicket();
            //double totalAfter = ticket.CalcTotal(14);
            //Console.WriteLine($"Total (14% tax) : {totalAfter:F2}");


            ////Ticket ticket2 = new Ticket(movieName);

            #endregion
            Console.ReadLine();
        }
    }
}
