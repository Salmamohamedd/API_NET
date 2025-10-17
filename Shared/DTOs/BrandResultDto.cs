namespace Shared.DTOs
{
    public record BrandResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
