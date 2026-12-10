using System;
using System.Collections.Generic;
using ALGDAP04.Collections;
using ALGDAP04.SocialMedia;
using BenchmarkDotNet.Attributes;

namespace ALGDAP04.Benchmarks;

[MemoryDiagnoser]
public class RandomPickerBenchmarks
{
    private RandomPicker<Post> _listPicker;
    private LinkedList<Post> _linkedPosts;
    private Random _linkedRandom;

    [Params(100, 1000, 10000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _listPicker = new RandomPicker<Post>(new Random(42));
        _linkedPosts = new LinkedList<Post>();
        _linkedRandom = new Random(42);

        for (var i = 0; i < Count; i++)
        {
            var post = new Post(i, "Author", "Example post");
            _listPicker.Add(post);
            _linkedPosts.AddLast(post);
        }

        for (var i = 0; i < 100; i++)
        {
            if (ListPick() != LinkedListPick())
            {
                throw new InvalidOperationException("The pickers must select the same post.");
            }
        }
    }

    [Benchmark(Baseline = true)]
    public Post ListPick() => _listPicker.Pick();

    [Benchmark]
    public Post LinkedListPick()
    {
        var index = _linkedRandom.Next(_linkedPosts.Count);
        var node = _linkedPosts.First;
        for (var i = 0; i < index; i++)
        {
            node = node.Next;
        }

        return node.Value;
    }
}
