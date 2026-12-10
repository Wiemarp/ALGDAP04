namespace ALGDAP04.ServiceDesk;

public sealed class TicketQueue
{
    private readonly PriorityQueue<Ticket, TicketOrder> _queue = new(TicketOrderComparer.Instance);
    private long _sequence;

    public TicketQueue()
    {
    }

    public TicketQueue(IEnumerable<Ticket> tickets)
    {
        ArgumentNullException.ThrowIfNull(tickets);

        foreach (var ticket in tickets)
        {
            Enqueue(ticket);
        }
    }

    public int Count => _queue.Count;

    public void Enqueue(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        _queue.Enqueue(ticket, new TicketOrder(ticket, _sequence++));
    }

    public Ticket Peek() => _queue.Peek();

    public Ticket Dequeue() => _queue.Dequeue();

    public bool TryDequeue([System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out Ticket ticket) =>
        _queue.TryDequeue(out ticket, out _);

    public static int Compare(Ticket x, Ticket y)
    {
        var result = y.IsFromCeo.CompareTo(x.IsFromCeo);
        if (result != 0)
        {
            return result;
        }

        if (!x.IsFromCeo)
        {
            result = x.IsHighRiskLowPriority.CompareTo(y.IsHighRiskLowPriority);
            if (result != 0)
            {
                return result;
            }
        }

        // Compare enums as int: Enum.CompareTo boxes and allocates on every comparison.
        result = ((int)y.Priority).CompareTo((int)x.Priority);
        return result != 0 ? result : ((int)x.Risk).CompareTo((int)y.Risk);
    }

    // PriorityQueue is not stable, so the insertion sequence is part of the priority.
    private readonly record struct TicketOrder(Ticket Ticket, long Sequence);

    private sealed class TicketOrderComparer : IComparer<TicketOrder>
    {
        public static readonly TicketOrderComparer Instance = new();

        public int Compare(TicketOrder x, TicketOrder y)
        {
            var result = TicketQueue.Compare(x.Ticket, y.Ticket);
            return result != 0 ? result : x.Sequence.CompareTo(y.Sequence);
        }
    }
}
