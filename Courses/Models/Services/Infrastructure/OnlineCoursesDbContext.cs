using System;
using System.Collections.Generic;
using Courses.Models.Entities;
using Courses.Models.Services.Application;
using Microsoft.EntityFrameworkCore;

namespace Courses.Models.Services.Infrastructure;

public partial class OnlineCoursesDbContext : DbContext
{
    public OnlineCoursesDbContext(DbContextOptions<OnlineCoursesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=OnlineCourses;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses"); //superfluo
            entity.HasKey(course => course.Id); // supefluo se campo si chiama Id o CourseId
            //entity.HasKey(course => new { course.Id, course.Author });

            //Owned types mapping
            entity.OwnsOne(course => course.CurrentPrice, builder =>
            {
                builder.Property(money => money.Currency)
                .HasConversion<string>()
                .HasColumnName("CurrentPrice_Currency");

                builder.Property(money => money.Amount)
                .HasColumnName("CurrentPrice_Amount");
            });

            entity.OwnsOne(course => course.CurrentPrice, builder =>
            {
                builder.Property(money => money.Currency)
                .HasConversion<string>();
            });

            entity.OwnsOne(course => course.FullPrice, builder =>
            {
                builder.Property(money => money.Currency)
                .HasConversion<string>()
                .HasColumnName("FullPrice_Currency");

                builder.Property(money => money.Amount)
                .HasColumnName("FullPrice_Amount");
            });

       

            //Realational mapping
            entity.HasMany(course => course.Lessons)
            .WithOne(lesson => lesson.Course)
            .HasForeignKey(lesson => lesson.CourseId); //Superfluo perché la proprietà si chiama CourseId
            #region Mapping generato automaticamente
            //entity.HasIndex(e => e.Title, "ux_title").IsUnique();

            //entity.Property(e => e.Author).HasMaxLength(100);
            //entity.Property(e => e.CurrentPriceAmount)
            //    .HasColumnType("decimal(10, 2)")
            //    .HasColumnName("CurrentPrice_Amount");
            //entity.Property(e => e.CurrentPriceCurrency)
            //    .HasMaxLength(3)
            //    .IsUnicode(false)
            //    .HasDefaultValue("EUR")
            //    .IsFixedLength()
            //    .HasColumnName("CurrentPrice_Currency");
            //entity.Property(e => e.Description).HasMaxLength(4000);
            //entity.Property(e => e.Email).HasMaxLength(100);
            //entity.Property(e => e.FullPriceAmount)
            //    .HasColumnType("decimal(10, 2)")
            //    .HasColumnName("FullPrice_Amount");
            //entity.Property(e => e.FullPriceCurrency)
            //    .HasMaxLength(3)
            //    .IsUnicode(false)
            //    .HasDefaultValue("EUR")
            //    .IsFixedLength()
            //    .HasColumnName("FullPrice_Currency");
            //entity.Property(e => e.ImagePath).HasMaxLength(100);
            //entity.Property(e => e.RowVersion)
            //    .IsRowVersion()
            //    .IsConcurrencyToken();
            //entity.Property(e => e.Title).HasMaxLength(100);
            #endregion
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            #region Mapping generato automaticamente
            //entity.Property(e => e.Description).HasMaxLength(4000);
            //entity.Property(e => e.Title).HasMaxLength(100);

            //entity.HasOne(d => d.Course).WithMany(p => p.Lessons)
            //    .HasForeignKey(d => d.CourseId)
            //    .HasConstraintName("FK_Lessons_Courses");
            #endregion
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
