# GCstar plugin for SkyCD

Import GCstar collection exports.

[Visit the GCstar project](https://www.gcstar.org/).

## Install and use

Open the plugin marketplace in SkyCD 3 Options, search for **GCstar**, and install the plugin. Select the catalog or report you want to import in SkyCD. Use the original application to export a report if your catalog version needs one.

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.GCstar.Tests/SkyCD.Plugin.FileFormat.GCstar.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.
