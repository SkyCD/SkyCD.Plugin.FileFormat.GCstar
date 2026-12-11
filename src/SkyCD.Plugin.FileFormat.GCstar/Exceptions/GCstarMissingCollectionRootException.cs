namespace SkyCD.Plugin.FileFormat.GCstar.Exceptions;

public sealed class GCstarMissingCollectionRootException()
    : GCstarMalformedDocumentException("XML document has no collection root element.");
