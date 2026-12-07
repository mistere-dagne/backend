using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation;

public class ETBAmountAttribute :ValidationAttribute    //every validation must implement this     
{
    protected override ValidationResult? IsValid( object? value, 
    ValidationContext validationContext)
    {
        if(value is null)
            return ValidationResult.Success; //

        if(value is not decimal amount || amount <= 0m)
        {  
            return new ValidationResult("Amount must be greater than zero.");
        } 

        if(decimal.Round(amount,2)!=amount) //after decimal 2 number
        {
            return new ValidationResult("Amount can not have more than two decimal place");
        }
        
        return ValidationResult.Success;
    }
}

// The structure is similar to EthiopianMobileAttribute.
// Both inherit from ValidationAttribute and override IsValid().
// The difference is the validation condition:
// EthiopianMobile uses Regex; EtbAmount uses decimal operations.

//thus i creted my own annotations(custom)