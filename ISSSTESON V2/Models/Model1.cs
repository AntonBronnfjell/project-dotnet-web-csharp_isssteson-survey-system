namespace ISSSTESON_V2.Models
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model16")
        {
        }

        public virtual DbSet<Departamentos> Departamentos { get; set; }
        public virtual DbSet<Encuesta> Encuesta { get; set; }
        public virtual DbSet<Fichas> Fichas { get; set; }
        public virtual DbSet<Permisos> Permisos { get; set; }
        public virtual DbSet<Preguntas> Preguntas { get; set; }
        public virtual DbSet<Respuestas> Respuestas { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<Usuarios> Usuarios { get; set; }
        public virtual DbSet<Captura_Respuestas> Captura_Respuestas { get; set; }

        public virtual DbSet<Permiso_Roles> Permiso_Roles { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Departamentos>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Departamentos>()
                .HasMany(e => e.Usuarios)
                .WithRequired(e => e.Departamentos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Encuesta>()
                .HasMany(e => e.Preguntas)
                .WithRequired(e => e.Encuesta)
                .HasForeignKey(e => e.No_Folio)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Fichas>()
                .HasMany(e => e.Captura_Respuestas)
                .WithRequired(e => e.Fichas)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Permisos>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Permisos>()
                .HasMany(e => e.Usuarios)
                .WithMany(e => e.Permisos)
                .Map(m => m.ToTable("Permiso_Usuario").MapLeftKey("ID_permiso").MapRightKey("ID_usuario"));

            modelBuilder.Entity<Preguntas>()
                .HasMany(e => e.Respuestas)
                .WithRequired(e => e.Preguntas)
                .HasForeignKey(e => new { e.No_Folio, e.No_Pregunta })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Roles>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Roles>()
                .HasMany(e => e.Usuarios)
                .WithRequired(e => e.Roles)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.Contraseña)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .HasMany(e => e.Fichas)
                .WithRequired(e => e.Usuarios)
                .WillCascadeOnDelete(false);
        }
    }
}
