# ODC CsvFileBuilder (External Library)

An OutSystems Developer Cloud (ODC) external library that builds a large CSV **incrementally as a File**, so an export can go past the 5.5 MB limit of external-library inputs/outputs.

The idea: a server action (for example a timer) reads the database in batches, turns each batch into a block of CSV text, and calls this library to grow a `File`. At the end the finished `File` is saved to an entity and its signed URL is used.

## Actions

| Action | Input | Output | What it does |
| --- | --- | --- | --- |
| `StartCsv` | `csvBlock` (Text) | `File` | Creates a new CSV File from the first block (header + first rows). |
| `AppendCsv` | `previousFile` (File), `csvBlock` (Text) | `File` | Creates a new File containing the previous File followed by the block. |

Each block must end with a line break (CRLF).

## How it works

`IFileStorage` has no append operation, so `AppendCsv` is **copy-on-append**: it streams the previous File into a new one (`CreateFileFromWriterAsync` + `ReadFileAsStreamAsync`) and writes the new block at the end. The whole file is never held in memory.

Consequences:
- A run with N batches creates N+1 Files. Only the last one should be saved to an entity; files created in an external library function are temporary until their reference is saved.
- Total bytes copied grow with the square of the number of batches. Prefer larger batches (several thousand rows) for big exports.

## Build

Requires the .NET 10 SDK (ODC requires `net10.0`).

```bash
./build.sh
```

This publishes to `out/` and creates `CsvFileBuilder.zip`.

**The zip must contain these 4 files at its root** (no nested folder):

- `CsvFileBuilder.dll`
- `CsvFileBuilder.deps.json`
- `OutSystems.ExternalLibraries.SDK.dll`
- `OutSystems.ExternalLibraries.SDK.FileStorage.dll`

If `OutSystems.ExternalLibraries.SDK.FileStorage.dll` is missing, the action fails at runtime with `FileNotFoundException: Could not load file or assembly 'OutSystems.ExternalLibraries.SDK.FileStorage'`.

## Use in ODC

1. Upload the zip in the ODC Portal (External Logic) and publish the library.
2. In your app, add the library as a dependency. After republishing the library, refresh the dependency and republish the app.
3. In the logic: call `StartCsv` with the first block, then `AppendCsv` for each following block, passing the File returned by the previous call. Save the last File to an entity attribute of type File.

## Versions

- `OutSystems.ExternalLibraries.SDK` 1.7.0
- `OutSystems.ExternalLibraries.SDK.FileStorage` 1.2.1
- Target framework `net10.0`

The File data type is not supported on ODC Self-hosted.
