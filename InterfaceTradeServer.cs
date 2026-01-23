using System;
using System.Collections.Generic;
using System.Text;

namespace TradeEngineProjServer.Core
{
    public interface InterfaceTradeServer
    {
        Task Run(CancellationToken cancellationToken);
    }
}
