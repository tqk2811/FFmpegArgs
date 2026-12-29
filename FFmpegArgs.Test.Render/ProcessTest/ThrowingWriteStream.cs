using System.Threading;
using System.Threading.Tasks;

namespace FFmpegArgs.Test.ProcessTest
{
    /// <summary>
    /// Destination stream that fails on the first write.
    /// </summary>
    internal sealed class ThrowingWriteStream : Stream
    {
        readonly Exception _exception;

        internal ThrowingWriteStream(Exception exception)
        {
            _exception = exception;
        }

        public override void Write(byte[] buffer, int offset, int count) => throw _exception;
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => Task.FromException(_exception);
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
            => new ValueTask(Task.FromException(_exception));

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
