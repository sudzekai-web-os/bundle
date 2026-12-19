using System.Net.WebSockets;

namespace Sudzekai.LinCtrl.Ws.Abstractions
{
    public interface IWebSocketHandler : IAsyncDisposable
    {
        IWebSocketRoutePolicy Route { get; }

        WebSocketState State { get; }

        Task<IWebSocketMessage> Receive(IWebSocketMessage message);

        Task Send();
    }
}
