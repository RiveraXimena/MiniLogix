using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniLogix.Models
{
    [Table("referencia")]
    public class Referencia
    {
        [Key]
        [Column("id_referencia")]
        public int IdReferencia { get; set; }

        [Column("numero_referencia")]
        public string NumeroReferencia { get; set; }

        [Column("aduana")]
        public string Aduana { get; set; }

        [Column("tipo_trafico")]
        public string TipoTrafico { get; set; }

        [Column("estatus")]
        public string Estatus { get; set; }

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; }

        // FK
        [Column("id_empresa")]
        public int? IdEmpresa { get; set; }

        // Navegación
        [ForeignKey("IdEmpresa")]
        public Empresa Empresa { get; set; }
    }
}


