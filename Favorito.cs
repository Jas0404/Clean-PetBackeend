using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apiCleanPet.Models
{
    [Table("favoritos")]
    public class Favorito
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("usuario_id")]
        public int UsuarioId { get; set; }

        [Column("produto_id")]
        public int ProdutoId { get; set; }

        [Column("preco_unitario")]
        public decimal? PrecoUnitario { get; set; }

        [Column("quantidade")]
        public int Quantidade { get; set; }

        [Column("imagem")]
        public string Imagem { get; set; }

        [Column("data_cadastro")]
        public DateTime DataCadastro { get; set; }

        // Relacionamentos opcionais (se existir as classes Usuario e Produto)
        public Usuario Usuario { get; set; }
        public Produto Produto { get; set; }
    }
}
