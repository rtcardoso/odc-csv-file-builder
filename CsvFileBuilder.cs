using System.Text;
using OutSystems.ExternalLibraries.SDK;
using OutSystems.ExternalLibraries.SDK.FileStorage;

namespace CsvExport
{
    public class CsvFileBuilder : ICsvFileBuilder
    {
        private const string FileName = "export.csv";
        private const string ContentType = "text/csv";
        private static readonly UTF8Encoding Utf8NoBom = new(false);

        private readonly IFileStorage _fileStorage = FileStorage.GetInstance();

        public IOSFile StartCsv(string csvBlock) =>
            _fileStorage
                .CreateFileAsync(FileName, ContentType, Utf8NoBom.GetBytes(csvBlock ?? string.Empty))
                .GetAwaiter().GetResult();

        public IOSFile AppendCsv(IOSFile previousFile, string csvBlock) =>
            AppendCsvAsync(previousFile, csvBlock ?? string.Empty)
                .GetAwaiter().GetResult();

        private Task<IOSFile> AppendCsvAsync(IOSFile previousFile, string csvBlock)
        {
            return _fileStorage.CreateFileFromWriterAsync(
                FileName,
                ContentType,
                async (destination, token) =>
                {
                    await using (var source = await _fileStorage.ReadFileAsStreamAsync(previousFile, token))
                    {
                        await source.CopyToAsync(destination, token);
                    }

                    var bytes = Utf8NoBom.GetBytes(csvBlock);
                    await destination.WriteAsync(bytes, 0, bytes.Length, token);
                },
                null,
                default);
        }
    }
}
