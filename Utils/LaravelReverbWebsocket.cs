using System;
using System.Threading.Tasks;
using WebSocketSharp;

namespace KlinikFrontEnd.Utils
{
    internal class LaravelReverbWebsocket
    {
        private readonly string _serverUri = Properties.Settings.Default.REVERB_BASE_URL;
        private WebSocket _socket;

        public EventHandler OnOpen;
        public EventHandler<CloseEventArgs> OnClose;
        public EventHandler<MessageEventArgs> OnMessage;
        public EventHandler<ErrorEventArgs> OnError;

        public bool IsAlive
        {
            get
            {
                if (_socket != null) return _socket.IsAlive;
                else return false;
            }
        }

        public void ConnectAsync()
        {
            _socket = new WebSocket(_serverUri);

            if (OnOpen != null) _socket.OnOpen += OnOpen;
            if (OnClose != null) _socket.OnClose += OnClose;
            if (OnMessage != null) _socket.OnMessage += OnMessage;
            if (OnError != null) _socket.OnError += OnError;

            _socket.Connect();
        }

        public void Subscribe(string channel)
        {
            if (_socket.IsAlive)
            {
                _socket.Send("{\"event\":\"pusher:subscribe\",\"data\":{\"auth\":\"\",\"channel\":\"" + channel + "\"}}");
            }
        }

        public void Close()
        {
            if (_socket.IsAlive)
            {
                _socket.CloseAsync();
            }
        }
    }
}
