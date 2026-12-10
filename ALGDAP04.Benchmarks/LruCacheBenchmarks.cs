using System;
using System.Collections.Generic;
using ALGDAP04.Collections;
using ALGDAP04.SocialMedia;
using BenchmarkDotNet.Attributes;

namespace ALGDAP04.Benchmarks;

public enum AccessPattern
{
    MostRecent,
    Oldest
}

[MemoryDiagnoser]
public class LruCacheBenchmarks
{
    private LruCache<int, Post> _linkedCache;
    private List<Post> _listCache;
    private int _nextKey;

    [Params(100, 1000, 10000)]
    public int Count { get; set; }

    [Params(AccessPattern.MostRecent, AccessPattern.Oldest)]
    public AccessPattern Pattern { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        InitializeCaches();
        for (var i = 0; i < Math.Min(Count * 2, 200); i++)
        {
            var nextKey = _nextKey;
            var linkedPost = LinkedCacheHit();
            _nextKey = nextKey;
            if (linkedPost != ListCacheHit())
            {
                throw new InvalidOperationException("The caches must return the same post.");
            }
        }

        InitializeCaches();
    }

    private void InitializeCaches()
    {
        _linkedCache = new LruCache<int, Post>(Count);
        _listCache = new List<Post>(Count);
        _nextKey = 0;

        for (var i = 0; i < Count; i++)
        {
            var post = new Post(i, "Author", "Example post");
            _linkedCache.Put(i, post);
            _listCache.Insert(0, post);
        }
    }

    [Benchmark(Baseline = true)]
    public Post LinkedCacheHit()
    {
        var key = NextKey();
        if (!_linkedCache.TryGet(key, out var post))
        {
            throw new InvalidOperationException("Expected a cached post.");
        }

        return post;
    }

    [Benchmark]
    public Post ListCacheHit()
    {
        var key = NextKey();
        for (var i = 0; i < _listCache.Count; i++)
        {
            if (_listCache[i].Id != key)
            {
                continue;
            }

            var post = _listCache[i];
            if (i != 0)
            {
                _listCache.RemoveAt(i);
                _listCache.Insert(0, post);
            }

            return post;
        }

        throw new InvalidOperationException("Expected a cached post.");
    }

    private int NextKey()
    {
        if (Pattern == AccessPattern.MostRecent)
        {
            return Count - 1;
        }

        var key = _nextKey;
        _nextKey = (_nextKey + 1) % Count;
        return key;
    }
}
