using System;

using TradeEngineProj.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using TradeEngineProj.Core;

using var engine = TradeEngineHostBuilder.BuildTradingEngineServer(); // engine is turned into an object of type IHost
TradeEngineServerServiceProvider.ServiceProvider = engine.Services;
{
    using var scope = TradeEngineServerServiceProvider.ServiceProvider.CreateScope(); // This is for future functions whether we want any Scoped services aka per-request services
    // RunAsync is an extension method for IHost that starts the host and runs it until shutdown while ConfigureAwait(false) is for performance optimization in certain contexts
    await engine.RunAsync().ConfigureAwait(false); 
}