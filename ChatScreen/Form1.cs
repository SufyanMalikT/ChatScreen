using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;

namespace ChatScreen
{
    public partial class Form1 : Form
    {
        private TcpListener? _listener;
        private TcpClient? _client;
        private NetworkStream? _stream;
        private CancellationTokenSource? _cts;
        private Task? _receiveTask;
        private Task? _shareTask;

        public Form1()
        {
            InitializeComponent();
            txtIP.Text = "127.0.0.1";
            txtPort.Text = "9000";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Designer references this handler; no runtime work required here.
        }

        private void AddLog(string text)
        {
            if (lstMessages.InvokeRequired)
            {
                lstMessages.Invoke(() => lstMessages.Items.Add(text));
            }
            else
            {
                lstMessages.Items.Add(text);
            }
        }

        private async void btnHost_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out var port))
            {
                MessageBox.Show("Invalid port");
                return;
            }

            btnHost.Enabled = false;
            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            AddLog($"Hosting on port {port}...");

            try
            {
                var client = await _listener.AcceptTcpClientAsync(_cts.Token);
                _client = client;
                _stream = client.GetStream();
                AddLog("Client connected");
                StartReceiveLoop();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                AddLog($"Host error: {ex.Message}");
            }
            finally
            {
                btnHost.Enabled = true;
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out var port))
            {
                MessageBox.Show("Invalid port");
                return;
            }

            btnConnect.Enabled = false;
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(txtIP.Text.Trim(), port);
                _stream = _client.GetStream();
                AddLog("Connected to host");
                StartReceiveLoop();
            }
            catch (Exception ex)
            {
                AddLog($"Connect error: {ex.Message}");
            }
            finally
            {
                btnConnect.Enabled = true;
            }
        }

        private void StartReceiveLoop()
        {
            _cts ??= new CancellationTokenSource();
            var token = _cts.Token;
            _receiveTask = Task.Run(async () =>
            {
                try
                {
                    var stream = _stream ?? throw new InvalidOperationException("No stream");
                    var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
                    while (!token.IsCancellationRequested)
                    {
                        // read length (4 bytes)
                        var lengthBytes = new byte[4];
                        int r = await stream.ReadAsync(lengthBytes, 0, 4, token);
                        if (r == 0) break;
                        if (r < 4) { AddLog("Protocol error"); break; }
                        int len = BitConverter.ToInt32(lengthBytes, 0);
                        // read type
                        int t = stream.ReadByte();
                        if (t == -1) break;
                        var type = (byte)t;
                        var payload = new byte[len - 1];
                        int read = 0;
                        while (read < payload.Length)
                        {
                            int rr = await stream.ReadAsync(payload, read, payload.Length - read, token);
                            if (rr == 0) break;
                            read += rr;
                        }

                        if (type == 1)
                        {
                            var msg = Encoding.UTF8.GetString(payload);
                            AddLog($"Peer: {msg}");
                        }
                        else if (type == 2)
                        {
                            try
                            {
                                using var ms = new MemoryStream(payload);
                                var img = Image.FromStream(ms);
                                if (picRemote.InvokeRequired)
                                {
                                    picRemote.Invoke(() =>
                                    {
                                        picRemote.Image?.Dispose();
                                        picRemote.Image = new Bitmap(img);
                                    });
                                }
                                else
                                {
                                    picRemote.Image?.Dispose();
                                    picRemote.Image = new Bitmap(img);
                                }
                            }
                            catch (Exception ex)
                            {
                                AddLog($"Image decode error: {ex.Message}");
                            }
                        }
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception ex)
                {
                    AddLog($"Receive loop error: {ex.Message}");
                }
            }, token);
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (_stream == null)
            {
                MessageBox.Show("Not connected");
                return;
            }

            var text = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            var payload = Encoding.UTF8.GetBytes(text);
            var toSend = new byte[4 + 1 + payload.Length];
            var len = 1 + payload.Length;
            Array.Copy(BitConverter.GetBytes(len), 0, toSend, 0, 4);
            toSend[4] = 1; // chat type
            Array.Copy(payload, 0, toSend, 5, payload.Length);

            try
            {
                await _stream.WriteAsync(toSend, 0, toSend.Length);
                AddLog($"You: {text}");
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                AddLog($"Send error: {ex.Message}");
            }
        }

        private Image CaptureScreen()
        {
            var screenBounds = Screen.PrimaryScreen.Bounds;
            var bmp = new Bitmap(screenBounds.Width, screenBounds.Height);
            using var g = Graphics.FromImage(bmp);
            g.CopyFromScreen(screenBounds.Location, Point.Empty, screenBounds.Size);
            return bmp;
        }

        private async void btnStartShare_Click(object sender, EventArgs e)
        {
            if (_stream == null)
            {
                MessageBox.Show("Not connected");
                return;
            }

            btnStartShare.Enabled = false;
            btnStopShare.Enabled = true;
            _cts ??= new CancellationTokenSource();
            var token = _cts.Token;
            _shareTask = Task.Run(async () =>
            {
                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        using var img = CaptureScreen();
                        using var ms = new MemoryStream();
                        var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                        var encParams = new EncoderParameters(1);
                        encParams.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 60L);
                        img.Save(ms, jpgEncoder, encParams);
                        var bytes = ms.ToArray();
                        var len = 1 + bytes.Length;
                        var header = BitConverter.GetBytes(len);
                        var type = new byte[] { 2 };
                        await _stream.WriteAsync(header, 0, 4);
                        await _stream.WriteAsync(type, 0, 1);
                        await _stream.WriteAsync(bytes, 0, bytes.Length);
                        await Task.Delay(500, token);
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception ex)
                {
                    AddLog($"Share error: {ex.Message}");
                }
            }, token);
        }

        private void btnStopShare_Click(object sender, EventArgs e)
        {
            btnStartShare.Enabled = true;
            btnStopShare.Enabled = false;
            // cancels both receive and share loops if desired
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                _cts?.Cancel();
                _stream?.Close();
                _client?.Close();
                _listener?.Stop();
            }
            catch { }
            base.OnFormClosing(e);
        }

        private void txtMessage_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
