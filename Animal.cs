using System.ComponentModel.DataAnnotations;

namespace apiCleanPet.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        public string? imagem { get; set; }

    }
}
