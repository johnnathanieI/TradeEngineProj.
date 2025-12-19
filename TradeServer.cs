using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using TradeEngineProjServer.Core.Config;

namespace TradeEngineProjServer.Core
{
    class TradeServer : BackgroundService, InterfaceTradeServer
    {
        /* Implementing the server constructor with a logger from Microsoft.Extensions
         * Extremely useful library for logging as it is not overly dependent on the logging implementation
        */
        private readonly ILogger<TradeServer> _logger;
        private readonly TradeServerConfig _tradeServerConfig;
        public TradeServer(ILogger<TradeServer> logger, 
            IOptions<TradeServerConfig> config)
        {
            // Double null check with null-coalescing and null-conditional operators
            _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // ?? is null-coalescing operator
            _tradeServerConfig = config?.Value ?? throw new ArgumentNullException(nameof(config)); // ?. is null-conditional operator
        }

        // ExecuteAsync is the server loop?
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested) // loop takes stopping token cancellation parameter
            {
                
            }
        }
    }
}
