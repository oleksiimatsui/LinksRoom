using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace LinksRoom.Models;

public partial class LinksRoomContext : IdentityDbContext<User>
{
    public virtual DbSet<Exit> Exits { get; set; }
    public virtual DbSet<Room> Rooms { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Image> Images { get; set; }
    public virtual DbSet<Material> Materials { get; set; }

    public LinksRoomContext(DbContextOptions<LinksRoomContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Exit>(entity =>
        {
            entity.HasOne(e => e.Room)
            .WithMany(e => e.Exits)
            .HasForeignKey(e => e.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Image>(entity =>
        {
            entity.HasOne(e => e.Room)
            .WithMany(e => e.Images)
            .HasForeignKey(e => e.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Room>(entity =>
        {
            entity.HasOne(e => e.User)
            .WithMany(e => e.Rooms)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Room>(entity =>
        {
            entity.HasOne(e => e.Floor)
            .WithMany(e => e.FloorRooms)
            .HasForeignKey(e => e.FloorId)
            .OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<Room>(entity =>
        {
            entity.HasOne(e => e.Walls)
            .WithMany(e => e.WallsRooms)
            .HasForeignKey(e => e.WallsId)
            .OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<Material>(entity =>
        {
            entity.HasOne(e => e.User)
            .WithMany(e => e.Materials)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        });

    }
}
