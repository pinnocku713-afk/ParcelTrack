using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ParcelTrack.Validation
{
    public class TrackingCodeAttribute : ValidationAttribute
    {
        public TrackingCodeAttribute()
        {
            ErrorMessage = "Tracking code must look like PT-123456";
        }

        public override bool IsValid(object? value)
        {
            string text = value?.ToString() ?? "";
            if (text == "")
            {
                return true;   // empty is [Required]'s job
            }
            return Regex.IsMatch(text, @"^PT-[0-9]{6}\z");
        }
    }
}