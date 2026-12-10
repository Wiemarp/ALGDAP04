using System;
using System.Collections.Generic;
using ALGDAP04.ServiceDesk;
using BenchmarkDotNet.Attributes;

namespace ALGDAP04.Benchmarks;

[MemoryDiagnoser]
[ShortRunJob]
public class TicketQueueBenchmarks
{
    private Ticket[] _tickets;

    public enum InputOrder
    {
        Random,
        // Best case: tickets arrive in the order they will be handled.
        Sorted,
        // Worst case: every ticket is more urgent than the ones before it.
        Reversed,
    }

    [Params(100, 1000, 10000)]
    public int Count { get; set; }

    [Params(InputOrder.Random, InputOrder.Sorted, InputOrder.Reversed)]
    public InputOrder Order { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        _tickets = new Ticket[Count];
        for (var i = 0; i < Count; i++)
        {
            var author = random.Next(20) == 0 ? Ticket.Ceo : "Employee";
            _tickets[i] = new Ticket(
                i.ToString(),
                author,
                "Example ticket",
                (TicketPriority)random.Next(3),
                (TicketRisk)random.Next(3));
        }

        if (Order != InputOrder.Random)
        {
            // Array.Sort is not stable; the index keeps equal tickets in their original order.
            var indexes = new Dictionary<Ticket, int>(ReferenceEqualityComparer.Instance);
            for (var i = 0; i < _tickets.Length; i++)
            {
                indexes[_tickets[i]] = i;
            }

            Array.Sort(_tickets, (x, y) =>
            {
                var result = TicketQueue.Compare(x, y);
                return result != 0 ? result : indexes[x].CompareTo(indexes[y]);
            });

            if (Order == InputOrder.Reversed)
            {
                Array.Reverse(_tickets);
            }
        }

        if (!PriorityQueueEnqueueDequeue().Equals(SortedListEnqueueDequeue()))
        {
            throw new InvalidOperationException("Both queues must handle the tickets in the same order.");
        }
    }

    [Benchmark(Baseline = true)]
    public Ticket PriorityQueueEnqueueDequeue()
    {
        var queue = new TicketQueue();
        foreach (var ticket in _tickets)
        {
            queue.Enqueue(ticket);
        }

        Ticket last = null;
        while (queue.TryDequeue(out var ticket))
        {
            last = ticket;
        }

        return last;
    }

    // Keeps a list sorted on insert (O(n) per insert) and dequeues from the front.
    [Benchmark]
    public Ticket SortedListEnqueueDequeue()
    {
        var list = new List<Ticket>();
        foreach (var ticket in _tickets)
        {
            var index = list.Count;
            while (index > 0 && TicketQueue.Compare(list[index - 1], ticket) > 0)
            {
                index--;
            }

            list.Insert(index, ticket);
        }

        Ticket last = null;
        while (list.Count > 0)
        {
            last = list[0];
            list.RemoveAt(0);
        }

        return last;
    }
}
