using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Dashboard.Dtos;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Dashboard.Queries.GetWorkOrderStats;

public class GetWorkOrderStatsQueryHandler(IAppDbContext context) :
    IRequestHandler<GetWorkOrderStatsQuery, Result<TodayWorkOrderStatsDto>>
{
    public async Task<Result<TodayWorkOrderStatsDto>> Handle(GetWorkOrderStatsQuery request, CancellationToken cancellationToken)
    {
        var start = request.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = request.Date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var result = await context.WorkOrders
            .Where(w => w.StartAtUtc >= start && w.StartAtUtc < end)
            .GroupBy(w => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Scheduled = g.Count(w => w.State == WorkOrderState.Scheduled),
                InProgress = g.Count(w => w.State == WorkOrderState.InProgress),
                Completed = g.Count(w => w.State == WorkOrderState.Completed),
                Cancelled = g.Count(w => w.State == WorkOrderState.Cancelled),
                TotalRevenue = g.Sum(w => w.Invoice != null ? w.Invoice!.Total : 0m),
                UniqueVehicles = g.Select(w => w.VehicleId).Distinct().Count(),
                UniqueCustomers = g.Select(w => w.Vehicle!.CustomerId).Distinct().Count(),
                TotalPartsCost = g.Where(w => w.Invoice != null)
                                .SelectMany(w => w.RepairTasks)
                                .SelectMany(rt => rt.Parts)
                                .Sum(p => (decimal?)p.Cost) ?? 0m,
                TotalLaborCost = g.Where(w => w.Invoice != null)
                                .SelectMany(w => w.RepairTasks)
                                .Sum(rt => (decimal?)rt.LaborCost) ?? 0m
            })
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);

        if (result is null || result.Total == 0)
        {
            return new TodayWorkOrderStatsDto
            {
                Date = request.Date, Total = 0, Scheduled = 0, InProgress = 0,
                Completed = 0, Cancelled = 0, TotalRevenue = 0, TotalPartsCost = 0,
                TotalLaborCost = 0, UniqueVehicles = 0, UniqueCustomers = 0
            };
        }

        var netProfit = result.TotalRevenue - result.TotalPartsCost - result.TotalLaborCost;

        return new TodayWorkOrderStatsDto
        {
            Date = request.Date,
            Total = result.Total,
            Scheduled = result.Scheduled,
            InProgress = result.InProgress,
            Completed = result.Completed,
            Cancelled = result.Cancelled,
            TotalRevenue = result.TotalRevenue,
            TotalPartsCost = result.TotalPartsCost,
            TotalLaborCost = result.TotalLaborCost,
            UniqueVehicles = result.UniqueVehicles,
            UniqueCustomers = result.UniqueCustomers,
            NetProfit = netProfit,
            ProfitMargin = result.TotalRevenue > 0 ? (netProfit / result.TotalRevenue) * 100 : 0,
            CompletionRate = (decimal)result.Completed / result.Total * 100,
            AverageRevenuePerOrder = result.TotalRevenue / result.Total,
            OrdersPerVehicle = result.UniqueVehicles > 0 ? (decimal)result.Total / result.UniqueVehicles : 0,
            PartsCostRatio = result.TotalRevenue > 0 ? (result.TotalPartsCost / result.TotalRevenue) * 100 : 0,
            LaborCostRatio = result.TotalRevenue > 0 ? (result.TotalLaborCost / result.TotalRevenue) * 100 : 0,
            CancellationRate = (decimal)result.Cancelled / result.Total * 100
        };
    }
}