[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.GCstar?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.GCstar?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.GCstar/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.GCstar/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.GCstar/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.GCstar/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.GCstar/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# GCstar

This plugin lets SkyCD open the collection files saved by [GCstar](https://gitlab.com/GCstar/GCstar),
a free program that keeps one list of the things you own, such as movies, books or games, so you can
search it later. With the plugin installed, such a file opens as an ordinary SkyCD catalog: you can
browse the entries, search them by name, and read the details GCstar stored, such as ratings, tags,
cover images and the lending notes that say who borrowed an item. Importing is read-only: SkyCD never
changes the file you picked and cannot save this collection format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "GCstar" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.GCstar.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.GCstar/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, and the two support libraries it carries, `SkyCD.Text.Formatting.dll`
   and `Humanizer.dll`) into a new folder under your SkyCD plugin folder (set under
   **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK assembly,
   because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a collection

Choose **File → Open…** (`Ctrl+O`), set the file type list to **GCstar Collection (\*.gcs)** or
**All supported files**, and pick a collection file, for example `movies.gcs`. SkyCD loads it as a
catalog. A collection saved as `.xml` opens too: SkyCD reads the file's contents, so it does not
confuse a GCstar collection with a SkyCD catalog saved as `.xml`. The plugin adds no settings page
and no window of its own.

## What this plugin supports

- **A flat list**: every item in the collection becomes one entry, and all entries sit at the top
  level, because a GCstar collection is one list of items with no folders inside it.
- **Names**: an entry takes its name from the item's `name` field, or from `title` when the item has
  no name. An item with neither is named `Unnamed` followed by its id.
- **Sizes**: an entry's size comes from the installation size the collection recorded, for example
  `700` together with the unit `MB`. Entries without it report a size of 0.
- **Details on Properties** (`Alt+Enter`), which is the panel that shows one entry's fields:
  - `Title`, `Description`, `Comments` and `Secrets`, the text the item carries.
  - `Borrower`, `LendDate` and `Borrowings`, which record who borrowed the item and when.
  - `Platform`, `Genre`, `Players`, `Rating`, `Ean`, `SerialNumber`, `Region`, `Released`,
    `Developer`, `Editor`, `Code`, `Location`, `Completion`, `Resolutions`, `Executable` and
    `Unlockable`.
  - `Favourite`, `Case`, `Manual` and `Exclusive`, stored as `true` or `false`.
  - Cover pictures in `Cover`, `CoverUrl`, `BoxPic`, `BackPic`, `FrontPic`, `Picture`, `ImageFile`,
    `Screenshot1` and `Screenshot2`, kept as the file name or web address the collection recorded.
    The first picture the collection offers is also copied into an `Image` field, so an entry that has
    any picture at all has one easy to find.
- **Lists instead of one long text**: `Tags` splits on commas, and any value written with " / "
  separates into its parts, so a `Genre` of `Action / Sci-Fi` arrives as two values.
- **Dates kept and tidied**: a date stays as the collection wrote it and gains a `Normalized` twin in
  `yyyy-mm-dd` when the text parses as a date, for example `Released` next to `ReleasedNormalized`. A
  value that holds only a year gets no twin, because guessing a month and a day would change the data.
- **Numbers kept as numbers**: `Rating`, `Ratingpress`, `Players` and `InstallationSize` stay numbers,
  so a rating of `9.5` stays a number. Text fields keep their spelling, so a code written
  `0978399999991` keeps its leading zero.
- **Fields the plugin does not know**: the value is kept in the entry under a name prefixed with
  `GCstar.`, for example `GCstar.shelfcode`, so nothing you stored is dropped.

## Not supported

- **Saving back**: SkyCD cannot create, write or export this format. The file you open is never changed.
- **Folders and grouping**: the import is one flat list, so the collection's items are not arranged
  into folders.
- **Pictures are not brought over**: the cover fields hold text only. SkyCD reads that text and does
  not open the image files or download the addresses.
- **Items with no id**: an item that has no `id` is left out of the import, and so is an item whose
  text contains `*** DEMO ***`, the marker for a sample entry.
- **Files that are not a collection**: a file whose top level element is not `<collection>`, an item
  written inside another item, a file that declares its own document type, or a collection that holds
  no usable items at all, produces an error message instead of a half imported catalog.
- **Very large files**: a collection with more than one million items, more than 268 million
  characters of text, or content nested deeper than 256 levels is rejected with an error rather than
  imported.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.GCstar/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK`, `SkyCD.Text.Formatting` and `SkyCD.Testing` packages, so
  no SkyCD checkout is needed. Restore needs access to the SkyCD GitHub Packages feed configured in
  `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.GCstar/SkyCD.Plugin.FileFormat.GCstar.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.GCstar.Tests/SkyCD.Plugin.FileFormat.GCstar.Tests.csproj -c Release

  The tests import collection files kept in the repository, so running them needs no GCstar
  installation.

Licensed under [MIT](LICENSE). Bundled dependencies keep their own licenses.