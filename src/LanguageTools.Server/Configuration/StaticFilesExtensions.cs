using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace LanguageTools.Server.Configuration;

internal static class StaticFilesExtensions
{
    public static void UseLanguageToolsStaticFiles(this WebApplication app)
    {
        string publicFolderPath = Constants.GetFullPublicFolderPath();
        Directory.CreateDirectory(publicFolderPath);
        Directory.CreateDirectory(Core.Constants.GetFullTempFolderPath());

        var mediaContentTypes = new FileExtensionContentTypeProvider();
        mediaContentTypes.Mappings[".vtt"] = "text/vtt";

        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(publicFolderPath),
            RequestPath = Constants.PUBLIC_FOLDER_URL,
            ContentTypeProvider = mediaContentTypes
        });
    }
}
