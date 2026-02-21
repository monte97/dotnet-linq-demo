using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using LinqDeepDive.Domain;
using LinqDeepDive.Domain.Models;

namespace LinqDeepDive.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class ListVsHashSetBenchmark
{
    [Params(50, 200, 500)]
    public int VehicleCount { get; set; }

    private FleetData _data = null!;
    private List<string> _restrictedList = null!;
    private HashSet<string> _restrictedSet = null!;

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

        _restrictedList = _data.Zones
            .Where(z => z.IsRestricted)
            .Select(z => z.Id)
            .ToList();

        _restrictedSet = _restrictedList.ToHashSet();
    }

    [Benchmark(Baseline = true)]
    public List<Vehicle> ListContains()
    {
        return _data.Vehicles
            .Where(v => _restrictedList.Contains(v.CurrentZoneId))
            .ToList();
    }

    [Benchmark]
    public List<Vehicle> HashSetContains()
    {
        return _data.Vehicles
            .Where(v => _restrictedSet.Contains(v.CurrentZoneId))
            .ToList();
    }
}
