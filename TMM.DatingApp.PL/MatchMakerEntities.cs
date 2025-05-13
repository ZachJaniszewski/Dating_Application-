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

    public virtual DbSet<tblNotification> tblNotifications { get; set; }

    public virtual DbSet<tblPersonFood> tblPersonFoods { get; set; }

    public virtual DbSet<tblPersonHobby> tblPersonHobbies { get; set; }

    public virtual DbSet<tblPersonInterest> tblPersonInterests { get; set; }

    public virtual DbSet<tblPersonProfile> tblPersonProfiles { get; set; }

    public virtual DbSet<tblRejection> tblRejections { get; set; }

    public virtual DbSet<tblUser> tblUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TMM.DatingApp.DB;Integrated Security=True");
        // optionsBuilder.UseSqlServer("Data Source=server-101521081-700264538.database.windows.net;Initial Catalog=bigprojectdb;User ID=700264538db;Password=Test123!");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<tblFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblFoods__3214EC071FF875CD");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Food).HasMaxLength(255);
        });

        modelBuilder.Entity<tblHobby>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblHobbi__3214EC07998278C3");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hobby).HasMaxLength(255);
        });

        modelBuilder.Entity<tblInterest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblInter__3214EC07E6E6C3A3");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Interest).HasMaxLength(255);
        });

        modelBuilder.Entity<tblLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblLocat__3214EC076B756D43");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(25);
            entity.Property(e => e.Phone).HasMaxLength(10);
            entity.Property(e => e.State).HasMaxLength(2);
            entity.Property(e => e.Zip).HasMaxLength(10);
        });

        modelBuilder.Entity<tblMatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblMatch__3214EC07EB81B936");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblMessa__3214EC07579DBA33");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateSent).HasColumnType("datetime");
            entity.Property(e => e.Message).HasMaxLength(255);
        });

        modelBuilder.Entity<tblNotification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblNotif__3214EC070C88FCC0");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateSent).HasColumnType("datetime");
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<tblPersonFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC072A31A4CB");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonHobby>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC077FEDF254");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonInterest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC07E8051FDA");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC0738332171");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Birthday).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.Gender).HasMaxLength(255);
            entity.Property(e => e.HomeLocationName).HasMaxLength(255);
            entity.Property(e => e.JobTitle).HasMaxLength(255);
            entity.Property(e => e.LastName).HasMaxLength(255);
        });

        modelBuilder.Entity<tblRejection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblRejec__3214EC074BD42384");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUsers__3214EC078732CE60");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Password).HasMaxLength(28);
            entity.Property(e => e.UserName).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
