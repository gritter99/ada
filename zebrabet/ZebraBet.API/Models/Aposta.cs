using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZebraBet.API.Models
{
    public class Aposta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Partida é obrigatória.")]
        public int PartidaId { get; set; }

        [Required(ErrorMessage = "Usuário é obrigatório.")]
        public int UsuarioId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Palpite de gols da equipe visitante não pode ser menor que zero.")]
        public int GolsVisitante { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Palpite de gols da equipe mandante não pode ser menor que zero.")]
        public int GolsMandante { get; set; }

        [Required(ErrorMessage = "Data da aposta é obrigatória.")]
        public DateTime DataAposta { get; set; }

        [ForeignKey(nameof(PartidaId))]
        public Partida? Partida { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public Usuario? Usuario { get; set; }

        public Aposta() { }

        public Aposta(int id, int partidaId, int usuarioId, int golsVisitante, int golsMandante, DateTime dataAposta)
        {
            Id = id;
            PartidaId = partidaId;
            UsuarioId = usuarioId;
            GolsVisitante = golsVisitante;
            GolsMandante = golsMandante;
            DataAposta = dataAposta;

            Validate();
        }

        private void Validate()
        {
            if (PartidaId <= 0)
                throw new ArgumentException("Partida é obrigatória.", nameof(PartidaId));

            if (UsuarioId <= 0)
                throw new ArgumentException("Usuário é obrigatório.", nameof(UsuarioId));

            if (GolsVisitante < 0)
                throw new ArgumentException("Palpite de gols da equipe visitante não pode ser menor que zero.", nameof(GolsVisitante));

            if (GolsMandante < 0)
                throw new ArgumentException("Palpite de gols da equipe mandante não pode ser menor que zero.", nameof(GolsMandante));

            // Apostas não podem ser feitas no passado, mas podem ser agendadas para até uma semana no futuro
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            var dataApostaDate = DateOnly.FromDateTime(DataAposta);
            var diasDiferenca = (dataApostaDate.ToDateTime(TimeOnly.MinValue) - hoje.ToDateTime(TimeOnly.MinValue)).Days;

            if (diasDiferenca < 0)
                throw new ArgumentException("Apostas não podem ser feitas no passado.", nameof(DataAposta));

            if (diasDiferenca > 7)
                throw new ArgumentException("Apostas podem ser agendadas para até uma semana no futuro.", nameof(DataAposta));
        }
    }
}

