using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace MTDMovies.Models
{
    public class MTDMovie : DbContext
    {
        public MTDMovie() : base("MovieDB") { }

        // Movies
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Episode> Episodes { get; set; }

        // Users & Auth
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        // VIP Subscription
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }

        // Payment
        public DbSet<Payment> Payments { get; set; }

        // User Activities
        public DbSet<WatchHistory> WatchHistories { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Review> Reviews { get; set; }

        // Actor & Director
        public DbSet<Actor> Actors { get; set; }
        public DbSet<MovieActor> MovieActors { get; set; }
        public DbSet<Director> Directors { get; set; }
        public DbSet<MovieDirector> MovieDirectors { get; set; }

        // Reports
        public DbSet<Report> Reports { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Movie - Category (1-n)
            modelBuilder.Entity<Movie>()
                .HasRequired(m => m.Category)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.IDCategory);

            // Movie - Episode (1-n)
            modelBuilder.Entity<Episode>()
                .HasRequired(e => e.Movie)
                .WithMany(m => m.Episodes)
                .HasForeignKey(e => e.IDMovie);

            // Movie - Review (1-n)
            modelBuilder.Entity<Review>()
                .HasRequired(r => r.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.IDMovie);

            // Movie - Favorite (1-n)
            modelBuilder.Entity<Favorite>()
                .HasRequired(f => f.Movie)
                .WithMany(m => m.Favorites)
                .HasForeignKey(f => f.IDMovie);

            // User - Favorite (1-n)
            modelBuilder.Entity<Favorite>()
                .HasRequired(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.IDUser);

            // User - Review (1-n)
            modelBuilder.Entity<Review>()
                .HasRequired(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.IDUser);

            // Movie - Actor (n-n via MovieActor)
            modelBuilder.Entity<MovieActor>()
                .HasRequired(ma => ma.Movie)
                .WithMany(m => m.MovieActors)
                .HasForeignKey(ma => ma.IDMovie);

            modelBuilder.Entity<MovieActor>()
                .HasRequired(ma => ma.Actor)
                .WithMany(a => a.MovieActors)
                .HasForeignKey(ma => ma.IDActor);

            // Movie - Director (n-n via MovieDirector)
            modelBuilder.Entity<MovieDirector>()
                .HasRequired(md => md.Movie)
                .WithMany(m => m.MovieDirectors)
                .HasForeignKey(md => md.IDMovie);

            modelBuilder.Entity<MovieDirector>()
                .HasRequired(md => md.Director)
                .WithMany(d => d.MovieDirectors)
                .HasForeignKey(md => md.IDDirector);

            modelBuilder.Entity<UserSubscription>()
        .Property(u => u.StartDate)
        .HasColumnType("datetime2");

            modelBuilder.Entity<UserSubscription>()
                .Property(u => u.EndDate)
                .HasColumnType("datetime2");

            modelBuilder.Entity<Payment>()
                .Property(p => p.CreatedAt)
                .HasColumnType("datetime2");

            modelBuilder.Entity<WatchHistory>()
                .Property(w => w.WatchedAt)
                .HasColumnType("datetime2");
        }
    }
}