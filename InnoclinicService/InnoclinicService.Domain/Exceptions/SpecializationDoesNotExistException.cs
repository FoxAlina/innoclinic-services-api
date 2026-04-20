namespace InnoclinicService.Domain.Exceptions;

public class SpecializationDoesNotExistException : Exception
{
    public SpecializationDoesNotExistException():base("Specialization does not exist.") { }
}
