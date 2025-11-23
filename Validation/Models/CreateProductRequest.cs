using System.ComponentModel.DataAnnotations;
using Validation.Enum;
using Validation.Validaters;

namespace Validation.Models
{
    // This model is used for validating data coming from the controller when creating a product
    public class CreateProductRequest
    {
        // The product name is required (cannot be null or empty)
        [Required(ErrorMessage = "Product Name Is Required")]
        // The product name must be between 3 and 255 characters long
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Product Name Must Be Between 3 and 255 Characters")]
        public string? Name { get; set; }

        // Product description must not exceed 1000 characters
        [StringLength(1_000, ErrorMessage = "Product Description Can't excced 1_000 Charchters.")]
        public string? Description { get; set; }

        // Product SKU (unique code) is required
        [Required(ErrorMessage = "Product SKU Is Required")]
        // The SKU must match the pattern "PRD-xxxxx" where xxxxx = 5 digits
        [RegularExpression(@"^PRD-\d{5}$", ErrorMessage = "SKU Must Be 'PRD-' Followed by 5 digit like 'PRD-XXXXX'")]
        public string? SKU { get; set; }

        // Product price is required
        [Required(ErrorMessage = "Product Price Is Required")]
        // Price must be >= 0.01 (cannot be zero or negative)
        [Range(0.01, double.MaxValue, ErrorMessage = "Price Must Be >= 0.01")]
        public decimal Price { get; set; }

        // Stock quantity is required
        [Required(ErrorMessage = "Stock Quantity Is Required")]
        // Stock must be >= 0 (cannot be negative)
        [Range(0, int.MaxValue, ErrorMessage = "Stock Quantity must be >=0")]
        public int StockQuantity { get; set; }

        // Launch date is required
        //[Required(ErrorMessage = "Launch Date Is Required")]
        // Custom validation: launch date must be today or a future date
        [CustomValidation(typeof(LaunchDateValidater), nameof(LaunchDateValidater.MustBeTodayOrFuture))]
        public DateTime LaunchDate { get; set; }

        // Category must be a valid enum value from ProductCategory
        [EnumDataType(typeof(ProductCategory), ErrorMessage = "Invalid Product Category")]
        public ProductCategory Category { get; set; }

        // Image URL must be a valid URL format
        [Url(ErrorMessage = "ImageUrl Must Be A Valid URL")]
        public string? ImageUrl { get; set; }

        // Product weight must be between 0.01 and 1000
        [Range(0.01, 1_000, ErrorMessage = "Weight Must Be Between 0.01 and 1_000")]
        public decimal Weight { get; set; }

        // Warranty period must be between 0 and 36 months
        [Range(0, 36, ErrorMessage = "Warrant Period Must Be Between 0 and 36 Months")]
        // Custom validation: must be one of (12, 24, 36)
        [CustomValidation(typeof(WarrantyValidater), nameof(WarrantyValidater.MustBe12_24_36))]
        public int WarrantPeriodMonths { get; set; }

        // Indicates if the product can be returned
        // If true → ReturnPolicyDescription must have a value
        public bool IsReturnable { get; set; }

        // This validation works only if IsReturnable = true
        // If product is returnable, ReturnPolicyDescription becomes required
        [RequiredIf("IsReturnable", true, ErrorMessage = "Return Policy Description Is Required if The Product is Returnable")]
        public string? ReturnPolicyDescription { get; set; }

        // Product can have tags, but maximum allowed tags = 5
        [MaxLength(5, ErrorMessage = "A Maxximum 5 tags Is allowed.")]
        public List<string> Tags { get; set; } = new List<string>();
    }
}

