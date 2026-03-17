using Confluent.Kafka;
using Ecommerce.Model;
using Ecommerce.OrderService.Data;
using Ecommerce.OrderService.kafka;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Newtonsoft.Json;

namespace Ecommerce.OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(OrderDbContext dbContext,IkafkaProducer producer) : ControllerBase
    {
        [HttpGet]
        public async Task<List<OrderModel>> GetOrder()
        {
            return await dbContext.Orders.ToListAsync();

        }

        [HttpPost]
        public  async Task<OrderModel> CreateOrder(OrderModel Order)
        {
            Order.OrderDate = DateTime.Now;
            dbContext.Orders.Add(Order);
            await dbContext.SaveChangesAsync();
            await producer.ProduceAsync("order-topic", new Message<string, string>
            {
                Key = Order.Id.ToString(),



                Value = JsonConvert.SerializeObject(Order)  });
            return Order;


        }
                
    }
}
