using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaWed.Models
{
    public class Cerveza
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Ingresa el nombre de la Cerveza")]
        [Display(Name ="Nombre Cerveza")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "Ingresa el % del Alcohol")]
        [Display(Name = "% de Alcohol")]
        public double alcohol{ get; set; }
        [Display(Name = "Estilos")]
        public int idEstilo { get; set; }
        [ForeignKey("idEstilo")]
        public Estilo? Estilo { get; set; }
        [Required(ErrorMessage = "Ingresa el precio de la Cerveza")]
        [Display(Name = "Precio")]
        public double precio { get; set; }
        [Display(Name = "Imagen")]
        public string? Urlimagen {  get; set; }

    }
}
