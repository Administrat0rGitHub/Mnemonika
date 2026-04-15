using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Mnemonika.AppModels
{
    public partial class ModelMnemonika : DbContext
    {
        public ModelMnemonika()
            : base("name=ModelMnemonika")
        {
        }

        public virtual DbSet<Auxs> Auxs { get; set; }
        public virtual DbSet<Difficulty> Difficulty { get; set; }
        public virtual DbSet<Mnemonic> Mnemonic { get; set; }
        public virtual DbSet<PartOfSpeech> PartOfSpeech { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<Theme> Theme { get; set; }
        public virtual DbSet<UserDifficulty> UserDifficulty { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<UserWordDifficulty> UserWordDifficulty { get; set; }
        public virtual DbSet<UserWordLastReviewedDate> UserWordLastReviewedDate { get; set; }
        public virtual DbSet<Words> Words { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Auxs>()
                .HasMany(e => e.Mnemonic)
                .WithRequired(e => e.Auxs)
                .HasForeignKey(e => e.AuxId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Auxs>()
                .HasMany(e => e.Words)
                .WithRequired(e => e.Auxs)
                .HasForeignKey(e => e.AuxId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Difficulty>()
                .HasMany(e => e.Words)
                .WithOptional(e => e.Difficulty)
                .HasForeignKey(e => e.DifficultyId);

            modelBuilder.Entity<PartOfSpeech>()
                .HasMany(e => e.Words)
                .WithRequired(e => e.PartOfSpeech)
                .HasForeignKey(e => e.PartOfSpeechId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Role>()
                .HasMany(e => e.Users)
                .WithRequired(e => e.Role)
                .HasForeignKey(e => e.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Theme>()
                .HasMany(e => e.Words)
                .WithRequired(e => e.Theme)
                .HasForeignKey(e => e.ThemeId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UserDifficulty>()
                .HasMany(e => e.UserWordDifficulty)
                .WithRequired(e => e.UserDifficulty)
                .HasForeignKey(e => e.DifficultyId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.UserWordLastReviewedDate)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.UserWordDifficulty)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Words)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Words>()
                .HasMany(e => e.UserWordDifficulty)
                .WithRequired(e => e.Words)
                .HasForeignKey(e => e.WordId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Words>()
                .HasMany(e => e.UserWordLastReviewedDate)
                .WithRequired(e => e.Words)
                .HasForeignKey(e => e.WordId)
                .WillCascadeOnDelete(false);
        }
    }
}
