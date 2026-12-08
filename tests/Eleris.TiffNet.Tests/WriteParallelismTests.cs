namespace Eleris.TiffNet.Tests;

/// <summary>
/// A very large <see cref="TiffWriteOptions.MaxDegreeOfParallelism"/> is capped: the writing pipelines hold 2 × the degree blocks, a
/// product that overflowed.
/// </summary>
public class WriteParallelismTests
{
    private static readonly TiffWriteOptions Huge = TiffWriteOptions.Default with { MaxDegreeOfParallelism = int.MaxValue };

    // several strips, so that the writers use their parallel pipeline
    private const int Width = 1024;
    private const int Height = 2048;

    private static byte[] Pixels() => Enumerable.Range(0, Width * Height).Select(i => (byte)(i % 251)).ToArray();

    private static byte[] ReadBack(MemoryStream stream)
    {
        stream.Position = 0;
        using var file = TiffFile.Open(stream, leaveOpen: true);
        return file[0].ReadPixels<byte>();
    }

    [Fact]
    public void An_image_is_saved_with_the_largest_degree()
    {
        byte[] pixels = Pixels();
        using var stream = new MemoryStream();
        using var source = new TiffFile();
        source.Add(TiffImage.Create<byte>(pixels, Width, Height));
        source.Save(stream, Huge);
        Assert.Equal(pixels, ReadBack(stream));
    }

    [Fact]
    public void Rows_are_written_with_the_largest_degree()
    {
        byte[] pixels = Pixels();
        using var stream = new MemoryStream();
        using (var writer = TiffImageWriter.Create(stream, Width, Height, TiffSampleType.UInt8, options: Huge))
        {
            writer.WriteRows<byte>(pixels, Height);
            writer.Complete();
        }

        Assert.Equal(pixels, ReadBack(stream));
    }

    [Fact]
    public void The_degree_used_is_capped_and_the_option_keeps_the_value_given()
    {
        Assert.Equal(int.MaxValue, Huge.MaxDegreeOfParallelism);
        Assert.Equal(Math.Max(64, Environment.ProcessorCount), Huge.Degree);
        Assert.Equal(3, (TiffWriteOptions.Default with { MaxDegreeOfParallelism = 3 }).Degree);
    }
}
