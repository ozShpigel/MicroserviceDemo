using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace OrderApi.Messaging.Receive
{
    /// <summary>
    /// Listens for customer updates on Azure Service Bus and keeps the customer name in orders in sync.
    /// If processing throws, Service Bus retries the message and dead-letters it after the max delivery count.
    /// </summary>
    public class OrderNameUpdateFunction
    {
        private readonly OrderContext _orderContext;
        private readonly ILogger<OrderNameUpdateFunction> _logger;

        public OrderNameUpdateFunction(OrderContext orderContext, ILogger<OrderNameUpdateFunction> logger)
        {
            _orderContext = orderContext;
            _logger = logger;
        }

        [Function(nameof(OrderNameUpdateFunction))]
        public async Task Run([ServiceBusTrigger("CustomerQueue", Connection = "QueueConnectionString")] UpdateCustomerFullNameModel customer)
        {
            var fullName = $"{customer.FirstName} {customer.LastName}";

            var orders = await _orderContext.Order.Where(x => x.CustomerGuid == customer.Id).ToListAsync();
            orders.ForEach(order => order.CustomerFullName = fullName);
            await _orderContext.SaveChangesAsync();

            _logger.LogInformation("Updated {Count} orders for customer {CustomerId}", orders.Count, customer.Id);
        }
    }
}
