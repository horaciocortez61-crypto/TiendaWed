using System.ComponentModel.DataAnnotations;

namespace TiendaWed.Models
{
    public class Estilo
    {
        [Key] 
        public int id { get; set; }
        [Required(ErrorMessage ="Ingresa el nombre del estilo")]
        [Display(Name ="Nombre Estilo")]
        public string nombre { get; set; }
    }
}
