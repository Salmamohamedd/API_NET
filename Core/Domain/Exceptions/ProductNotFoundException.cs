namespace Domain.Exceptions
{
    public class ProductNotFoundException : NotFoundException
    {
        public ProductNotFoundException(int id) : base($"product with id {id} not found.")
        {
            
        }
    }
}
