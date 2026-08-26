using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace TitanVault.Utils
{
    public class LocalOAuthServer : IDisposable
    {
        private HttpListener _listener;
        private int _port;
        private string _redirectUri;
        private TaskCompletionSource<string> _tcs;

        public string RedirectUri => _redirectUri;

        public LocalOAuthServer()
        {
            _listener = new HttpListener();
            var rnd = new Random();
            for (int i = 0; i < 50; i++)
            {
                _port = rnd.Next(5000, 60000);
                try
                {
                    _listener.Prefixes.Add($"http://localhost:{_port}/");
                    _listener.Start();
                    _redirectUri = $"http://localhost:{_port}/";
                    break;
                }
                catch { if (i == 49) throw; }
            }
            _tcs = new TaskCompletionSource<string>();
        }

        public async Task<string> WaitForCodeAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.Register(() => _tcs.TrySetCanceled());
            while (_listener.IsListening)
            {
                var context = await _listener.GetContextAsync();
                if (context.Request.HttpMethod == "GET" && context.Request.Url.Query.Contains("code="))
                {
                    var code = context.Request.QueryString["code"];
                    if (!string.IsNullOrEmpty(code))
                    {
                        string response = "<html><body><h1>Авторизация успешна! Закройте окно.</h1></body></html>";
                        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(response);
                        context.Response.ContentLength64 = buffer.Length;
                        context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                        context.Response.OutputStream.Close();
                        _listener.Stop();
                        _tcs.TrySetResult(code);
                        return code;
                    }
                }
                context.Response.StatusCode = 404;
                context.Response.Close();
            }
            return await _tcs.Task;
        }

        public void Dispose()
        {
            _listener?.Stop();
            _listener?.Close();
        }
    }
}