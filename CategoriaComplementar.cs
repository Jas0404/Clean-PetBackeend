using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SeuNamespace.Models
{
    [Table("categorias_complementares")]
    public class CategoriaComplementar
    {
        [Key]
        [Column("id_categoria_complementar")]
        public int Id { get; set; }

        [Required]
        [Column("nome_categoria_complementar")]
        [MaxLength(150)]
        public string Nome { get; set; }

        [Required]
        [Column("id_sub_categoriai")]
        public int SubCategoriaId { get; set; }

        [ForeignKey("SubCategoriaId")]
        [Column("id_sub_categoria")]
        public virtual SubCategoria SubCategoria { get; set; }

    }
}
