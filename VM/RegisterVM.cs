using System.ComponentModel.DataAnnotations;

public class RegisterVM
{
    [Required, EmailAddress]
    public string Email { get; set; } = default!;

    [Required, StringLength(100)]
    public string City { get; set; } = default!;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = default!;

    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = default!;
}

