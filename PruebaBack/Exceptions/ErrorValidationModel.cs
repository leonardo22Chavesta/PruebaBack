using PruebaBack.Exceptions;

namespace PruebaBack.Exceptions
{
    public class ErrorValidationModel : ErrorModel
    {
        public string? FieldName { get; set; }
    }
}
