using System.ComponentModel.DataAnnotations;

namespace AlugaAPI.Model
{
    public class Motos
    {
        [Key]
        public string Identificador { get; set; }   // moto123

        [Required]
        public string Placa { get; set; }           // ABC1234

        [Required]
        public string Modelo { get; set; }          // Honda CG 160

        [Required]
        public int Ano { get; set; }                // 2022
    }
}

