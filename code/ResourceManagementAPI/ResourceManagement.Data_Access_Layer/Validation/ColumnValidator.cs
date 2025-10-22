using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Validation
{
    public class ColumnValidator: ValidationAttribute
    {
       
        
            public Type EntityType { get; set; }

            public ColumnValidator(Type EntityType) : base("value should match existing column")
            {
                this.EntityType = EntityType;

            }
            protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
            {
                if (value != null)
                {
                    var strvalue = value as string;
                    if (!string.IsNullOrEmpty(strvalue) && EntityType.GetProperties().Any(p => p.Name == strvalue))
                    {
                        return ValidationResult.Success;
                    }


                }
                return new ValidationResult(ErrorMessage);
            }
        }

    }

