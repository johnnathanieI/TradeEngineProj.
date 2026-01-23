using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;
using TradeEngineProjServer.Core;
using TradeEngineProjServer.Core.Config;

namespace TradeEngineProj.Core
{
    // The Host is what lets us easily manages our resources, services, and application lifetime
    public sealed class TradeEngineHostBuilder
    {
        public static IHost BuildTradingEngineServer() // Method to build the host for the trading engine server
            => Host.CreateDefaultBuilder()
                .ConfigureServices((hostContext, services) => // Name says it all, configure services here for the builder
                {
                    services.AddOptions();
                    // This is what converts appsettings.json into TradeServerConfig so we can do our configuration management in that class
                    services.Configure<TradeServerConfig>(hostContext.Configuration.GetSection(nameof(TradeServerConfig)));

                    services.AddSingleton<InterfaceTradeServer, TradeServer>(); // Ensures that the platform is using the same instance of TradeServer throughout its lifetime

                    services.AddHostedService<TradeServer>(); // Registers TradeServer as a hosted service, meaning it will be started and stopped with the host
                })
                .Build();
    }
}
