using System;
using System.Collections.Generic;
using System.Text;

namespace TradeEngineProjServer.Core.Config
{
    class TradeServerConfig
    {
        public TradeEngineServerSettings TradeEngineServerSettings { get; set; }
    }

    class TradeEngineServerSettings
    {
        public int Port { get; set; }
    }
}
