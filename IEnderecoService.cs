namespace apiCleanPet.Service.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using global::apiCleanPet.Models.apiCleanPet.Models;

    namespace apiCleanPet.Service.Interfaces
    {
        public interface IEnderecoService
        {
            Task<IEnumerable<Endereco>> ObterTodosAsync();
            Task<Endereco?> ObterPorIdAsync(int id);
            Task AdicionarAsync(Endereco endereco);
            Task AtualizarAsync(Endereco endereco);
            Task RemoverAsync(int id);
        }
    }


}
