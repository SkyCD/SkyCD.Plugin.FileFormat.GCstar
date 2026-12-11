namespace SkyCD.Plugin.FileFormat.GCstar.Exceptions;

public sealed class GCstarDepthLimitException(int limit)
    : GCstarMalformedDocumentException($"GCstar collection nesting exceeds the maximum supported depth of {limit}.");
