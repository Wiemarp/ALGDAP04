namespace ALGDAP04.Practice.ServicedeskQueue
{
    internal class ServiceDesk
    {
        private readonly List<Ticket> _tickets;

        public ServiceDesk()
        {
            _tickets = CreateTickets();
        }

        private static List<Ticket> CreateTickets()
        {
            return
            [
                new Ticket { TicketId = "A", ActionDescription = "Fix printer network issue", Priority = 3 },
                new Ticket { TicketId = "B", ActionDescription = "User 123 cannot login", Priority = 2 },
                new Ticket { TicketId = "C", ActionDescription = "Entire system down", Priority = 1 },
            ];
        }
    }
}
