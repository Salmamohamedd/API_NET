namespace Domain.Entities
{
    public class BaseEntity<TKey> // Generic class => specify pk type
    {
        public TKey Id { get; set; }
    }
}
