using System;
using System.Collections.Generic;
using KlinikaApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KlinikaApp.Data;

public partial class KlinikaContext : IdentityDbContext<TblKorisnik, TblUloga, int>
{
    public KlinikaContext()
    {
    }

    public KlinikaContext(DbContextOptions<KlinikaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblIzvestaj> TblIzvestaji { get; set; }
    public virtual DbSet<TblKarton> TblKartoni { get; set; }
    public virtual DbSet<TblPacijent> TblPacijenti { get; set; }
    public virtual DbSet<TblTermin> TblTermini { get; set; }
    public virtual DbSet<TblKorisnik> TblKorisnici { get; set; }
    public virtual DbSet<TblUloga> TblUloge{ get; set; }
    public DbSet<TblKlinika> TblKlinike { get; set; }


    /*#warning To protect potentially sensitive information in your connection string, 
you should move it out of source code. You can avoid scaffolding the connection string by using the 
    Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. 
    For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263. */
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=DESKTOP-USF9K4C\\SQLEXPRESS;Database=Klinika;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map Identity tables to your existing tables
        modelBuilder.Entity<TblKorisnik>().ToTable("tblKorisnik");
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.ConcurrencyStamp);
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.PhoneNumber);
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.PhoneNumberConfirmed);
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.TwoFactorEnabled);
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.LockoutEnabled);
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.LockoutEnd);
        modelBuilder.Entity<TblKorisnik>().Ignore(u => u.AccessFailedCount);
        modelBuilder.Entity<TblUloga>().ToTable("tblUloga");
        modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("tblKorisnikLogin");
        modelBuilder.Entity<IdentityUserToken<int>>().ToTable("tblKorisnikToken");


        modelBuilder.Entity<TblIzvestaj>(entity =>
        {
            entity.HasKey(e => e.IzvestajId).HasName("PK__tblIzves__E97E0337F4757BB3");

            entity.Property(e => e.Datum).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Doktor).WithMany(p => p.TblIzvestajs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblIzvest__Dokto__4AB81AF0");

            entity.HasOne(d => d.Karton).WithMany(p => p.TblIzvestajs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblIzvestaj_Karton");

            entity.HasOne(d => d.Termin).WithOne(p => p.TblIzvestaj)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblIzvest__Termi__49C3F6B7");
        });

        modelBuilder.Entity<TblKarton>(entity =>
        {
            entity.HasKey(e => e.KartonId).HasName("PK__tblKarto__BC89931D95635912");

            entity.Property(e => e.DatumKreiranja).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Pacijent).WithOne(p => p.TblKarton)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblKarton_Pacijent");
        });

        modelBuilder.Entity<TblKorisnik>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblKoris__80B06D61A922EC58");

            entity.HasOne(d => d.Uloga).WithMany(p => p.TblKorisniks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblKorisn__Uloga__3A81B327");
        });

        modelBuilder.Entity<TblPacijent>(entity =>
        {
            entity.HasKey(e => e.PacijentId).HasName("PK__tblPacij__7471C17D9B8335CF");
        });

        modelBuilder.Entity<TblTermin>(entity =>
        {
            entity.HasKey(e => e.TerminId).HasName("PK__tblTermi__42126CB5DA25B662");

            entity.Property(e => e.Status).HasDefaultValue("Zakazan");
            entity.Property(e => e.TrajanjeMinuta).HasDefaultValue(30);

            entity.HasOne(d => d.Doktor).WithMany(p => p.TblTermins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblTermin__Dokto__44FF419A");

            entity.HasOne(d => d.Pacijent).WithMany(p => p.TblTermins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblTermin_Pacijent");
        });

        modelBuilder.Entity<TblUloga>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUloga__DCAB23EB238AC3FC");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
