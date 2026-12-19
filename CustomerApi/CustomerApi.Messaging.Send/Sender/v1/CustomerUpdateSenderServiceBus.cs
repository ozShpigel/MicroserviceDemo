using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Azure.Security.KeyVault.Secrets;
using CustomerApi.Domain.Entities;
using CustomerApi.Messaging.Send.Options.v1;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace CustomerApi.Messaging.Send.Sender.v1
{
    public class CustomerUpdateSenderServiceBus : ICustomerUpdateSender
    {
        private readonly string _connectionString;
        private readonly string _queueName;
        private readonly string _keyVaultUri;
        private readonly ILogger<CustomerUpdateSenderServiceBus> _logger;

        public CustomerUpdateSenderServiceBus(IOptions<AzureServiceBusConfiguration> serviceBusOptions, ILogger<CustomerUpdateSenderServiceBus> logger)
        {
            _connectionString = serviceBusOptions.Value.ConnectionString;
            _queueName = serviceBusOptions.Value.QueueName;
            _keyVaultUri = serviceBusOptions.Value.KeyVaultUri;
            _logger = logger;
        }

        public async void SendCustomer(Customer customer)
        {
            // Prefer an explicit connection string; otherwise read it from Azure Key Vault.
            var connectionString = !string.IsNullOrEmpty(_connectionString)
                ? _connectionString
                : new SecretClient(new Uri(_keyVaultUri), new DefaultAzureCredential()).GetSecret("AzBusSecret").Value.Value;

            await using (var client = new ServiceBusClient(connectionString))
            {
                var sender = client.CreateSender(_queueName);

                var json = JsonConvert.SerializeObject(customer);
                var message = new ServiceBusMessage(json);

                await sender.SendMessageAsync(message);
            }
        }
    }
}
