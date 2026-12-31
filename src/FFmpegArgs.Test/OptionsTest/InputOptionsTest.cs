namespace FFmpegArgs.Test.OptionsTest
{
    [TestClass]
    public class InputOptionsTest
    {
        readonly VideoFileInput _input = new VideoFileInput("a.mkv");

        [TestMethod]
        public void Probing()
        {
            _input.ThreadQueueSize(512).Probesize(32).AnalyzeDuration(TimeSpan.FromSeconds(1.5)).Fflags(Fflags.igndts | Fflags.genpts);
            Assert.AreEqual("-thread_queue_size 512 -probesize 32 -analyzeduration 1500000 -fflags +genpts+igndts", string.Join(" ", _input.GetOptionArgs()));
        }

        [TestMethod]
        public void Probing_Range()
        {
            Assert.ThrowsException<InvalidRangeException>(() => _input.ThreadQueueSize(0));
            Assert.ThrowsException<InvalidRangeException>(() => _input.Probesize(31));
            Assert.ThrowsException<InvalidRangeException>(() => _input.AnalyzeDuration(TimeSpan.FromSeconds(-1)));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _input.Fflags(0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _input.Fflags((Fflags)(1 << 20)));
        }

        [TestMethod]
        public void Headers_AreJoined()
        {
            _input.UserAgent("my app/1").Headers("Referer: http://127.0.0.1/", "X-A: 1");
            Assert.AreEqual("my app/1", _input.Options["-user_agent"]);
            Assert.AreEqual("Referer: http://127.0.0.1/\r\nX-A: 1\r\n", _input.Options["-headers"]);
        }

        [DataTestMethod]
        [DataRow("X-A: 1\r\nX-B: 2")]
        [DataRow("X-A: 1\n")]
        [DataRow("X-A: 1\rX-B: 2")]
        [DataRow("X-A")]
        [DataRow(": 1")]
        [DataRow("")]
        public void Headers_RejectsInjection(string header)
        {
            Assert.ThrowsException<ArgumentException>(() => _input.Headers("X-Ok: 1", header));
            Assert.IsFalse(_input.Options.ContainsKey("-headers"));
        }

        [TestMethod]
        public void HeadersAndUserAgent_RejectNothing()
        {
            Assert.ThrowsException<ArgumentException>(() => _input.Headers());
            Assert.ThrowsException<ArgumentNullException>(() => _input.Headers(null!));
            Assert.ThrowsException<ArgumentNullException>(() => _input.UserAgent(null!));
            Assert.ThrowsException<ArgumentException>(() => _input.UserAgent("a\r\nX-B: 2"));
        }

        [TestMethod]
        public void Reconnect_Options()
        {
            _input.Reconnect().ReconnectAtEof(false).ReconnectStreamed().ReconnectOnNetworkError().ReconnectOnHttpError("429", "5xx")
                .ReconnectDelayMax(4294).ReconnectMaxRetries(-1).ReconnectDelayTotalMax(0);
            Assert.AreEqual("-reconnect 1 -reconnect_at_eof 0 -reconnect_streamed 1 -reconnect_on_network_error 1 -reconnect_on_http_error 429,5xx"
                + " -reconnect_delay_max 4294 -reconnect_max_retries -1 -reconnect_delay_total_max 0", string.Join(" ", _input.GetOptionArgs()));
            Assert.ThrowsException<InvalidRangeException>(() => _input.ReconnectDelayMax(4295));
            Assert.ThrowsException<InvalidRangeException>(() => _input.ReconnectMaxRetries(-2));
            Assert.ThrowsException<InvalidRangeException>(() => _input.ReconnectDelayTotalMax(-1));
        }

        [DataTestMethod]
        [DataRow("200")]
        [DataRow("3xx")]
        [DataRow("404,503")]
        [DataRow("404\n")]
        [DataRow(null)]
        public void ReconnectOnHttpError_ChecksTheCodes(string code)
            => Assert.ThrowsException<ArgumentException>(() => _input.ReconnectOnHttpError("500", code));

        [TestMethod]
        public void RtspTransport_Flags()
        {
            Assert.AreEqual("tcp", _input.RtspTransport(RtspTransport.tcp).Options["-rtsp_transport"]);
            Assert.AreEqual("udp+tcp", _input.RtspTransport(RtspTransport.tcp | RtspTransport.udp).Options["-rtsp_transport"]);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _input.RtspTransport(0));
        }
    }
}
