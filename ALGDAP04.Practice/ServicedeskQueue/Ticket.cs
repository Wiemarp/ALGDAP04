namespace ALGDAP04.Practice.ServicedeskQueue
{
    public record Ticket
    {
        public required string TicketId { get; set; }
        public required string ActionDescription { get; set; }
        public required int Priority { get; set; }
    }
}
