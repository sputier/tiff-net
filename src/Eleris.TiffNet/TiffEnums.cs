using System.Diagnostics.CodeAnalysis;

namespace Eleris.TiffNet;

/// <summary>The type of the samples an image delivers.</summary>
/// <remarks>Samples of 1 to 7 bits are delivered as <see cref="UInt8"/>, of 9 to 15 bits as <see cref="UInt16"/>, values unchanged.</remarks>
[SuppressMessage("Naming", "CA1720:Identifier contains type name", Justification = "The names say the size and kind of a sample.")]
public enum TiffSampleType
{
    /// <summary>Unsigned 8-bit integers (<see cref="byte"/>).</summary>
    UInt8 = 1,

    /// <summary>Signed 8-bit integers (<see cref="sbyte"/>).</summary>
    Int8 = 2,

    /// <summary>Unsigned 16-bit integers (<see cref="ushort"/>), the usual type of camera frames.</summary>
    UInt16 = 3,

    /// <summary>Signed 16-bit integers (<see cref="short"/>).</summary>
    Int16 = 4,

    /// <summary>Unsigned 32-bit integers (<see cref="uint"/>).</summary>
    UInt32 = 5,

    /// <summary>Signed 32-bit integers (<see cref="int"/>).</summary>
    Int32 = 6,

    /// <summary>Unsigned 64-bit integers (<see cref="ulong"/>).</summary>
    UInt64 = 7,

    /// <summary>Signed 64-bit integers (<see cref="long"/>).</summary>
    Int64 = 8,

    /// <summary>IEEE half precision floating point numbers (<see cref="Half"/>).</summary>
    Float16 = 9,

    /// <summary>IEEE single precision floating point numbers (<see cref="float"/>), the usual type of stacked images.</summary>
    Float32 = 10,

    /// <summary>IEEE double precision floating point numbers (<see cref="double"/>).</summary>
    Float64 = 11,
}

/// <summary>What the colour channels of an image are.</summary>
public enum TiffColorModel
{
    /// <summary>One channel of grey (or of any single quantity), followed by the extra channels.</summary>
    Grey = 1,

    /// <summary>Three channels, red, green and blue, followed by the extra channels.</summary>
    Rgb = 2,
}

/// <summary>What an extra channel (after the colour channels) holds.</summary>
public enum TiffExtraChannelKind
{
    /// <summary>Data with no meaning for the TIFF format: a band, a mask, a weight.</summary>
    Data = 0,

    /// <summary>Opacity, by which the colour channels are already multiplied (premultiplied alpha).</summary>
    AssociatedAlpha = 1,

    /// <summary>Opacity, independent of the colour channels.</summary>
    UnassociatedAlpha = 2,
}

/// <summary>How <see cref="TiffImage.ReadPixels{T}(TiffPixelScale, TiffPixelOrder)"/> scales the values it returns.</summary>
public enum TiffPixelScale
{
    /// <summary>The values as stored, converted to the requested type.</summary>
    Stored = 0,

    /// <summary>
    /// Floating point values in [0, 1]: unsigned integers divided by the largest value of their stored depth (255, 4095 for 12 bits,
    /// 65535…), signed integers by the largest value of their type (to [-1, 1]); floating point values unchanged.
    /// </summary>
    Normalized = 1,
}

/// <summary>The order of the samples in an array of pixels.</summary>
public enum TiffPixelOrder
{
    /// <summary>The channels of a pixel together: <c>[y][x][c]</c>.</summary>
    Interleaved = 0,

    /// <summary>One plane per channel: <c>[c][y][x]</c>, the order of a FITS cube.</summary>
    Planar = 1,
}

/// <summary>How samples are compressed in a file. The values are the codes of the TIFF <c>Compression</c> tag.</summary>
/// <remarks>
/// A file can hold a code this enumeration does not name (a vendor compression such as 34713, a compression the library does not
/// read): <see cref="TiffStorage.Compression"/> then reads <see cref="Unknown"/>, and <see cref="TiffStorage.RawCompressionCode"/>
/// holds the code. The numeric values of the named members are the TIFF codes; <see cref="Unknown"/> is -1, which no code of a
/// file (0 to 65535) can be.
/// </remarks>
public enum TiffCompression
{
    /// <summary>No compression.</summary>
    None = 1,

    /// <summary>LZW (Lempel-Ziv-Welch).</summary>
    Lzw = 5,

    /// <summary>JPEG, as TIFF Technical Note 2 defines it (read only).</summary>
    Jpeg = 7,

    /// <summary>Deflate (zlib).</summary>
    Deflate = 8,

    /// <summary>PackBits (run lengths).</summary>
    PackBits = 32773,

    /// <summary>
    /// A code of a file that has no name here. Only read: it is refused when writing (<see cref="TiffWriteOptions.Compression"/>);
    /// the code is in <see cref="TiffStorage.RawCompressionCode"/>.
    /// </summary>
    Unknown = -1,
}

/// <summary>The prediction applied to samples before their compression.</summary>
public enum TiffPredictor
{
    /// <summary>When writing: horizontal differencing for integers, the floating point predictor for floating point samples.</summary>
    Auto = 0,

    /// <summary>No prediction.</summary>
    None = 1,

    /// <summary>Horizontal differencing (TIFF 6.0).</summary>
    Horizontal = 2,

    /// <summary>Floating point prediction (TIFF Technical Note 3).</summary>
    FloatingPoint = 3,
}

/// <summary>How the samples of an image are divided in a file.</summary>
public enum TiffLayout
{
    /// <summary>Strips of whole rows.</summary>
    Strips = 0,

    /// <summary>Rectangular tiles.</summary>
    Tiles = 1,
}

/// <summary>The photometric interpretation of a file: what its samples mean. The values are the codes of the TIFF tag.</summary>
/// <remarks>
/// A file can hold a code this enumeration does not name (CMYK, Lab, 32803 CFA…): <see cref="TiffStorage.Photometric"/> then reads
/// <see cref="Unknown"/>, and <see cref="TiffStorage.RawPhotometricCode"/> holds the code. The numeric values of the named members
/// are the TIFF codes; <see cref="Unknown"/> is -1, which no code of a file (0 to 65535) can be.
/// </remarks>
public enum TiffPhotometric
{
    /// <summary>Grey, 0 being white.</summary>
    MinIsWhite = 0,

    /// <summary>Grey, 0 being black.</summary>
    MinIsBlack = 1,

    /// <summary>Red, green, blue.</summary>
    Rgb = 2,

    /// <summary>Indices into a colour map.</summary>
    Palette = 3,

    /// <summary>Luminance and chrominance (with JPEG compression).</summary>
    YCbCr = 6,

    /// <summary>A code of a file that has no name here (the code is in <see cref="TiffStorage.RawPhotometricCode"/>).</summary>
    Unknown = -1,
}

/// <summary>How hard the compressor of a write works (Deflate): faster, or smaller files.</summary>
public enum TiffCompressionLevel
{
    /// <summary>The fastest compression (zlib level 1): files 15 to 50 % larger, written 2 to 2.5 times faster with Deflate.</summary>
    Fastest = 1,

    /// <summary>The balance of zlib and libtiff (level 6).</summary>
    Optimal = 2,

    /// <summary>
    /// zlib level 9: 1.5 to 4 times slower to write than <see cref="Optimal"/>, reading as fast. With the zlib-ng of .NET the
    /// files are rarely smaller than at the level of <see cref="Optimal"/>, and predicted 16-bit images can even be slightly
    /// larger (measured in benchmarks/results/2026-11-06.md).
    /// </summary>
    SmallestSize = 3,
}

/// <summary>Whether a file is written as BigTIFF (64-bit offsets, files beyond 4 GB) or as classic TIFF.</summary>
public enum TiffBigTiff
{
    /// <summary>BigTIFF only when the file could exceed what classic TIFF addresses (4 GB), or a tag holds a LONG8 or SLONG8 value beyond
    /// 32 bits; classic otherwise, as most readers expect.</summary>
    Auto = 0,

    /// <summary>Always classic TIFF; a file that would exceed 4 GB, or with a tag value beyond 32 bits, is refused.</summary>
    Never = 1,

    /// <summary>Always BigTIFF.</summary>
    Always = 2,
}
