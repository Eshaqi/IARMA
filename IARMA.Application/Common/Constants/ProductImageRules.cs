
namespace IARMA.Application.Common.Constants;

public class ProductImageRules
{
    public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
    public const int MinImages = 1;
    public const int MaxImages = 5;
    public const long MaxFileSizeBytes = 2 * 1024 * 1024;
}
