using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using LinqDeepDive.Domain;
using LinqDeepDive.Domain.Models;

namespace LinqDeepDive.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class AllocationsVsForeachBenchmark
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
    public List<Delivery> IntermediateToList()
    {
        return _data.Deliveries
            .Where(d => d.WeightKg > 100)
            .ToList()
            .Where(d => d.Status == DeliveryStatus.Pending)
            .ToList()
            .OrderByDescending(d => d.WeightKg)
            .ToList();
    }

    [Benchmark]
    public List<Delivery> LazyPipeline()
    {
        return _data.Deliveries
            .Where(d => d.WeightKg > 100)
            .Where(d => d.Status == DeliveryStatus.Pending)
            .OrderByDescending(d => d.WeightKg)
            .ToList();
    }

    [Benchmark]
    public bool CountGreaterZero()
    {
        return _data.Deliveries
            .Where(d => d.Requirements.Any(r => r.Type == "HazMat"))
            .Count() > 0;
    }

    [Benchmark]
    public bool AnyEarlyExit()
    {
        return _data.Deliveries
            .Any(d => d.Requirements.Any(r => r.Type == "HazMat"));
    }

    [Benchmark]
    public Delivery OrderByFirst()
    {
        return _data.Deliveries
            .Where(d => d.Status == DeliveryStatus.Pending)
            .OrderByDescending(d => d.WeightKg)
            .First();
    }

    [Benchmark]
    public Delivery MaxByLinear()
    {
        return _data.Deliveries
            .Where(d => d.Status == DeliveryStatus.Pending)
            .MaxBy(d => d.WeightKg)!;
    }
}
