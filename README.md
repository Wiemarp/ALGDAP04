# ALGDAP04
Algoritmes &amp; Data

## Benchmarks

Run the post-picker, LRU-cache and ticket-queue benchmarks mode:

```powershell
dotnet run -c Release --project .\ALGDAP04.Benchmarks\ALGDAP04.Benchmarks.csproj -- --filter *RandomPickerBenchmarks* *LruCacheBenchmarks* *TicketQueueBenchmarks*
```