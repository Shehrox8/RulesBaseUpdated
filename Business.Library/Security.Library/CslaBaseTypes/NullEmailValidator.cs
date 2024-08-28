using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security.BusinessLibrary.CslaBaseTypes
{

    public class NullEmailValidator : ValidationAttribute
    {
     /*   public string AllowedDomain { get; set; }

        protected override ValidationResult IsValid(object value,
            ValidationContext validationContext)
        {
            string[] strings = value.ToString().Split('@');
            if (strings[1].ToUpper() == AllowedDomain.ToUpper())
            {
                return null;
            }

            return new ValidationResult($"Domain must be {AllowedDomain}",
            new[] { validationContext.MemberName });
        }*/

        protected override ValidationResult IsValid(object value,
      ValidationContext validationContext)
        {
            string[] strings = value.ToString().Split('@');
            if (value.ToString() == string.Empty || strings.Count()>1)
            {
                return null;
            }
            else
            {
                return new ValidationResult($"Email must be in Correct Format",
             new[] { validationContext.MemberName });
            }
        }

    }
}
