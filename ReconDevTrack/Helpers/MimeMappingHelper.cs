using System.Collections.Generic;


namespace ReconDevTrack.Helpers
{
    public class MimeMappingHelper
    {
        static public string GetMimeType(string fileExtension)
        {
            //TODO: Add more mime types
                var mimeTypes = new Dictionary<string, string>()
                {
                    { ".txt", "text/plain" },
                    { ".csv", "text/csv" },
                    { ".html", "text/html" },
                    { ".xml", "text/xml" },
                    { ".css", "text/css" },
                    { ".json", "application/json" },
                    { ".js", "application/javascript" },
                    { ".ts", "application/typescript" },
                    { ".jsx", "text/jsx" },
                    { ".tsx", "text/tsx" },
                    { ".c", "text/x-csrc" },
                    { ".h", "text/x-chdr" },
                    { ".cpp", "text/x-c++src" },
                    { ".hpp", "text/x-c++hdr" },
                    { ".java", "text/x-java-source" },
                    { ".py", "text/x-python" },
                    { ".rb", "text/x-ruby" },
                    { ".go", "text/x-go" },
                    { ".rs", "text/rust" },
                    { ".php", "text/x-php" },
                    { ".swift", "text/x-swift" },
                    { ".kt", "text/x-kotlin" },
                    { ".scala", "text/x-scala" },
                    { ".cs", "text/x-csharp" },
                    { ".vb", "text/x-vbnet" },
                    { ".fs", "text/x-fsharp" },
                    { ".lua", "text/x-lua" },
                    { ".sh", "text/x-shellscript" },
                    { ".sql", "text/x-sql" },
                    { ".yml", "text/yaml" },
                    { ".yaml", "text/yaml" },
                    { ".md", "text/markdown" },
                    { ".jpg", "image/jpeg" },
                    { ".jpeg", "image/jpeg" },
                    { ".png", "image/png" },
                    { ".gif", "image/gif" },
                    { ".webp", "image/webp" },
                    { ".svg", "image/svg+xml" },
                    { ".ico", "image/vnd.microsoft.icon" },
                    { ".bmp", "image/bmp" },
                    { ".tif", "image/tiff" },
                    { ".tiff", "image/tiff" },
                    { ".pdf", "application/pdf" },
                    { ".doc", "application/msword" },
                    { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                    { ".xls", "application/vnd.ms-excel" },
                    { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
                    { ".ppt", "application/vnd.ms-powerpoint" },
                    { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" },
                    { ".rtf", "application/rtf" },
                    { ".zip", "application/zip" },
                    { ".tar", "application/x-tar" },
                    { ".gz", "application/gzip" },
                    { ".rar", "application/vnd.rar" }
                };

                return mimeTypes.TryGetValue(fileExtension, out string mimeType) ? mimeType : "application/octet-stream";
               }

    }
}
