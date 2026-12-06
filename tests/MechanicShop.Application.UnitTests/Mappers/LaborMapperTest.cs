using MechanicShop.Tests.Common.Employees;
using MechanicShop.Application.Features.Labors.Mappers;

namespace MechanicShop.Application.UnitTests.Mappers;

public class LaborMapperTest
{
    public void ToDto_ShouldMapCorrectly()
    {
        var id = Guid.NewGuid();
        const string  firstName = "John";
        const string lastName = "Doe";

        var result = EmployeeFactory.CreateLabor(id: id, firstName: firstName, lastName: lastName);

        Assert.True(result.IsSuccess);

        var labor = result.Value;
        var dto = labor.ToDto();
        Assert.Equal(id, dto.LaborId);
        Assert.Equal($"{firstName} {lastName}", dto.Name);
    }
}