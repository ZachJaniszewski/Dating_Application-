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
        //optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TMM.DatingApp.DB;Integrated Security=True");
        optionsBuilder.UseSqlServer("Data Source=server-101521081-700264538.database.windows.net;Initial Catalog=bigprojectdb;User ID=700264538db;Password=Test123!");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<tblFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblFoods__3214EC07E2445F8D");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Food).HasMaxLength(255);
        });

        modelBuilder.Entity<tblHobby>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblHobbi__3214EC0788DA4CCA");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hobby).HasMaxLength(255);
        });

        modelBuilder.Entity<tblInterest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblInter__3214EC07A686A346");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Interest).HasMaxLength(255);
        });

        modelBuilder.Entity<tblLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblLocat__3214EC07D17C19A7");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(25);
            entity.Property(e => e.Phone).HasMaxLength(10);
            entity.Property(e => e.State).HasMaxLength(2);
            entity.Property(e => e.Zip).HasMaxLength(10);
        });

        modelBuilder.Entity<tblMatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblMatch__3214EC0757C3A18B");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblMessa__3214EC075CB016D2");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateSent).HasColumnType("datetime");
            entity.Property(e => e.Message).HasMaxLength(255);
        });

        modelBuilder.Entity<tblNotification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblNotif__3214EC079CE552B0");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateSent).HasColumnType("datetime");
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<tblPersonFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC07AA4158FF");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonHobby>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC076E838A15");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonInterest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC07C3BF0D94");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblPersonProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC078F13005A");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Birthday).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.Gender).HasMaxLength(255);
            entity.Property(e => e.LastName).HasMaxLength(255);
            entity.Property(e => e.HomeLatitude);
            entity.Property(e => e.HomeLongitude);
            entity.Property(e => e.HomeLocationName).HasMaxLength(255);
        });

        modelBuilder.Entity<tblRejection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblRejec__3214EC077BC9E6B3");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<tblUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUsers__3214EC07531DE8E6");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Password).HasMaxLength(28);
            entity.Property(e => e.UserName).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
