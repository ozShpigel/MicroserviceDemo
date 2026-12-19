using CustomerApi.Domain.Entities;
using CustomerApi.Infrastructure.Mapping;
using CustomerApi.Models.v1;
using FluentAssertions;
using Xunit;

namespace CustomerApi.Test.Infrastructure.Mapping
{
    public class CustomerMappingsTests
    {
        [Fact]
        public void ToCustomer_CopiesAllFields()
        {
            var model = new CreateCustomerModel { FirstName = "First", LastName = "Last", Birthday = new DateTime(1989, 11, 23), Age = 30 };

            var customer = model.ToCustomer();

            customer.Should().BeEquivalentTo(model);
            customer.Id.Should().BeEmpty();
        }

        [Fact]
        public void ApplyTo_UpdatesExistingCustomer_AndKeepsId()
        {
            var id = Guid.NewGuid();
            var customer = new Customer { Id = id, FirstName = "Old", LastName = "Old" };
            var model = new UpdateCustomerModel { Id = id, FirstName = "First", LastName = "Last", Birthday = new DateTime(1989, 11, 23), Age = 30 };

            var result = model.ApplyTo(customer);

            result.Should().BeSameAs(customer);
            result.Should().BeEquivalentTo(model);
        }
    }
}
