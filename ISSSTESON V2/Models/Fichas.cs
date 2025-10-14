namespace ISSSTESON_V2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Fichas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Fichas()
        {
            Captura_Respuestas = new HashSet<Captura_Respuestas>();
        }

        [Key]
        public int ID_Ficha { get; set; }

        public int ID_usuario { get; set; }

        [Column(TypeName = "date")]
        public DateTime? Fecha { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Captura_Respuestas> Captura_Respuestas { get; set; }

        public virtual Usuarios Usuarios { get; set; }
    }
}
