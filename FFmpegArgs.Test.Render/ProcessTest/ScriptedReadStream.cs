using System.Threading;
using System.Threading.Tasks;

namespace FFmpegArgs.Test.ProcessTest
{
    /// <summary>
    /// Read-only stream that returns zeros up to a length and then runs a callback instead of ending.
    /// </summary>
    internal sealed class ScriptedReadStream : Stream
    {
        readonly Func<CancellationToken, int> _afterData;
        long _remaining;

        internal ScriptedReadStream(long length, Func<CancellationToken, int> afterData)
        {
            _remaining = length;
            _afterData = afterData;
        }

        int ReadCore(int count, CancellationToken token)
        {
            if (_remaining == 0) return _afterData(token);
            int read = (int)Math.Min(count, _remaining);
            _remaining -= read;
            return read;
        }

        public override int Read(byte[] buffer, int offset, int count) => ReadCore(count, CancellationToken.None);
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => Task.Run(() => ReadCore(count, cancellationToken));
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => new ValueTask<int>(Task.Run(() => ReadCore(buffer.Length, cancellationToken)));

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
