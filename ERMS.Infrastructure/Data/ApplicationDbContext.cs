using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ERMS.Core.Entities;

namespace ERMS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<ExpenseRequest> ExpenseRequests => Set<ExpenseRequest>();
        public DbSet<ExpenseAttachment> ExpenseAttachments => Set<ExpenseAttachment>();
        public DbSet<ApprovalHistory> ApprovalHistories => Set<ApprovalHistory>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUser(modelBuilder);
            ConfigureExpenseRequest(modelBuilder);
            ConfigureExpenseAttachment(modelBuilder);
            ConfigureApprovalHistory(modelBuilder);

            // Configure relationships USER - EXPENSEREQUEST
            modelBuilder.Entity<ExpenseRequest>()
                .HasOne(er => er.User)
                .WithMany(u => u.ExpenseRequests)
                .HasForeignKey(er => er.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RefreshToken>()
              .HasOne(rt => rt.User)
              .WithMany(u => u.RefreshTokens)
              .HasForeignKey(rt => rt.UserId)
              .OnDelete(DeleteBehavior.Cascade);
        }

    
            private static void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.FullName)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.PasswordHash)
                      .IsRequired();

                entity.Property(u => u.Role)
                      .IsRequired();
            });
            }
        private static void ConfigureExpenseRequest(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseRequest>(entity =>
            {
                entity.HasKey(er => er.Id);

                entity.Property(er => er.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(er => er.Description)
                      .HasMaxLength(1000);

                entity.Property(er => er.Amount)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(er => er.Status)
                      .IsRequired();

                entity.HasOne(er => er.User)
                      .WithMany(u => u.ExpenseRequests)
                      .HasForeignKey(er => er.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }


        private static void ConfigureExpenseAttachment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseAttachment>(entity =>
            {
                entity.HasKey(ea => ea.Id);

                entity.Property(ea => ea.FilePath)
                      .IsRequired();

                entity.HasOne(ea => ea.ExpenseRequest)
                      .WithMany(er => er.Attachments)
                      .HasForeignKey(ea => ea.ExpenseRequestId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureApprovalHistory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApprovalHistory>(entity =>
            {
                entity.HasKey(ah => ah.Id);

                entity.Property(ah => ah.Action)
                      .IsRequired();

                entity.HasOne(ah => ah.ExpenseRequest)
                      .WithMany(er => er.ApprovalHistories)
                      .HasForeignKey(ah => ah.ExpenseRequestId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ah => ah.ActionByUser)
                      .WithMany(u => u.ApprovalHistories)
                      .HasForeignKey(ah => ah.ActionByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

    }
}
