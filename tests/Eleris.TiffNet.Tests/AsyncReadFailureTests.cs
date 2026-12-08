namespace Eleris.TiffNet.Tests;

/// <summary>
/// The asynchronous reads report a failure by their task: an image wider or taller than an <see cref="int"/> can count was thrown by the
/// call itself.
/// </summary>
public class AsyncReadFailureTests
{
    private static TiffFile Open(long width, long height)
    {
        var builder = new TiffBuilder(bigTiff: true);
        builder.AddDirectory().Image(width, height);
        return TiffFile.Open(new MemoryStream(builder.Build()));
    }

    private static async Task ReportedByTheTask(Func<Task> call)
    {
        Task task = call();   // must not throw
        await Assert.ThrowsAsync<NotSupportedException>(() => task);
    }

    [Theory]
    [InlineData(3_000_000_000L, 1L)]
    [InlineData(1L, 3_000_000_000L)]
    public async Task An_image_too_large_for_int_fails_the_task(long width, long height)
    {
        using var file = Open(width, height);
        var image = file.Primary;

        await ReportedByTheTask(() => image.ReadPixelsAsync<byte>());
        await ReportedByTheTask(() => image.ReadRegionAsync<byte>(0, 0, 1, 1));
        await ReportedByTheTask(() => image.ReadChannelAsync<byte>(0));
    }

    [Fact]
    public void The_announced_argument_exceptions_are_still_thrown_by_the_call()
    {
        using var file = Open(2, 2);
        var image = file.Primary;

        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = image.ReadRegionAsync<byte>(-1, 0, 1, 1); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = image.ReadRegionAsync<byte>(0, 0, 3, 1); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = image.ReadChannelAsync<byte>(-1); });
    }
}
