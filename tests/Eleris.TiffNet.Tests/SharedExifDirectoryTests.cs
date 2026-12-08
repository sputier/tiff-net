namespace Eleris.TiffNet.Tests;

/// <summary>
/// Two pages may point to the same EXIF or GPS directory: that is not a loop. The second page had no tag, and a strict read refused the
/// file.
/// </summary>
public class SharedExifDirectoryTests
{
    private const ushort ExifPointer = 34665, GpsPointer = 34853, ExposureTime = 33434, Version = 0;

    // two pages, then the EXIF and the GPS directory, which are not part of the chain of pages
    private static byte[] Build(int pages = 2, bool pointToPage = false, int exifTags = 1)
    {
        var builder = new TiffBuilder { Data = new byte[4] };
        var images = Enumerable.Range(0, pages)
            .Select(_ => builder.AddDirectory().Image(2, 2).Add(ExifPointer, TiffTagType.Long, 0).Add(GpsPointer, TiffTagType.Long, 0))
            .ToList();
        var exif = builder.AddDirectory().Add(ExposureTime, TiffTagType.Long, 7);
        for (int i = 1; i < exifTags; i++)
        {
            exif.Add((ushort)(40_000 + i), TiffTagType.Long, i);
        }

        builder.AddDirectory().Add(Version, TiffTagType.Byte, 2, 3, 0, 0);
        images[^1].NextOverride = 0;

        long exifAt = builder.OffsetOf(pages), gpsAt = builder.OffsetOf(pages + 1), firstPage = builder.OffsetOf(0);
        foreach (var image in images)
        {
            image.Remove(ExifPointer).Remove(GpsPointer)
                .Add(ExifPointer, TiffTagType.Long, pointToPage ? firstPage : exifAt).Add(GpsPointer, TiffTagType.Long, gpsAt);
        }

        return builder.Build();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Every_page_that_points_to_the_directory_has_its_tags(bool strict)
    {
        using var file = TiffFile.Read(Build(pages: 3), TiffReadOptions.Default with { Strict = strict });

        Assert.Equal(3, file.Count);
        foreach (var page in file)
        {
            Assert.Equal(ExposureTime, Assert.Single(page.Metadata.Exif).Code);
            Assert.Equal(Version, Assert.Single(page.Metadata.Gps).Code);
        }
    }

    [Fact]
    public void A_pointer_to_a_page_is_still_a_loop()
    {
        byte[] bytes = Build(pointToPage: true);
        using var file = TiffFile.Read(bytes);
        Assert.All(file, page => Assert.Empty(page.Metadata.Exif));
        Assert.Throws<TiffException>(() => TiffFile.Read(bytes, TiffReadOptions.Default with { Strict = true }));
    }

    // each page keeps its own list: sharing a large directory between many pages is counted against the metadata limit
    [Fact]
    public void Sharing_is_counted_against_the_metadata_limit()
    {
        var options = TiffReadOptions.Default with { MaxMetadataBytes = 600_000 };
        using (TiffFile.Read(Build(pages: 2, exifTags: 500), options))
        {
        }

        using (TiffFile.Read(Build(pages: 200), options))
        {
        }

        Assert.Throws<TiffException>(() => TiffFile.Read(Build(pages: 200, exifTags: 500), options));
    }

    // one directory cannot be both the EXIF and the GPS directory
    [Fact]
    public void EXIF_and_GPS_pointing_to_the_same_directory_is_still_a_loop()
    {
        var builder = new TiffBuilder { Data = new byte[4] };
        var image = builder.AddDirectory().Image(2, 2).Add(ExifPointer, TiffTagType.Long, 0).Add(GpsPointer, TiffTagType.Long, 0);
        builder.AddDirectory().Add(ExposureTime, TiffTagType.Long, 7);
        image.NextOverride = 0;
        long at = builder.OffsetOf(1);
        image.Remove(ExifPointer).Remove(GpsPointer).Add(ExifPointer, TiffTagType.Long, at).Add(GpsPointer, TiffTagType.Long, at);
        byte[] bytes = builder.Build();

        using var file = TiffFile.Read(bytes);
        Assert.Single(file.Primary.Metadata.Exif);
        Assert.Empty(file.Primary.Metadata.Gps);
        Assert.Throws<TiffException>(() => TiffFile.Read(bytes, TiffReadOptions.Default with { Strict = true }));
    }
}
