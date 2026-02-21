using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using LinqDeepDive.Domain;
using LinqDeepDive.Domain.Models;

namespace LinqDeepDive.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class ScanVsGroupByBenchmark
{
    [Params(50, 200, 500)]
    public int VehicleCount { get; set; }

    private FleetData _data = null!;

    [GlobalSetup]
    public void Setup()
    {
        var size = VehicleCount switch
        {
            50  => FleetSize.Small,
            200 => FleetSize.Medium,
            _   => FleetSize.Large
        };
        _data = DataGenerator.Generate(size);
    }

    [Benchmark(Baseline = true)]
    public List<(string Zone, int Count)> RepeatedScan()
    {
        return _data.Zones.Select(z => (
            Zone: z.Name,
            Count: _data.Deliveries
                .Count(d => d.DestinationZoneId == z.Id && d.Status == DeliveryStatus.Pending)
        )).ToList();
    }

    [Benchmark]
    public List<(string Zone, int Count)> GroupByDictionary()
    {
        var pendingByZone = _data.Deliveries
            .Where(d => d.Status == DeliveryStatus.Pending)
            .GroupBy(d => d.DestinationZoneId)
            .ToDictionary(g => g.Key, g => g.Count());

        return _data.Zones.Select(z => (
            Zone: z.Name,
            Count: pendingByZone.GetValueOrDefault(z.Id, 0)
        )).ToList();
    }
}
