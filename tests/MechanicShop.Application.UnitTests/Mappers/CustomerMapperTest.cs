using MechanicShop.Domain.Customers.Vehicles;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Tests.Common.Customers;

namespace MechanicShop.Application.UnitTests.Mappers;

public class CustomerMapperTest
{
    [Fact]
    public void ToDto_ShouldMapCorrectly()
    {
        var id = Guid.NewGuid();
        const string name = "Customer #1";
        const string phoneNumber = "5555555555";
        const string email = "customer01@localhost";
        List<Vehicle> vehicles = [VehicleFactory.CreateVehicle().Value];

        var result = CustomerFactory.CreateCustomer(id: id, name: name, phoneNumber: phoneNumber, email: email, vehicles: vehicles);

        Assert.True(result.IsSuccess);

        var customer = result.Value;
        var dto = customer.ToDto();
        Assert.Equal(id, dto.CustomerId);
        Assert.Equal(name, dto.Name);
        Assert.Equal(phoneNumber, dto.PhoneNumber);
        Assert.Equal(email, dto.Email);
        Assert.Single(dto.Vehicles);
    }
}