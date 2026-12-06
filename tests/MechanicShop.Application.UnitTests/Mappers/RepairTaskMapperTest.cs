using MechanicShop.Tests.Common.RepaireTasks;
using MechanicShop.Application.Features.RepairTasks.Mappers;


namespace MechanicShop.Application.UnitTests.Mappers;

public class RepairTaskMapperTest
{
    public void ToDto_ShouldMapCorrectly()
    {
        var id = Guid.NewGuid();
        var part = PartFactory.CreatePart(cost: 100, quantity: 2).Value;
        decimal laborCost = 150m;
        var result = RepairTaskFactory.CreateRepairTask(
            laborCost: laborCost,
            parts: [part]);


        Assert.True(result.IsSuccess);

        var repairTask = result.Value;
        var dto = repairTask.ToDto();
        Assert.Equal(id, dto.RepairTaskId);
        Assert.Equal(laborCost, dto.LaborCost);
        Assert.Equal(result.Value.Parts.Select(x => x.ToDto()).ToList(), dto.Parts);
    }
}