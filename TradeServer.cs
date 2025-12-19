using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace TradeEngineProjServer.Core
{
    class TradeServer : BackgroundService, InterfaceTradeServer
    {
        /* Implementing the server constructor with a logger from Microsoft.Extensions
         * Extremely useful library for logging as it is not overly dependent on the logging implementation
        */
        private readonly ILogger<TradeServer> _logger;
        public TradeServer(ILogger<TradeServer> logger, IOptions<>)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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
