#if NETFRAMEWORK
using System.ServiceProcess;
#else
using AB.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Reflection;
#endif

namespace AB.DataCache.Mongo.Service
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
#if NETFRAMEWORK
            if (System.Environment.UserInteractive)
                AB.Service.ABServiceConsole.ConsoleApp(args, System.Reflection.Assembly.GetExecutingAssembly().Location, new ServiceMain());

            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new ServiceMain()
            };
            ServiceBase.Run(ServicesToRun);
#else
            using var host = Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton<ServiceMain>();
                    services.AddHostedService(provider => provider.GetRequiredService<ServiceMain>());
                })
                .Build();

            if (Environment.UserInteractive)
            {
                ServiceMain service = host.Services.GetRequiredService<ServiceMain>();
                ABServiceConsole.ConsoleApp(args, Assembly.GetExecutingAssembly().Location, service);
                return;
            }

            host.Run();
#endif
        }
    }
}
