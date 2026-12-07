using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

public class EthiopianMobileAttribute: ValidationAttribute //inherits from default class/ built in 
{
    private static readonly Regex Pattern =  //regex -advanced type imported from using .RegularExpressions
        new(@"^(?:\+251|0)(?:9|7)\d{8}$",
        RegexOptions.Compiled); // takes 2 things : z expression and _?
        // ^ = starts with , ?$ = and? , ?: = take the next thing as a block , \ = when using special chax always put this , | = or , folowed by 9 or 7 , then 8 digits, $ = marks z end 

    
    public EthiopianMobileAttribute() //constructor
    {
        ErrorMessage =  "Enter a valid Ethiopian mobile number."; 
        //ErrorMessage is a field inherited from ValidationAttribute - but for my case instead of z deafult error message , this what i wrote will be sent  //i set it here bc its permanent data?
    }

    protected override ValidationResult? IsValid(  //IsValid is being overrided //from default/validation attribute - it returns same thing but the inside operations editing them /writting our own logics
        object? value, ValidationContext validationContext
    )
    {
        if (value is null) //value is what is passed / in this case z phone number
            return ValidationResult.Success; //passes //even if null , on the dto the annotation we put will prevent it
            //bc * required is responsible for empty values  
        
        if (value is not string phone || !Pattern.IsMatch(phone))
        {
            return new ValidationResult(ErrorMessage);  //dont pass and shows err message
        }

        return ValidationResult.Success;
    }

}