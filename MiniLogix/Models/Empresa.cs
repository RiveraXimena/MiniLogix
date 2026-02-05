using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniLogix.Models
{
    [Table("empresa")]
    public class Empresa
    {
        [Key]
        [Column("id_empresa")]

        [Required]
        public int IdEmpresa { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; }

        [Column("rfc")]
        public string Rfc { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        // Relación 1 a muchos
        public ICollection<Referencia> Referencias { get; set; }
    }
}

