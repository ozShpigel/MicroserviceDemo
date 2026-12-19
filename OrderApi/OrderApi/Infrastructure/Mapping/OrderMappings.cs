using OrderApi.Domain.Entities;
using OrderApi.Models.v1;

namespace OrderApi.Infrastructure.Mapping
{
    public static class OrderMappings
    {
        public static Order ToOrder(this OrderModel model) => new()
        {
            CustomerGuid = model.CustomerGuid,
            CustomerFullName = model.CustomerFullName,
            OrderState = 1
        };
    }
}
