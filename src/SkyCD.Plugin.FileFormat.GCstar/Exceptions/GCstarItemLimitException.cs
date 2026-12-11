namespace SkyCD.Plugin.FileFormat.GCstar.Exceptions;

public sealed class GCstarItemLimitException(int limit)
    : GCstarMalformedDocumentException($"GCstar collection exceeds the maximum supported item count of {limit}.");
