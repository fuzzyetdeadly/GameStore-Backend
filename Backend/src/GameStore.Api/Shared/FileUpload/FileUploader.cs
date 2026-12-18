namespace GameStore.Api.Shared.FileUpload;

public class FileUploader(
    IWebHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor
)
{
    public async Task<FileUploadResult> UploadFileAsync(IFormFile file, string folder)
    {
        var result = new FileUploadResult();

        // Handle fail fast scenarios
        // Invalid file
        if(file == null || file.Length == 0)
        {
            result.IsSuccess = false;
            result.ErrorMessage = "No file uploaded";

            return result;
        }

        // Disallow > 10Mb
        if(file.Length > 10 * 1024 * 1024)
        {
            result.IsSuccess = false;
            result.ErrorMessage = "File too large (must be < 10Mb)";

            return result;
        }

        // Valid extension (handle lowercase for easier match)
        var allowedExtensions = new[]{".jpg", ".jpeg", ".png"};
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if(string.IsNullOrEmpty(fileExtension) || !allowedExtensions.Contains(fileExtension))
        {
            result.IsSuccess = false;
            result.ErrorMessage = "Unsupported file type (must be *.jpg, *.jpeg or *.png)";

            return result;
        }

        // Determine the upload folder based relative to www root subfolder
        var uploadFolder = Path.Combine(environment.ContentRootPath, folder);

        if(!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        // Build a safe file path (prevent file name conflicts with multiple same name files)
        var safeFileName = $"{Guid.NewGuid()}{fileExtension}";
        var fullPath = Path.Combine(uploadFolder, safeFileName);

        using var stream = new FileStream(fullPath, FileMode.Create);

        await file.CopyToAsync(stream);

        // Derive fileUrl based on HttpContext scheme and host, folder, and file name
        var httpContext = httpContextAccessor.HttpContext;
        var fileUrl = $"{httpContext?.Request.Scheme}://{httpContext?.Request.Host}/{folder}/{safeFileName}";
        
        // Update result and return
        result.IsSuccess = true;
        result.FileUrl = fileUrl;

        return result;
    }
}
