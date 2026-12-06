using MechanicShop.Tests.Common.Billing;
using MechanicShop.Tests.Common.Customers;
using MechanicShop.Tests.Common.Employees;
using MechanicShop.Tests.Common.RepaireTasks;
using MechanicShop.Tests.Common.WorkOrders;
using MechanicShop.Application.Features.Billing.Mappers;


namespace MechanicShop.Application.UnitTests.Mappers;

public class InvoiceMapperTest
{
    
     public void ToDto_ShouldMapCorrectly()
    {
        var id = Guid.NewGuid();
        const decimal discount = 2.5m;
        const decimal taxAmount = 1.5m;

        var customer = CustomerFactory.CreateCustomer().Value;
        var labor = EmployeeFactory.CreateLabor().Value;
        var vehicle = customer.Vehicles.First();
        var part = PartFactory.CreatePart(cost: 100, quantity: 2).Value;

        var repairTask = RepairTaskFactory.CreateRepairTask(
            laborCost: 150m,
            parts: [part]).Value;

        var totalPartsCost = part.Cost * part.Quantity;
        var totalLaborCost = repairTask.LaborCost;
        var totalCost = totalPartsCost + totalLaborCost;
        var duration = (int)repairTask.EstimatedDurationInMins;

        var invoiceLine = InvoiceLineItemFactory.CreateInvoiceLineItem(
            lineNumber: 1,
            description: "some description",
            quantity: 1,
            unitPrice: totalCost).Value;

        var workOrder = WorkOrderFactory.CreateWorkOrder(
            vehicleId: vehicle.Id,
            laborId: labor.Id,
            repairTasks: [repairTask]).Value;

        workOrder.Vehicle = vehicle;
        workOrder.Labor = labor;


        var result = InvoiceFactory.CreateInvoice(id: id, workOrderId: workOrder.Id, items: [invoiceLine], discount: discount, taxAmount: taxAmount, timeProvider: TimeProvider.System);

        Assert.True(result.IsSuccess);

        var invoice = result.Value;
        var dto = invoice.ToDto();
        Assert.Equal(id, dto.InvoiceId);
        Assert.Equal(workOrder.Id, dto.WorkOrderId);
        Assert.Equal(result.Value.LineItems.Select(x => x.ToDto()).ToList(), dto.Items);
        Assert.Equal(discount, dto.DiscountAmount);
        Assert.Equal(taxAmount, dto.TaxAmount);
    }
}