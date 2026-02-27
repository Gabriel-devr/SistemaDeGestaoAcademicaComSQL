using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeGestaoAcademica.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Data.Mappings
{
    internal class NotaMap : IEntityTypeConfiguration<Nota>
    {
        public void Configure(EntityTypeBuilder<Nota> builder)
        {
            builder.ToTable("Aluno");

            builder.HasKey("Id");

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            builder.HasOne(x => x.Aluno)
                .WithMany(x => x.Notas)
                .HasForeignKey(x => x.AlunoId)
                .HasConstraintName("FK_Aluno_Nota")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
