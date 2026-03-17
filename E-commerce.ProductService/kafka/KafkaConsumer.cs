using Ecommerce.Model;
using Newtonsoft.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using E_commerce.ProductService.Data; // adjust to your actual namespace for ProductDbContext

namespace E_commerce.ProductService.kafka
{
    public class KafkaConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public KafkaConsumer(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await ConsumeAsync("your-topic-name", stoppingToken);
        }

        public async Task ConsumeAsync(string topic, CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                GroupId = "order-group",
                BootstrapServers = "localhost:9092",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<string, string>(config).Build(); // ✅ Build() is a method call

            consumer.Subscribe(topic);

            while (!stoppingToken.IsCancellationRequested)
            {
                var consumerResult = consumer.Consume(stoppingToken);

                var order = JsonConvert.DeserializeObject<OrderModel>(consumerResult.Message.Value); // ✅ Fixed typo

                using var scope = _scopeFactory.CreateScope(); // ✅ injected field
                var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

                var product = await dbContext.Products.FindAsync(order.ProductId); // ✅ awaited

                if (product != null) // ✅ Fixed logic: was null-checking then accessing null
                {
                    product.Quantity -= order.Quantity;
                    await dbContext.SaveChangesAsync();
                }
            }

            consumer.Close(); // ✅ PascalCase
        }
    }
}