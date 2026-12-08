# TiffBigTiff Enum

**Namespace:** `Eleris.TiffNet`

Whether a file is written as BigTIFF (64-bit offsets, files beyond 4 GB) or as classic TIFF.

```csharp
public enum TiffBigTiff : int
```

## Members

| Name | Value | Description |
| --- | ---: | --- |
| <a id="eleris-tiffnet-tiffbigtiff-auto"></a>`Auto` | 0 | BigTIFF only when the file could exceed what classic TIFF addresses (4 GB), or a tag holds a LONG8 or SLONG8 value beyond 32 bits; classic otherwise, as most readers expect. |
| <a id="eleris-tiffnet-tiffbigtiff-never"></a>`Never` | 1 | Always classic TIFF; a file that would exceed 4 GB, or with a tag value beyond 32 bits, is refused. |
| <a id="eleris-tiffnet-tiffbigtiff-always"></a>`Always` | 2 | Always BigTIFF. |
