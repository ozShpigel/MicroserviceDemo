using CustomerApi.Domain.Entities;
using CustomerApi.Models.v1;

namespace CustomerApi.Infrastructure.Mapping
{
    public static class CustomerMappings
    {
        public static Customer ToCustomer(this CreateCustomerModel model) => new()
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Birthday = model.Birthday,
            Age = model.Age
        };

        public static Customer ApplyTo(this UpdateCustomerModel model, Customer customer)
        {
            customer.FirstName = model.FirstName;
            customer.LastName = model.LastName;
            customer.Birthday = model.Birthday;
            customer.Age = model.Age;
            return customer;
        }
    }
}
