## Local Image Storage Feature - Implementation Guide

### Overview
This document describes the local image storage feature for the SPEEDYPHONEFIX.v2 ASP.NET Core application. Images are saved to the `wwwroot` folder with relative URLs stored in the database.

### Architecture

#### 1. **IImageService Interface** (Application Layer)
Location: `Application/Interfaces/IImageService.cs`

Defines the contract for image operations:
```csharp
public interface IImageService
{
	Task<string?> UploadImageAsync(IFormFile file, string folderName);
	void DeleteImage(string imageUrl);
}
```

#### 2. **LocalImageService Implementation** (Infrastructure Layer)
Location: `Infrastructure/Services/LocalImageService.cs`

Implements the IImageService contract with:
- **Async file upload** using FileStream for efficient I/O
- **Unique filename generation** using GUID + original extension
- **Directory creation** with automatic folder generation
- **Security measures** including directory traversal prevention
- **Comprehensive error handling** with detailed exception messages
- **Silent deletion** to prevent cleanup operations from failing

#### 3. **Dependency Injection**
Registered in `Program.cs`:
```csharp
builder.Services.AddScoped<IImageService, SPEEDYPHONEFIX.v2.Infrastructure.Services.LocalImageService>();
```

#### 4. **ProductService Integration**
Enhanced with image handling capabilities:
- `CreateProductAsync()` - Creates a product with optional image upload
- `UpdateProductAsync()` - Updates product with optional image replacement and deletion of old images

### Usage Examples

#### Creating a Product with Image Upload

**In a Controller:**
```csharp
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
	private readonly IProductService _productService;

	public ProductsController(IProductService productService)
	{
		_productService = productService;
	}

	[HttpPost("create")]
	public async Task<IActionResult> CreateProduct([FromForm] CreateProductDto dto)
	{
		try
		{
			var product = await _productService.CreateProductAsync(
				name: dto.Name,
				description: dto.Description,
				slug: dto.Slug,
				basePrice: dto.BasePrice,
				imageFile: dto.ImageFile,  // Optional: IFormFile from HTTP request
				categoryId: dto.CategoryId,
				subCategoryId: dto.SubCategoryId,
				isActive: dto.IsActive
			);

			return Ok(new { message = "Product created successfully", product });
		}
		catch (Exception ex)
		{
			return BadRequest(new { error = ex.Message });
		}
	}
}
```

**DTO Example:**
```csharp
public class CreateProductDto
{
	public string Name { get; set; } = string.Empty;
	public string? Description { get; set; }
	public string Slug { get; set; } = string.Empty;
	public decimal BasePrice { get; set; }
	public IFormFile? ImageFile { get; set; }
	public int? CategoryId { get; set; }
	public int? SubCategoryId { get; set; }
	public bool IsActive { get; set; } = true;
}
```

**Razor Pages Form Example:**
```html
<form method="post" enctype="multipart/form-data">
	<div class="form-group">
		<label for="Name">Product Name</label>
		<input type="text" id="Name" name="Name" class="form-control" required />
	</div>

	<div class="form-group">
		<label for="Description">Description</label>
		<textarea id="Description" name="Description" class="form-control"></textarea>
	</div>

	<div class="form-group">
		<label for="Slug">URL Slug</label>
		<input type="text" id="Slug" name="Slug" class="form-control" required />
	</div>

	<div class="form-group">
		<label for="BasePrice">Base Price</label>
		<input type="decimal" id="BasePrice" name="BasePrice" class="form-control" required />
	</div>

	<div class="form-group">
		<label for="ImageFile">Product Image</label>
		<input type="file" id="ImageFile" name="ImageFile" class="form-control" accept="image/*" />
	</div>

	<button type="submit" class="btn btn-primary">Create Product</button>
</form>
```

#### Updating a Product with Image Replacement

```csharp
[HttpPost("update/{id}")]
public async Task<IActionResult> UpdateProduct(long id, [FromForm] UpdateProductDto dto)
{
	try
	{
		var updatedProduct = await _productService.UpdateProductAsync(
			id: id,
			name: dto.Name,
			description: dto.Description,
			slug: dto.Slug,
			basePrice: dto.BasePrice,
			imageFile: dto.ImageFile,  // Optional: null keeps existing image
			categoryId: dto.CategoryId,
			subCategoryId: dto.SubCategoryId,
			isActive: dto.IsActive
		);

		return Ok(new { message = "Product updated successfully", product = updatedProduct });
	}
	catch (Exception ex)
	{
		return BadRequest(new { error = ex.Message });
	}
}
```

#### Direct Image Upload/Deletion

For scenarios where you need to handle images separately:

```csharp
[HttpPost("upload-image")]
public async Task<IActionResult> UploadImage([FromForm] IFormFile file)
{
	try
	{
		var imageUrl = await _imageService.UploadImageAsync(file, "images/products");
		return Ok(new { imageUrl });
	}
	catch (Exception ex)
	{
		return BadRequest(new { error = ex.Message });
	}
}

[HttpDelete("delete-image")]
public IActionResult DeleteImage([FromQuery] string imageUrl)
{
	_imageService.DeleteImage(imageUrl);
	return Ok(new { message = "Image deleted successfully" });
}
```

### File Storage Structure

Images are stored in a predictable structure within `wwwroot`:

```
wwwroot/
├── images/
│   ├── products/
│   │   ├── a1b2c3d4-e5f6-47a8-b9c0-d1e2f3a4b5c6.jpg
│   │   ├── f7g8h9i0-j1k2-43l4-m5n6-o7p8q9r0s1t2.jpg
│   │   └── ...
│   ├── categories/
│   │   └── ...
│   └── repairs/
│       └── ...
```

**Relative URLs stored in database:**
- `/images/products/a1b2c3d4-e5f6-47a8-b9c0-d1e2f3a4b5c6.jpg`
- `/images/products/f7g8h9i0-j1k2-43l4-m5n6-o7p8q9r0s1t2.jpg`

### Error Handling

#### Upload Errors

| Exception | Cause | Action |
|-----------|-------|--------|
| `ArgumentNullException` | File or folderName is null | Validate form input before submission |
| `InvalidOperationException` | File is empty or directory creation fails | Check file size and application permissions |
| `UnauthorizedAccessException` | Application lacks write permissions to wwwroot | Verify IIS/Kestrel identity has appropriate permissions |
| `DirectoryNotFoundException` | Invalid wwwroot configuration | Check IWebHostEnvironment setup |
| `IOException` | File in use by another process | Retry operation or check file locking |

#### Deletion Behavior

- **File not found**: Silently ignored (no exception)
- **Permission denied**: Silently ignored (prevents cleanup failures)
- **Directory traversal attempt**: Path validation prevents access outside wwwroot
- **Invalid paths**: Caught and ignored in try-catch block

### Security Considerations

1. **Directory Traversal Prevention**: The `DeleteImage` method validates that file paths remain within wwwroot
2. **File Type Validation**: Consider implementing in your controller or middleware
3. **File Size Limits**: Implement maxFileSize validation in controllers
4. **Filename Safety**: GUID-based naming prevents conflicts and execution attacks
5. **Access Control**: Implement authorization checks in your controllers

Example file type validation:
```csharp
private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

private bool IsValidImageFile(IFormFile file)
{
	var extension = Path.GetExtension(file.FileName).ToLower();
	return AllowedImageExtensions.Contains(extension) && file.Length > 0 && file.Length <= 5 * 1024 * 1024; // 5 MB
}
```

### Performance Optimization

1. **Async Operations**: File uploads use async FileStream for non-blocking I/O
2. **Product Caching**: Active products are cached for 10 minutes with 5-minute sliding expiration
3. **Cache Invalidation**: Image operations invalidate product cache automatically
4. **Memory Efficiency**: Images are streamed, not loaded into memory completely

### Testing

#### Unit Test Example

```csharp
[TestClass]
public class ImageServiceTests
{
	private LocalImageService _imageService;
	private Mock<IWebHostEnvironment> _mockEnvironment;

	[TestInitialize]
	public void Setup()
	{
		_mockEnvironment = new Mock<IWebHostEnvironment>();
		_mockEnvironment.Setup(e => e.WebRootPath)
			.Returns(Path.Combine(Path.GetTempPath(), "test_wwwroot"));
		_imageService = new LocalImageService(_mockEnvironment.Object);
	}

	[TestMethod]
	[ExpectedException(typeof(ArgumentNullException))]
	public async Task UploadImageAsync_WithNullFile_ThrowsArgumentNullException()
	{
		// Arrange
		IFormFile nullFile = null;

		// Act
		await _imageService.UploadImageAsync(nullFile, "images/products");

		// Assert is handled by ExpectedException
	}
}
```

### Troubleshooting

#### "Access denied when writing to directory"
- Ensure the application has write permissions to the wwwroot folder
- For IIS: Check application pool identity permissions
- For Kestrel: Verify the process identity has folder access

#### "Uploaded file is empty"
- Validate file upload in client-side code
- Check form encoding (`enctype="multipart/form-data"`)
- Verify IFormFile is properly bound in controller

#### Files not appearing in wwwroot
- Ensure `app.UseStaticFiles()` is called in Program.cs (already configured)
- Check folder structure with file explorer
- Verify relative URLs are correctly formatted

### Extending the Feature

#### Adding Image Validation

```csharp
public interface IImageValidationService
{
	bool IsValidImage(IFormFile file);
	string[] AllowedExtensions { get; }
	long MaxFileSize { get; }
}

public class ImageValidationService : IImageValidationService
{
	public string[] AllowedExtensions => new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
	public long MaxFileSize => 5 * 1024 * 1024; // 5 MB

	public bool IsValidImage(IFormFile file)
	{
		if (file == null || file.Length == 0)
			return false;

		var extension = Path.GetExtension(file.FileName).ToLower();
		return AllowedExtensions.Contains(extension) && file.Length <= MaxFileSize;
	}
}
```

#### Adding Image Resizing

Consider integration with libraries like `ImageSharp` or `ImageMagick` for thumbnail generation.

---

**Last Updated**: 2024
**Version**: 1.0
