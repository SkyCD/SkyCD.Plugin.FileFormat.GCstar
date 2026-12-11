using System;

namespace SkyCD.Plugin.FileFormat.GCstar.Exceptions;

public sealed class GCstarXmlParseException(Exception innerException)
    : GCstarMalformedDocumentException("The XML catalog could not be parsed.", innerException);
