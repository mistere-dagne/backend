namespace AddisEats.Api.Common;

public record Error(     //we created this bc we said we needed to return z error in an object          //also we can put in another file / separate
    string Code,   //ie 409(:buisness conflict eg:cancelling an already delivered object) or 422(:unprocessable input eg : )
    string Message,
    int Status
);

public class Result<T>
{
    public T? Value { get; init;} //nullable //T:anything
    
    public Error? Error { get; init;}
    
    public bool IsSuccess => Error is null;
    
    //2 member methods for result class //do like a setter fun remember in py  //then what r z above, variables??

    public static Result<T> Ok(T value) 
        => new(){ Value = value};

    public static Result<T> Fail(
        string code,
        string message,
        int status

     ) => new()
     { 
        Error = new Error(code, message, status)
     };

     //thus when we call Result: either we say ok and pass obj or Fail and pass 3 thingsb 
}   
//next lets go to order service to actually do our validation

/*concept of this file :

since now we did validation (ie input related), now time for buisness rule related error management
* Validation vs error handling vs exception handling

for eg if a wrong id - we can't catch it from the data but - when service/ databse checking is then we'll know 

422&409
vs (404- not found & 400- validation errors we returned above)

we need to return a proper response in this case 
thus need an oobject to return success or error 
*/