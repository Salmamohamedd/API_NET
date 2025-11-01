namespace Domain.Exceptions.NotFoundExceptions
{
    public sealed class DeliveryMethodNotFoundException : NotFoundException
    {
        public DeliveryMethodNotFoundException(int id) : base($"Delivery Method with id: {id} was not found")
        {
            
        }
    }
}
