using SkyCD.Testing;
using System.Linq;
using SkyCD.SDK.Models;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.Plugin.FileFormat.GCstar.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.Plugin.FileFormat.GCstar;
using Xunit;
using SkyCD.Plugin.FileFormat.GCstar.Models;
using SkyCD.Plugin.FileFormat.GCstar.Parsing;

namespace SkyCD.Plugin.FileFormat.GCstar.Tests;

public sealed class GCstarDetectionTests
{
    private readonly GCstarPlugin plugin = new(new RecordingTranslationService());

    private static MemoryStream ToStream(string xml) =>
        new(Encoding.UTF8.GetBytes(xml));

    [Fact]
    public void SupportedFormat_HasExpectedMetadata()
    {
        var format = plugin.SupportedFormat;

        Assert.Equal("gcstar", format.FormatId);
        Assert.Equal("GCstar Collection (*.gcs)", format.DisplayName);
        Assert.Contains(".gcs", format.Extensions);
        Assert.Contains(".xml", format.Extensions);
        Assert.True(format.CanRead);
        Assert.False(format.CanWrite);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForMoviesFixture()
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "GCstar", "movies.gcs");
        using var stream = File.OpenRead(fixturePath);

        Assert.True(plugin.CanHandleContent(stream, "movies.gcs"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForMinimalInlineCollection()
    {
        using var stream = ToStream(
            "<collection type=\"GCbooks\" version=\"1.6.1\" items=\"1\">" +
            "<information><name>Books</name></information>" +
            "<item id=\"b1\" title=\"Dune\" borrower=\"Bob\" />" +
            "</collection>");

        Assert.True(GCstarRecognizer.IsGCstarCollection(stream));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsTrueForEmptyButWellFormedCollection()
    {
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "GCstar", "empty.gcs");
        using var stream = File.OpenRead(fixturePath);

        Assert.True(plugin.CanHandleContent(stream, "empty.gcs"));
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForSkyCdNativeXml()
    {
        using var stream = ToStream(
            "<skycd:catalog xmlns:skycd=\"urn:skycd:catalog\" schemaVersion=\"1.0\">\r\n" +
            "  <skycd:node nodeId=\"1\" parentId=\"\" kind=\"folder\" name=\"Root\" sizeBytes=\"0\"/>\r\n" +
            "</skycd:catalog>");

        Assert.False(plugin.CanHandleContent(stream, "catalog.xml"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForUnrelatedCollectionXml()
    {
        using var stream = ToStream(
            "<collection><item><name>Generic</name></item></collection>");

        Assert.False(plugin.CanHandleContent(stream, "generic.xml"));
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void CanHandleContent_ReturnsFalseForNonXml()
    {
        using var stream = ToStream("not xml at all < < <");

        Assert.False(plugin.CanHandleContent(stream, "broken.gcs"));
    }

    [Fact]
    public async Task ReadAsync_MoviesFixtureReturnsRecordsAndSummary()
    {
        using var result = new InMemoryCatalogRepository();
        await plugin.ReadAsync(FixturePath("movies.gcs"), result);
        var rows = await result.Items.GetAll().ToListAsync();

        Assert.Equal(2, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Equal(CatalogItemKind.File, row.Kind);
            Assert.Null(row.ParentId);
        });
        var collection = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(result.Properties["gcstar.collection"]);
        Assert.Equal("My Movies", collection["name"]);
        Assert.IsType<GCstarImportSummary>(result.Properties["importSummary"]);
    }

    [Theory]
    [InlineData("wrong-root.xml", typeof(GCstarUnsupportedSchemaException))]
    [InlineData("nested-item.gcs", typeof(GCstarNestedItemException))]
    [InlineData("empty.gcs", typeof(GCstarEmptyReportException))]
    public async Task ReadAsync_PreservesTypedImportFailures(string fileName, Type exceptionType)
    {
        using var result = new InMemoryCatalogRepository();
        await Assert.ThrowsAsync(exceptionType, () => plugin.ReadAsync(FixturePath(fileName), result));
    }

    private static string FixturePath(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "GCstar", name);
}
