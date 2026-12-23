using FitnessAppBackend.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Platformus.Content.Data;
using Platformus.Core.Data;

namespace FitnessAppBackend;

/// <summary>
/// The database of the app: the tables of Platformus (the users, the files, the classes and the objects, etc.) and the
/// ones of the sample (the activities, the trainers, the sessions, and the bookings).
/// </summary>
public class FitnessAppBackendDbContext : DbContext
{
  /// <summary>
  /// Creates the context.
  /// </summary>
  public FitnessAppBackendDbContext(DbContextOptions<FitnessAppBackendDbContext> options) : base(options)
  {
  }

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    PlatformusCoreDbContext.OnModelCreating(this, modelBuilder);
    PlatformusContentDbContext.OnModelCreating(this, modelBuilder);

    modelBuilder.Entity<Activity>(etb => {
      etb.HasKey(e => e.Id);
      etb.Property(e => e.Id).ValueGeneratedOnAdd();
      etb.Property(e => e.Color).IsRequired().HasMaxLength(7);
      etb.ToTable("Activities");
    });

    modelBuilder.Entity<LocalizedActivity>(etb => {
      etb.HasKey(e => new { e.ActivityId, e.CultureId });
      etb.Property(e => e.CultureId).IsRequired().HasMaxLength(2);
      etb.Property(e => e.Name).IsRequired().HasMaxLength(64);
      etb.Property(e => e.Description).HasMaxLength(1024);
      etb.HasOne(e => e.Activity).WithMany(e => e.LocalizedActivities).HasForeignKey(e => e.ActivityId).OnDelete(DeleteBehavior.Cascade);
      etb.HasOne(e => e.Culture).WithMany().HasForeignKey(e => e.CultureId).OnDelete(DeleteBehavior.Cascade);
      etb.ToTable("LocalizedActivities");
    });

    // A used photo can't be deleted in the file manager (it reports it).
    modelBuilder.Entity<Trainer>(etb => {
      etb.HasKey(e => e.Id);
      etb.Property(e => e.Id).ValueGeneratedOnAdd();
      etb.HasOne(e => e.Photo).WithMany().HasForeignKey(e => e.PhotoId).OnDelete(DeleteBehavior.Restrict);
      etb.ToTable("Trainers");
    });

    modelBuilder.Entity<LocalizedTrainer>(etb => {
      etb.HasKey(e => new { e.TrainerId, e.CultureId });
      etb.Property(e => e.CultureId).IsRequired().HasMaxLength(2);
      etb.Property(e => e.Name).IsRequired().HasMaxLength(64);
      etb.Property(e => e.Bio).HasMaxLength(1024);
      etb.HasOne(e => e.Trainer).WithMany(e => e.LocalizedTrainers).HasForeignKey(e => e.TrainerId).OnDelete(DeleteBehavior.Cascade);
      etb.HasOne(e => e.Culture).WithMany().HasForeignKey(e => e.CultureId).OnDelete(DeleteBehavior.Cascade);
      etb.ToTable("LocalizedTrainers");
    });

    // The sessions of a deleted activity are deleted with their bookings, the ones of a deleted trainer stay without
    // the trainer. The times are in UTC: SQLite doesn't keep the kind of the times, so it's set when they are read
    // (otherwise the API returns them without "Z", and the app reads them as its local times).
    modelBuilder.Entity<Session>(etb => {
      etb.HasKey(e => e.Id);
      etb.Property(e => e.Id).ValueGeneratedOnAdd();
      etb.Property(e => e.Starts).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
      etb.HasOne(e => e.Activity).WithMany().HasForeignKey(e => e.ActivityId).OnDelete(DeleteBehavior.Cascade);
      etb.HasOne(e => e.Trainer).WithMany().HasForeignKey(e => e.TrainerId).OnDelete(DeleteBehavior.SetNull);
      etb.HasIndex(e => e.Starts);
      etb.ToTable("Sessions");
    });

    // A member can book a session once, the bookings of a deleted member are deleted too.
    modelBuilder.Entity<Booking>(etb => {
      etb.HasKey(e => e.Id);
      etb.Property(e => e.Id).ValueGeneratedOnAdd();
      etb.Property(e => e.Created).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
      etb.HasOne(e => e.Session).WithMany().HasForeignKey(e => e.SessionId).OnDelete(DeleteBehavior.Cascade);
      etb.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
      etb.HasIndex(e => new { e.SessionId, e.UserId }).IsUnique();
      etb.ToTable("Bookings");
    });
  }
}
