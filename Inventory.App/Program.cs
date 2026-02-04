using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        // đăng ký service sau này
        // services.AddSingleton<IInventoryService, InventoryService>();
    })
    .Build()
    .Run();