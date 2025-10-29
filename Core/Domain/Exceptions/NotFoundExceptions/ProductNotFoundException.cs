namespace Domain.Exceptions.NotFoundExceptions
{
    public sealed class ProductNotFoundException : NotFoundException
    {
        public ProductNotFoundException(int id) : base($"product with id {id} not found.")
        {
            
        }
    }
}
