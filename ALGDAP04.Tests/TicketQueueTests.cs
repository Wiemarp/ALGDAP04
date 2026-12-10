using ALGDAP04.ServiceDesk;

namespace ALGDAP04.Tests;

public class TicketQueueTests
{
    [Fact]
    public void CeoTicketGoesInFrontOfEverything()
    {
        var urgent = Create("A", "Alice", TicketPriority.High, TicketRisk.Low);
        var ceo = Create("B", "Wiemar", TicketPriority.Low, TicketRisk.High);
        var queue = new TicketQueue(new[] { urgent, ceo });

        Assert.Equal(ceo, queue.Dequeue());
        Assert.Equal(urgent, queue.Dequeue());
    }

    [Fact]
    public void CeoIsRecognisedCaseInsensitively()
    {
        var queue = new TicketQueue(new[]
        {
            Create("A", "Alice", TicketPriority.High, TicketRisk.Low),
            Create("B", "wiemar", TicketPriority.Low, TicketRisk.Low),
        });

        Assert.Equal("B", queue.Dequeue().Id);
    }

    [Fact]
    public void HighRiskLowPriorityGoesLast()
    {
        var risky = Create("A", "Alice", TicketPriority.Low, TicketRisk.High);
        var lowLow = Create("B", "Bob", TicketPriority.Low, TicketRisk.Low);
        var mediumHigh = Create("C", "Carol", TicketPriority.Medium, TicketRisk.High);
        var queue = new TicketQueue(new[] { risky, lowLow, mediumHigh });

        Assert.Equal(new[] { "C", "B", "A" }, DrainIds(queue));
    }

    [Fact]
    public void HigherPriorityThenLowerRiskGoesFirst()
    {
        var queue = new TicketQueue(new[]
        {
            Create("A", "Alice", TicketPriority.Medium, TicketRisk.High),
            Create("B", "Bob", TicketPriority.High, TicketRisk.High),
            Create("C", "Carol", TicketPriority.Medium, TicketRisk.Low),
            Create("D", "Dave", TicketPriority.High, TicketRisk.Medium),
        });

        Assert.Equal(new[] { "D", "B", "C", "A" }, DrainIds(queue));
    }

    [Fact]
    public void EqualTicketsAreHandledInTheOrderTheyWereAdded()
    {
        var queue = new TicketQueue();
        for (var i = 0; i < 20; i++)
        {
            queue.Enqueue(Create(i.ToString(), "Alice", TicketPriority.Medium, TicketRisk.Medium));
        }

        Assert.Equal(Enumerable.Range(0, 20).Select(i => i.ToString()), DrainIds(queue));
    }

    [Fact]
    public void CeoTicketsAreOrderedByTheOtherCriteria()
    {
        var queue = new TicketQueue(new[]
        {
            Create("A", "Wiemar", TicketPriority.Low, TicketRisk.Low),
            Create("B", "Alice", TicketPriority.High, TicketRisk.Low),
            Create("C", "Wiemar", TicketPriority.High, TicketRisk.High),
            Create("D", "Wiemar", TicketPriority.High, TicketRisk.Low),
            Create("E", "Wiemar", TicketPriority.Low, TicketRisk.Low),
        });

        Assert.Equal(new[] { "D", "C", "A", "E", "B" }, DrainIds(queue));
    }

    [Fact]
    public void DequeueFromAnEmptyQueueThrows()
    {
        var queue = new TicketQueue();

        Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
        Assert.False(queue.TryDequeue(out _));
    }

    private static Ticket Create(string id, string author, TicketPriority priority, TicketRisk risk) =>
        new(id, author, $"Ticket {id}", priority, risk);

    private static List<string> DrainIds(TicketQueue queue)
    {
        var ids = new List<string>();
        while (queue.TryDequeue(out var ticket))
        {
            ids.Add(ticket.Id);
        }

        return ids;
    }
}
