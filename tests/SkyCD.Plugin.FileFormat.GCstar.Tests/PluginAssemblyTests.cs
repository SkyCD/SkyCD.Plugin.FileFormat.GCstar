using System.Linq;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.SDK.FileFormats.Writing;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.FileFormat.GCstar.Tests;

public sealed class PluginAssemblyTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void AssemblyExposesTheReaderAndRegistersImportErrorTranslations(string culture)
    {
        Assert.Single(typeof(GCstarPlugin).GetConstructors());
        var registry = new RecordingTranslationService();
        var reader = Assert.IsAssignableFrom<IFileReaderCapability>(new GCstarPlugin(registry));
        Assert.False(reader.SupportedFormat.CanWrite);
        Assert.IsNotAssignableFrom<IFileWriterCapability>(reader);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        var exceptionTypes = typeof(GCstarPlugin).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.Namespace == "SkyCD.Plugin.FileFormat.GCstar.Exceptions").ToArray();
        Assert.NotEmpty(exceptionTypes);
        Assert.All(exceptionTypes, type =>
        {
            var key = ExceptionTranslationKey.FromType(type);
            Assert.Contains($"            {key[(key.LastIndexOf('.') + 1)..]}: \"", yaml);
        });
    }
}
