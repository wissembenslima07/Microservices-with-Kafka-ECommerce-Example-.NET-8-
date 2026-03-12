var builder = DistributedApplication.CreateBuilder(args);
var productApi = builder.AddProject<Projects.E_commerce_ProductService>("apiservice-product");
var orderApi = builder.AddProject<Projects.Ecommerce_OrderService>("apiservice-order");
builder.AddProject<Projects.E_commerce_web>("webFrontend").WithReference(orderApi).WithReference(productApi);


builder.Build().Run();
