using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc.Api.DbModel
{
    [Table("categoria_pez")]
    public class CategoriaPez
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("codigo")]
        public string Codigo { get; set; }

        [Column("nombre_categoria")]
        public string NombreCategoria { get; set; }

        /* CAMPOS DE AUDITORÍA */
        [Column("user_create")]
        public int UserCreate { get; set; }

        [Column("user_update")]
        public int? UserUpdate { get; set; }

        [Column("date_created")]
        public DateTime? DateCreated { get; set; }

        [Column("date_update")]
        public DateTime? DateUpdate { get; set; }
    }
}