using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeGestaoAcademica.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Data.Mappings
{
    internal class AlunoMap : IEntityTypeConfiguration<Aluno>
    {
        public void Configure(EntityTypeBuilder<Aluno> builder)
        {
            builder.ToTable("Aluno");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            builder.Property(x => x.Nome)
                .IsRequired()
                .HasColumnName("Nome")
                .HasColumnType("VARCHAR")
                .HasMaxLength(80);

            builder.Property(x => x.CPF)
                .IsRequired()
                .HasColumnName("CPF")
                .HasColumnType("VARCHAR")
                .HasMaxLength(14);

            builder.Property(x => x.Matricula)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            builder.Property(x => x.DataDeNascimento)
                .IsRequired()
                .HasColumnName("Data De Nascimento")
                .HasColumnType("DATETIME");

            builder.HasMany(x => x.Disciplinas)
                .WithOne(x => x.Aluno)
                .HasForeignKey(x => x.AlunoId)
                .HasConstraintName("FK_Disciplinas_Aluno")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Notas)
                .WithOne(x => x.Aluno)
                .HasForeignKey(x=>x.AlunoId)
                .HasConstraintName("FK_Notas_Aluno")
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
