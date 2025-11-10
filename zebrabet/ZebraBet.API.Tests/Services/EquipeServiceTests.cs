using ZebraBet.API.Models;
using ZebraBet.API.Repositories.Interfaces;
using ZebraBet.API.Services;
using NSubstitute;
using Xunit;

namespace ZebraBet.API.Tests.Services
{
    public class EquipeServiceTests
    {
        private readonly IEquipeRepository _equipeRepository;
        private readonly IEstadoRepository _estadoRepository;
        private readonly EquipeService _service;

        public EquipeServiceTests()
        {
            _equipeRepository = Substitute.For<IEquipeRepository>();
            _estadoRepository = Substitute.For<IEstadoRepository>();
            _service = new EquipeService(_equipeRepository, _estadoRepository);
        }

        [Fact]
        public async Task ObterTodos_DeveRetornarListaDeEquipesOrdenadasPorSiglaEstadoENome()
        {
            // Arrange
            var lista = new List<Equipe>
            {
                new Equipe(1, "São Paulo", "SP"),
                new Equipe(2, "Flamengo", "RJ"),
                new Equipe(3, "Corinthians", "SP"),
                new Equipe(4, "Vasco", "RJ")
            };
            _equipeRepository.ObterTodosAsync().Returns(lista);

            // Act
            var resultado = await _service.ObterTodosAsync();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(4, resultado.Count);
            // Deve estar ordenado por SiglaEstado (RJ antes de SP) e depois por Nome
            Assert.Equal("Flamengo", resultado[0].Nome);
            Assert.Equal("RJ", resultado[0].SiglaEstado);
            Assert.Equal("Vasco", resultado[1].Nome);
            Assert.Equal("RJ", resultado[1].SiglaEstado);
            Assert.Equal("Corinthians", resultado[2].Nome);
            Assert.Equal("SP", resultado[2].SiglaEstado);
            Assert.Equal("São Paulo", resultado[3].Nome);
            Assert.Equal("SP", resultado[3].SiglaEstado);
        }

        [Fact]
        public async Task ObterPorId_DeveRetornarEquipeSeExistir()
        {
            // Arrange
            var equipe = new Equipe(1, "Flamengo", "RJ");
            _equipeRepository.ObterPorIdAsync(1).Returns(equipe);

            // Act
            var resultado = await _service.ObterPorIdAsync(1);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(equipe, resultado);
        }

        [Fact]
        public async Task Adicionar_DeveChamarRepositorio()
        {
            // Arrange
            var estado = new Estado(1, "Rio de Janeiro", "RJ");
            var equipe = new Equipe(1, "Flamengo", "RJ");
            _estadoRepository.BuscarPorSiglaAsync("RJ").Returns(estado);
            _equipeRepository.BuscarPorEstadoAsync("RJ").Returns(new List<Equipe>());

            // Act
            await _service.AdicionarAsync(equipe);

            // Assert
            await _equipeRepository.Received(1).AdicionarAsync(equipe);
        }

        [Fact]
        public async Task Adicionar_DeveLancarExcecao_SeSiglaEstadoNaoExistir()
        {
            // Arrange
            var equipe = new Equipe(1, "Flamengo", "RJ");
            _estadoRepository.BuscarPorSiglaAsync("RJ").Returns((Estado?)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.AdicionarAsync(equipe));
            Assert.Contains("Sigla de estado", ex.Message);
        }

        [Fact]
        public async Task Adicionar_DeveLancarExcecao_SeEquipeComMesmoNomeJaExisteNoEstado()
        {
            // Arrange
            var estado = new Estado(1, "Rio de Janeiro", "RJ");
            var equipeExistente = new Equipe(1, "Flamengo", "RJ");
            var equipeNova = new Equipe(2, "Flamengo", "RJ");
            _estadoRepository.BuscarPorSiglaAsync("RJ").Returns(estado);
            _equipeRepository.BuscarPorEstadoAsync("RJ").Returns(new List<Equipe> { equipeExistente });

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.AdicionarAsync(equipeNova));
            Assert.Contains("Já existe uma equipe", ex.Message);
        }

        [Fact]
        public async Task Atualizar_DeveChamarRepositorio()
        {
            // Arrange
            var equipe = new Equipe(1, "Flamengo", "RJ");
            _equipeRepository.AtualizarAsync(equipe).Returns(true);

            // Act
            var resultado = await _service.AtualizarAsync(equipe);

            // Assert
            Assert.True(resultado);
            await _equipeRepository.Received(1).AtualizarAsync(equipe);
        }
    }
}
