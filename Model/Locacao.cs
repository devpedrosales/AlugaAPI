using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlugaAPI.Model
{
    public class Locacao
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EntregadorId { get; set; }

        [ForeignKey("EntregadorId")]
        public Entregadores Entregador { get; set; }

        [Required]
        public string MotoId { get; set; }

        [ForeignKey("MotoId")]
        public Motos Moto { get; set; }

        [Required]
        public DateTime DataInicio { get; set; } = DateTime.Now;

        public DateTime? DataTermino { get; set; }

        [Required]
        public DateTime DataPrevisaoTermino { get; set; }

        [Required]
        public int Plano { get; set; }
    }
}

