namespace MinimalApi;

using MinimalApi;
IHostBuilder CreateHostBuilder(string[] args)
{
    return Host.CreateDefaultBuilder(args)
    .ConfigurWebHostDefaults(webBuilder =>
    {
        webBuilder.UseStartup<Startup>();
    });
}