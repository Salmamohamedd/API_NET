namespace Domain.Exceptions.NotFoundExceptions
{
    public class UserNotFoundException : NotFoundException
    {
        public UserNotFoundException(string userEmail)
            : base($"User with email {userEmail} was not found")
        {
        }
    
    }
}
