using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc.Api.DbModel
{
    [Table("pez")]
    public class Pez
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("id_categoria")]
        public int IdCategoria { get; set; }

        // Propiedad de navegación corregida para usar 'id_categoria'
        [ForeignKey("IdCategoria")]
        public virtual CategoriaPez Categoria { get; set; }

        [Column("especie")]
        public string Especie { get; set; }

        [Column("nombre_comun")]
        public string NombreComun { get; set; }

        [Column("color")]
        public string Color { get; set; }

        [Column("edad_meses")]
        public int EdadMeses { get; set; }

        [Column("pecera_asignada")]
        public string PeceraAsignada { get; set; }

        /* CAMPOS DE AUDITORÍA */
        [Column("user_create")]
        public int UserCreate { get; set; }

        [Column("user_update")]
        public int? UserUpdate { get; set; }

        [Column("date_created")]
        public DateTime DateCreated { get; set; }

        // Esta propiedad es la que falta en tu error CS1061
        [Column("date_update")]
        public DateTime? DateUpdate { get; set; }
    }
}