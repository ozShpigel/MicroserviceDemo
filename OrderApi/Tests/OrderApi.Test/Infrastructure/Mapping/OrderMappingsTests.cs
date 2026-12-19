using FluentAssertions;
using OrderApi.Infrastructure.Mapping;
using OrderApi.Models.v1;
using Xunit;

namespace OrderApi.Test.Infrastructure.Mapping
{
    public class OrderMappingsTests
    {
        [Fact]
        public void ToOrder_CopiesFields_AndSetsStateToCreated()
        {
            var model = new OrderModel { CustomerGuid = Guid.NewGuid(), CustomerFullName = "First Last" };

            var order = model.ToOrder();

            order.CustomerGuid.Should().Be(model.CustomerGuid);
            order.CustomerFullName.Should().Be(model.CustomerFullName);
            order.OrderState.Should().Be(1);
        }
    }
}
