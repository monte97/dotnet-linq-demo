using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using LinqDeepDive.Domain;
using LinqDeepDive.Domain.Models;

namespace LinqDeepDive.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class AsParallelBenchmark
{
    [Params(200, 500)]
    public int VehicleCount { get; set; }

    private FleetData _data = null!;

    [GlobalSetup]
    public void Setup()
    {
        var size = VehicleCount switch
        {
            200 => FleetSize.Medium,
            _   => FleetSize.Large
        };
        _data = DataGenerator.Generate(size);
    }

    [Benchmark(Baseline = true)]
    public List<(int VehicleId, int DeliveryId)> SequentialNesting()
    {
        var pendingByZone = _data.Deliveries
            .Where(d => d.Status == DeliveryStatus.Pending)
            .ToLookup(d => d.DestinationZoneId);

        var restrictionsByZoneType = _data.Restrictions
            .ToLookup(r => (r.ZoneId, r.VehicleType));

        return _data.Vehicles
            .Where(v => v.IsAvailable)
            .SelectMany(v =>
            {
                var zoneDeliveries = pendingByZone[v.CurrentZoneId];
                var zoneRestrictions = restrictionsByZoneType[(v.CurrentZoneId, v.Type)];

                return zoneDeliveries
                    .Where(d => !zoneRestrictions.Any(r => r.BlockedSlot.Overlaps(d.PreferredSlot)))
                    .Select(d => (VehicleId: v.Id, DeliveryId: d.Id));
            })
            .ToList();
    }

    [Benchmark]
    public List<(int VehicleId, int DeliveryId)> ParallelNesting()
    {
        var pendingByZone = _data.Deliveries
            .Where(d => d.Status == DeliveryStatus.Pending)
            .ToLookup(d => d.DestinationZoneId);

        var restrictionsByZoneType = _data.Restrictions
            .ToLookup(r => (r.ZoneId, r.VehicleType));

        return _data.Vehicles
            .Where(v => v.IsAvailable)
            .AsParallel()
            .SelectMany(v =>
            {
                var zoneDeliveries = pendingByZone[v.CurrentZoneId];
                var zoneRestrictions = restrictionsByZoneType[(v.CurrentZoneId, v.Type)];

                return zoneDeliveries
                    .Where(d => !zoneRestrictions.Any(r => r.BlockedSlot.Overlaps(d.PreferredSlot)))
                    .Select(d => (VehicleId: v.Id, DeliveryId: d.Id));
            })
            .ToList();
    }
}
