using Microsoft.AspNetCore.Http;

namespace MiniRent.Backend.Services.Interfaces;

public interface IFileService
{
    /// <summary>Saves an uploaded file and returns the relative URL.</summary>
    Task<string> SaveFileAsync(IFormFile file, string folder);
    
    /// <summary>Deletes a file if it exists.</summary>
    void DeleteFile(string relativeUrl);
}
