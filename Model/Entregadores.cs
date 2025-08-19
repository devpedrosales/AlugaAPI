using System.ComponentModel.DataAnnotations;

namespace AlugaAPI.Model
{
    public class Entregadores
    {
        [Key]
        public string Identificador { get; set; }  // entregador123

        [Required]
        public string Nome { get; set; }           // João da Silva

        [Required]
        [MaxLength(14)]
        public string Cpf { get; set; }            // 12345678901234

        [Required]
        public DateTime DataNascimento { get; set; }  // 1990-01-01T00:00:00Z

        [Required]
        public string NumeroCnh { get; set; }      // 12345678900

        [Required]
        public string TipoCnh { get; set; }        // A, B, AB...

        public string ImagemCnh { get; set; }      // base64string
    }
}


