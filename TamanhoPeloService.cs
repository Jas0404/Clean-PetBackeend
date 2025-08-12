using apiCleanPet.Models;
using apiCleanPet.Repository.Interfaces;
using apiCleanPet.Service.Interfaces;

namespace apiCleanPet.Service
{
    public class TamanhoPeloService : ITamanhoPeloService
    {
        private readonly ITamanhoPeloRepository _repository;

        public TamanhoPeloService(ITamanhoPeloRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<TamanhoPelo>> GetAll() => _repository.GetAll();
        public Task<TamanhoPelo?> GetById(int id) => _repository.GetById(id);
        public Task CriarAsync(TamanhoPelo tamanho) => _repository.Criar(tamanho);
        public Task<bool> Atualizar(TamanhoPelo tamanho) => _repository.Atualizar(tamanho);
        public Task<bool> Excluir(int id) => _repository.Excluir(id);
    }
}
