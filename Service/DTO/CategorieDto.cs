namespace Service.DTO
{
    public class CategorieDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int NombreArticles { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategorieCreateDto
    {
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class CategorieUpdateDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
