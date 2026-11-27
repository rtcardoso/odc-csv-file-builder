using OutSystems.ExternalLibraries.SDK;

namespace CsvExport
{
    [OSInterface(
        Name = "CsvFileBuilder",
        Description = "Builds a CSV File incrementally: each call copies the previous File and appends a block of CSV text.")]
    public interface ICsvFileBuilder
    {
        [OSAction(
            Description = "Creates a new CSV File from the first block of text (header + first rows). Each block must end with a line break.",
            ReturnName = "File",
            ReturnType = OSDataType.File)]
        IOSFile StartCsv(
            [OSParameter(Description = "CSV text: header and first rows, ending with CRLF.")]
            string csvBlock);

        [OSAction(
            Description = "Creates a new File containing the previous File followed by the given block of CSV text.",
            ReturnName = "File",
            ReturnType = OSDataType.File)]
        IOSFile AppendCsv(
            [OSParameter(DataType = OSDataType.File, Description = "File returned by StartCsv or by a previous AppendCsv call.")]
            IOSFile previousFile,
            [OSParameter(Description = "CSV rows to append, ending with CRLF.")]
            string csvBlock);
    }
}
