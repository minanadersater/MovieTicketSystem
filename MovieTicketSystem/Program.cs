using MovieTicketSystem.Models;
using MovieTicketSystem.Services;

namespace MovieTicketSystem
{
    /*
        Part 01 : Theoretical Questions

        Q1 : Identify the type of relationship in each scenario below (Inheritance, Association, Aggregation, Composition, or Dependency):

        a) A University has Departments. If the university is closed, the departments no longer exist.

        Composition

        b) A Driver uses a Car. The driver does not own the car.

        Association

        c) A Dog is an Animal.
        Inheritance

        d) A Team has Players. If the team is deleted, the players still exist.
        Aggregation

        e) A method receives a Logger as a parameter and calls it inside the method only.
        Dependency


        Q2 : Answer the following questions about access modifiers and sealed:

        a) A parent class has a protected field. Can a child class in a different assembly access it? What about through an object instance from outside?

        child class can access it even in a different assembly (through inheritance)

        b) What is the difference between protected internal and private protected?

        protected internal: same assembly or derived classes

        private protected: derived classes only within the same assembly


        c) What does the sealed keyword do when applied to a class? What about when applied to a method?

        sealed class: cannot be inherited

        sealed method: cannot be overridden in derived classes

        d) Can you create an object from a sealed class using new? Why or why not?

        Yes, you can create an object from a sealed class using new because sealed only prevents inheritance, not object creation

        */

    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema("Cairo Cinema");

            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception", 120, "A-5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());

            cinema.CloseCinema();
        }
    }
}
