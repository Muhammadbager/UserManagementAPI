using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "First name can only contain letters, spaces, hyphens, and apostrophes")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "Last name can only contain letters, spaces, hyphens, and apostrophes")]
        public string LastName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        [RegularExpression(@"^[\+]?[1-9][\d]{0,15}$", ErrorMessage = "Invalid phone number format")]
        public string? PhoneNumber { get; set; }
        
        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-&]+$", ErrorMessage = "Department can only contain letters, numbers, spaces, hyphens, and ampersands")]
        public string? Department { get; set; }
        
        [StringLength(100, ErrorMessage = "Position cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-&]+$", ErrorMessage = "Position can only contain letters, numbers, spaces, hyphens, and ampersands")]
        public string? Position { get; set; }
    }
    
    public class UpdateUserDto
    {
        [StringLength(100, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "First name can only contain letters, spaces, hyphens, and apostrophes")]
        public string? FirstName { get; set; }
        
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "Last name can only contain letters, spaces, hyphens, and apostrophes")]
        public string? LastName { get; set; }
        
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        public string? Email { get; set; }
        
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        [RegularExpression(@"^[\+]?[1-9][\d]{0,15}$", ErrorMessage = "Invalid phone number format")]
        public string? PhoneNumber { get; set; }
        
        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-&]+$", ErrorMessage = "Department can only contain letters, numbers, spaces, hyphens, and ampersands")]
        public string? Department { get; set; }
        
        [StringLength(100, ErrorMessage = "Position cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-&]+$", ErrorMessage = "Position can only contain letters, numbers, spaces, hyphens, and ampersands")]
        public string? Position { get; set; }
        
        public bool? IsActive { get; set; }
    }
}
