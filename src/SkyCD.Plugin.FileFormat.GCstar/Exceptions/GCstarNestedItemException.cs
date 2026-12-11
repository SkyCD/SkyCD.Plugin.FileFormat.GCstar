namespace SkyCD.Plugin.FileFormat.GCstar.Exceptions;

public sealed class GCstarNestedItemException()
    : GCstarMalformedDocumentException("Nested ITEM elements are not supported.");
