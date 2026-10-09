# Quick Reference - Image Storage Feature

## 🚀 Quick Start

### 1. Inject IImageService

```csharp
private readonly IImageService _imageService;

public MyController(IImageService imageService)
{
	_imageService = imageService;
}
```

### 2. Upload an Image

```csharp
var imageUrl = await _imageService.UploadImageAsync(
	file: formFile,
	folderName: "images/products"
);
// Returns: "/images/products/guid-filename.ext"
```

### 3. Delete an Image

```csharp
_imageService.DeleteImage("/images/products/guid-filename.ext");
// Silently ignores if file doesn't exist
```

### 4. Use with ProductService

```csharp
var product = await _productService.CreateProductAsync(
	name: "iPhone 15",
	slug: "iphone-15",
	basePrice: 999m,
	imageFile: uploadedFile,  // Optional
	categoryId: 1
);
// ImageUrl automatically set from uploaded file
```

---

## 📂 File Organization

| File | Location | Purpose |
|------|----------|---------|
| IImageService.cs | `Application/Interfaces/` | Interface/Contract |
| LocalImageService.cs | `Infrastructure/Services/` | Implementation |
| ProductService.cs | `Application/Services/` | Integration |
| Program.cs | Root | DI Registration |

---

## 🎯 Common Tasks

### Create Product Without Image
```csharp
var product = await _productService.CreateProductAsync(
	name: "Product Name",
	slug: "product-slug",
	basePrice: 50m,
	imageFile: null  // Explicitly null
);
```

### Create Product With Image
```csharp
var product = await _productService.CreateProductAsync(
	name: "Product Name",
	slug: "product-slug",
	basePrice: 50m,
	imageFile: Request.Form.Files["imageFile"],
	categoryId: 1
);
```

### Update Product and Replace Image
```csharp
var product = await _productService.UpdateProductAsync(
	id: 123,
	name: "Updated Name",
	slug: "updated-slug",
	basePrice: 75m,
	imageFile: newImageFile  // Old image auto-deleted
);
```

### Display Image in View
```html
@if (!string.IsNullOrEmpty(product.ImageUrl))
{
	<img src="@product.ImageUrl" alt="@product.Name" class="product-image" />
}
```

---

## ⚠️ Error Handling

### In Controller
```csharp
try
{
	var product = await _productService.CreateProductAsync(
		name: model.Name,
		slug: model.Slug,
		basePrice: model.BasePrice,
		imageFile: model.ImageFile
	);
	return Ok(product);
}
catch (ArgumentException ex)
{
	return BadRequest(new { error = "Validation failed: " + ex.Message });
}
catch (InvalidOperationException ex)
{
	return StatusCode(500, new { error = "Upload failed: " + ex.Message });
}
catch (Exception ex)
{
	return StatusCode(500, new { error = "Unexpected error: " + ex.Message });
}
```

---

## 🔍 Testing

### Unit Test Template
```csharp
[TestClass]
public class ImageServiceTests
{
	private Mock<IWebHostEnvironment> _mockEnvironment;
	private LocalImageService _service;

	[TestInitialize]
	public void Setup()
	{
		_mockEnvironment = new Mock<IWebHostEnvironment>();
		_mockEnvironment.Setup(e => e.WebRootPath)
			.Returns(Path.GetTempPath());
		_service = new LocalImageService(_mockEnvironment.Object);
	}

	[TestMethod]
	[ExpectedException(typeof(ArgumentNullException))]
	public async Task UploadImageAsync_WithNullFile_ThrowsException()
	{
		await _service.UploadImageAsync(null, "images/test");
	}
}
```

---

## 📋 Checklist for Integration

- [ ] Verify `app.UseStaticFiles()` in Program.cs
- [ ] Check DI registration in Program.cs
- [ ] Inject `IProductService` in your controller
- [ ] Prepare form with `enctype="multipart/form-data"`
- [ ] Handle IFormFile in controller actions
- [ ] Test file upload locally
- [ ] Verify wwwroot folder has write permissions
- [ ] Set appropriate file size limits
- [ ] Implement file type validation (recommended)

---

## 🐛 Troubleshooting

| Issue | Solution |
|-------|----------|
| "File could not be uploaded" | Check wwwroot permissions |
| Image not visible | Verify relative URL in browser |
| Null reference exception | Ensure IImageService is injected |
| "Access denied" | Check application pool identity (IIS) |
| Empty file uploaded | Validate file size on client |

---

## 🔐 Security Reminders

✅ **Do**:
- Validate file types in controller
- Limit file size (5MB is typical)
- Use GUID-based filenames (already done)
- Keep relative URLs in database (already done)
- Implement authorization checks

❌ **Don't**:
- Trust client-side file type validation
- Store full file paths in database
- Allow direct file path input from users
- Skip size limits
- Allow executable file types

---

## 📊 Performance Notes

- **Async Operations**: Non-blocking file I/O
- **Caching**: Active products cached 10 minutes
- **Memory**: Streamed file operations (no buffering)
- **Concurrency**: Thread-safe FileStream operations

---

## 🔗 Related Files

- `Domain/Entities/Product.cs` - ImageUrl property stored
- `Views/Product/Details.cshtml` - Display image URL
- `appsettings.json` - Connection string config
- `wwwroot/` - Static file storage

---

## 💡 Tips

1. Use `/images/products/` pattern consistently
2. Implement validation middleware for file uploads
3. Add logging for troubleshooting
4. Consider CDN for production images
5. Regular cleanup of orphaned images (implement)

---

**Version**: 1.0  
**Last Updated**: 2024  
