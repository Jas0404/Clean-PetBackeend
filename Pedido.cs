namespace SeuProjetoAPI.Models
{
    public class ClienteDto
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    }

    public class EnderecoDto
    {
        public string Cep { get; set; }
        public string Rua { get; set; }
        public string Numero { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
    }

    public class CartaoDto
    {
        public string Numero { get; set; }
        public string Validade { get; set; }
        public string CVV { get; set; }
    }

    public class PagamentoDto
    {
        public string Metodo { get; set; }
        public CartaoDto Cartao { get; set; }
    }

    public class ItemPedidoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }
    }

    public class PedidoDto
    {
        public ClienteDto Cliente { get; set; }
        public EnderecoDto Endereco { get; set; }
        public PagamentoDto Pagamento { get; set; }
        public List<ItemPedidoDto> Itens { get; set; }
        public int UsuarioId { get; set; }
    }
}
