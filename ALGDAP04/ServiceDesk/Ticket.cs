namespace ALGDAP04.ServiceDesk;

public enum TicketPriority
{
    Low,
    Medium,
    High,
}

public enum TicketRisk
{
    Low,
    Medium,
    High,
}

public sealed record Ticket(string Id, string Author, string Description, TicketPriority Priority, TicketRisk Risk)
{
    public const string Ceo = "Wiemar";

    public bool IsFromCeo => string.Equals(Author, Ceo, StringComparison.OrdinalIgnoreCase);

    public bool IsHighRiskLowPriority => Risk == TicketRisk.High && Priority == TicketPriority.Low;
}
