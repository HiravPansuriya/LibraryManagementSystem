
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.API.Validation
{
    public class NotWhiteSpaceAttribute : ValidationAttribute
    {
        public NotWhiteSpaceAttribute()
        {
            ErrorMessage = "The {0} field cannot contain only whitespace.";
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            if (value is not string text)
                return false;

            return !string.IsNullOrWhiteSpace(text);
        }
    }
}
