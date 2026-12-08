namespace Eleris.TiffNet.Tests;

/// <summary>
/// A stream given to <see cref="TiffFile.Open(Stream, TiffReadOptions?, bool)"/> without <c>leaveOpen</c> is closed when opening fails,
/// also when it fails on the stream itself, before anything is read.
/// </summary>
public class OpenStreamOwnershipTests
{
    private sealed class FailingStream(bool failOnPosition) : MemoryStream(new byte[16])
    {
        public bool Disposed { get; private set; }

        public override long Position
        {
            get => failOnPosition ? throw new IOException("position") : base.Position;
            set => base.Position = value;
        }

        public override long Length => failOnPosition ? base.Length : throw new IOException("length");

        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_stream_that_fails_is_closed(bool failOnPosition)
    {
        var stream = new FailingStream(failOnPosition);
        Assert.Throws<IOException>(() => TiffFile.Open(stream));
        Assert.True(stream.Disposed);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void It_stays_open_when_asked(bool failOnPosition)
    {
        var stream = new FailingStream(failOnPosition);
        Assert.Throws<IOException>(() => TiffFile.Open(stream, leaveOpen: true));
        Assert.False(stream.Disposed);
    }
}
