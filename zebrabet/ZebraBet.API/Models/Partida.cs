using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZebraBet.API.Models
{
    public class Partida
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Equipe visitante é obrigatória.")]
        public int EquipeVisitanteId { get; set; }

        [Required(ErrorMessage = "Equipe mandante é obrigatória.")]
        public int EquipeMandanteId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Gols da equipe visitante não podem ser menores que zero.")]
        public int GolsVisitante { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Gols da equipe mandante não podem ser menores que zero.")]
        public int GolsMandante { get; set; }

        [Required(ErrorMessage = "Data da partida é obrigatória.")]
        public DateTime DataPartida { get; set; }

        [ForeignKey(nameof(EquipeVisitanteId))]
        public Equipe? EquipeVisitante { get; set; }

        [ForeignKey(nameof(EquipeMandanteId))]
        public Equipe? EquipeMandante { get; set; }

        public Partida() { }

        public Partida(int id, int equipeVisitanteId, int equipeMandanteId, int golsVisitante, int golsMandante, DateTime dataPartida)
        {
            Id = id;
            EquipeVisitanteId = equipeVisitanteId;
            EquipeMandanteId = equipeMandanteId;
            GolsVisitante = golsVisitante;
            GolsMandante = golsMandante;
            DataPartida = dataPartida;

            Validate();
        }

        private void Validate()
        {
            if (EquipeVisitanteId <= 0)
                throw new ArgumentException("Equipe visitante é obrigatória.", nameof(EquipeVisitanteId));

            if (EquipeMandanteId <= 0)
                throw new ArgumentException("Equipe mandante é obrigatória.", nameof(EquipeMandanteId));

            if (GolsVisitante < 0)
                throw new ArgumentException("Gols da equipe visitante não podem ser menores que zero.", nameof(GolsVisitante));

            if (GolsMandante < 0)
                throw new ArgumentException("Gols da equipe mandante não podem ser menores que zero.", nameof(GolsMandante));

            // A partida deve ser cadastrada com, no mínimo, um dia de antecedência
            // Considerando apenas data, não horas
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            var dataPartidaDate = DateOnly.FromDateTime(DataPartida);
            var diasAntecedencia = (dataPartidaDate.ToDateTime(TimeOnly.MinValue) - hoje.ToDateTime(TimeOnly.MinValue)).Days;

            if (diasAntecedencia < 1)
                throw new ArgumentException("A partida deve ser cadastrada com, no mínimo, um dia de antecedência.", nameof(DataPartida));
        }
    }
}

