namespace Domain.Exceptions.NotFoundExceptions
{
    public sealed class OrderNotFoundException : NotFoundException
    {
        public OrderNotFoundException(Guid id) : base($"Order with id: {id} was not found")
        {

        }
    }
}
