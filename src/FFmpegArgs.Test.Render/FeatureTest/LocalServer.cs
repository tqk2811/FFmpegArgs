using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Answers every http GET on 127.0.0.1 with a file, after some errors 503. Other requests (rtsp) get a 404.
    /// </summary>
    internal sealed class LocalServer : IDisposable
    {
        readonly TcpListener _listener = new TcpListener(IPAddress.Loopback, 0);
        readonly byte[] _body;
        int _errors;

        internal LocalServer(byte[] body, int errors = 0)
        {
            _body = body;
            _errors = errors;
            _listener.Start();
            _ = AcceptAsync();
        }

        internal ConcurrentQueue<string> Requests { get; } = new ConcurrentQueue<string>();

        internal Uri GetUrl(string scheme) => new Uri(Invariant($"{scheme}://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}/a.mkv"));

        public void Dispose() => _listener.Stop();

        async Task AcceptAsync()
        {
            try
            {
                while (true)
                {
                    using TcpClient client = await _listener.AcceptTcpClientAsync();
                    try
                    {
                        await AnswerAsync(client.GetStream());
                    }
                    catch (IOException)
                    {
                        // ffmpeg closed the connection
                    }
                }
            }
            catch (Exception ex) when (ex is SocketException or ObjectDisposedException)
            {
                // disposed
            }
        }

        async Task AnswerAsync(NetworkStream stream)
        {
            StringBuilder request = new StringBuilder();
            byte[] buffer = new byte[4096];
            while (!request.ToString().Contains("\r\n\r\n", StringComparison.Ordinal))
            {
                int count = await stream.ReadAsync(buffer);
                if (count == 0) return;
                request.Append(Encoding.Latin1.GetString(buffer, 0, count));
            }
            Requests.Enqueue(request.ToString());
            if (!request.ToString().StartsWith("GET ", StringComparison.Ordinal))
                await stream.WriteAsync(Encoding.ASCII.GetBytes("RTSP/1.0 404 Not Found\r\nCSeq: 1\r\n\r\n"));
            else if (_errors-- > 0)
                await stream.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 503 Busy\r\nContent-Length: 0\r\nConnection: close\r\n\r\n"));
            else
            {
                await stream.WriteAsync(Encoding.ASCII.GetBytes(Invariant($"HTTP/1.1 200 OK\r\nContent-Length: {_body.Length}\r\nConnection: close\r\n\r\n")));
                await stream.WriteAsync(_body);
            }
        }
    }
}
