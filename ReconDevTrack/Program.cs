using ReconDevTrack;
using Azure.Identity;
using ReconDevTrack.Controllers;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.UseStartup<Startup>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole(); // or another logging provider you prefer
    })
    .Build();

host.Run();
