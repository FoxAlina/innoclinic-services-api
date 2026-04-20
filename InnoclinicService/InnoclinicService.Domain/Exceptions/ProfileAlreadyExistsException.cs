namespace InnoclinicService.Domain.Exceptions;

public class ProfileAlreadyExistsException : Exception
{
    public ProfileAlreadyExistsException() : base("Profile already exists.") { }
}
