using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TMM.DatingApp.PL;

public partial class MatchMakerEntities : DbContext
{
    public MatchMakerEntities()
    {
    }

    public MatchMakerEntities(DbContextOptions<MatchMakerEntities> options)
        : base(options)
    {
    }

    public virtual DbSet<tblFood> tblFoods { get; set; }

    public virtual DbSet<tblHobby> tblHobbies { get; set; }

    public virtual DbSet<tblInterest> tblInterests { get; set; }

    public virtual DbSet<tblLocation> tblLocations { get; set; }

    public virtual DbSet<tblMatch> tblMatches { get; set; }

    public virtual DbSet<tblMessage> tblMessages { get; set; }

    public virtual DbSet<tblPersonFood> tblPersonFoods { get; set; }

    public virtual DbSet<tblPersonHobby> tblPersonHobbies { get; set; }

    public virtual DbSet<tblPersonInterest> tblPersonInterests { get; set; }

    public virtual DbSet<tblPersonProfile> tblPersonProfiles { get; set; }

    public virtual DbSet<tblUser> tblUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=server-101521081-700264538.database.windows.net;Initial Catalog=bigprojectdb;User ID=700264538db;Password=Test123!;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<tblFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblFood__3214EC07E2A73CB0");

            entity.ToTable("tblFood");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Food).HasMaxLength(255);
        });

        modelBuilder.Entity<tblHobby>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblHobby__3214EC07EDA8E987");

            entity.ToTable("tblHobby");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hobby).HasMaxLength(255);
        });

        modelBuilder.Entity<tblInterest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblInter__3214EC074F9C80AA");

            entity.ToTable("tblInterest");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Interest).HasMaxLength(255);
        });

        modelBuilder.Entity<tblLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblLocat__3214EC07FEC01D3A");

            entity.ToTable("tblLocation");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(25);
            entity.Property(e => e.Phone).HasMaxLength(10);
            entity.Property(e => e.State).HasMaxLength(2);
            entity.Property(e => e.Zip).HasMaxLength(10);
        });

        modelBuilder.Entity<tblMatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblMatch__3214EC0785CF3182");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Location).WithMany(p => p.tblMatches)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK__tblMatche__Locat__71D1E811");

            entity.HasOne(d => d.PersonId1Navigation).WithMany(p => p.tblMatchPersonId1Navigations)
                .HasForeignKey(d => d.PersonId1)
                .HasConstraintName("FK__tblMatche__Perso__6FE99F9F");

            entity.HasOne(d => d.PersonId2Navigation).WithMany(p => p.tblMatchPersonId2Navigations)
                .HasForeignKey(d => d.PersonId2)
                .HasConstraintName("FK__tblMatche__Perso__70DDC3D8");
        });

        modelBuilder.Entity<tblMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblMessa__3214EC07F9FC6F83");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateSent).HasColumnType("datetime");
            entity.Property(e => e.Message).HasMaxLength(255);
        });

        modelBuilder.Entity<tblPersonFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC073F8D2CEA");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonHobby>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC075BDAA32C");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonInterest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC0799592A32");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC07AC581D39");

            entity.ToTable("tblPersonProfile");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.LastName).HasMaxLength(255);
        });

        modelBuilder.Entity<tblUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUser__3214EC073E414140");

            entity.ToTable("tblUser");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Password).HasMaxLength(28);
            entity.Property(e => e.UserName).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
