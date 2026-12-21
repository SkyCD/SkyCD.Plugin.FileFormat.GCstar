using System.Threading.Tasks;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;

using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;
using System.IO;
using System.Threading;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.GCstar.Import;
using SkyCD.Plugin.FileFormat.GCstar.Parsing;

namespace SkyCD.Plugin.FileFormat.GCstar;

/// <summary>
/// File format capability plugin for importing GCstar collection exports (read-only).
/// </summary>
public sealed class GCstarPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public GCstarPlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(GCstarPlugin).Assembly,
            "SkyCD.Plugin.FileFormat.GCstar.Translations."));
    }

    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "gcstar",
            DisplayName: "GCstar Collection (*.gcs)",
            Extensions: [".gcs", ".xml"],
            MimeTypes: ["text/xml", "application/xml", "application/x-gcstar"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify if it represents a GCstar collection export.
    /// Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            if (stream.CanSeek)
            {
                return GCstarRecognizer.IsGCstarCollection(stream);
            }

            return false;
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string sourcePath, Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = File.OpenRead(sourcePath);

        if (!GCstarRecognizer.IsGCstarCollection(stream))
            throw new Exceptions.GCstarUnsupportedSchemaException("not a GCstar collection export");

        stream.Position = 0;
        var document = GCstarHierarchyBuilder.Compose(GCstarParser.Parse(stream, cancellationToken));
        metadata["importSummary"] = document.Summary;
        metadata["gcstar.collection"] = document.CollectionMetadata;
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogItem((string)row["nodeId"]!, (string)row["name"]!,
                (string)row["kind"]! == "media" ? CatalogItemKind.Media : CatalogItemKind.File)
            {
                ParentId = (string?)row["parentId"],
                Size = Convert.ToInt64(row["sizeBytes"], System.Globalization.CultureInfo.InvariantCulture),
                ChildrenCount = Convert.ToInt64(row.GetValueOrDefault("childrenCount"), System.Globalization.CultureInfo.InvariantCulture),
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection((IReadOnlyDictionary<string, object?>)row["properties"]!)
            };
        }
    }
}
