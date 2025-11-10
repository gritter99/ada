using ZebraBet.API.Models;
using ZebraBet.API.Repositories.Interfaces;
using ZebraBet.API.Services.Interfaces;

namespace ZebraBet.API.Services
{
    public class EquipeService : IEquipeService
    {
        private readonly IEquipeRepository _repo;
        private readonly IEstadoRepository _estadoRepo;

        public EquipeService(IEquipeRepository repo, IEstadoRepository estadoRepo)
        {
            _repo = repo;
            _estadoRepo = estadoRepo;
        }

        public async Task<List<Equipe>> ObterTodosAsync()
        {
            var equipes = await _repo.ObterTodosAsync();
            return equipes.OrderBy(e => e.SiglaEstado).ThenBy(e => e.Nome).ToList();
        }

        public Task<Equipe?> ObterPorIdAsync(int id)
            => _repo.ObterPorIdAsync(id);

        public async Task AdicionarAsync(Equipe equipe)
        {
            // Validar se a sigla fornecida está associada a algum estado
            var estado = await _estadoRepo.BuscarPorSiglaAsync(equipe.SiglaEstado);
            if (estado == null)
                throw new ArgumentException($"Sigla de estado '{equipe.SiglaEstado}' não existe.");

            // Validar se já existe uma equipe com o mesmo nome para a mesma sigla
            var equipesExistentes = await _repo.BuscarPorEstadoAsync(equipe.SiglaEstado);
            if (equipesExistentes.Any(e => e.Nome.Equals(equipe.Nome, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Já existe uma equipe com o nome '{equipe.Nome}' para o estado '{equipe.SiglaEstado}'.");

            await _repo.AdicionarAsync(equipe);
        }

        public Task<bool> AtualizarAsync(Equipe equipe)
            => _repo.AtualizarAsync(equipe);

        public Task<bool> RemoverAsync(int id)
            => _repo.RemoverAsync(id);
    }
}
