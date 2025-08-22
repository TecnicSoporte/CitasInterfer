namespace CitasCoperex.Utilidades.Validators
{
    public interface IValidator
    {
        bool HasValidFormat(string value);
        bool IsValid(string value);
    }
}
