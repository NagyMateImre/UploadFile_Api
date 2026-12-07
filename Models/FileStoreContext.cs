using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UploadFile.Models;

public partial class FileStoreContext : DbContext
{
    public FileStoreContext(DbContextOptions<FileStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Files", "FileStore");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContenType)
                .HasColumnType("text")
                .HasColumnName("contenType");
            entity.Property(e => e.FileName).HasColumnType("text");
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
