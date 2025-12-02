namespace MTDMovies.Migrations
{
    using MTDMovies.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<MTDMovies.Models.MTDMovie>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(MTDMovies.Models.MTDMovie context)
        {
            // ---------------- Hàm đảm bảo DateTime hợp lệ SQL Server ----------------
            DateTime SqlSafeDate(DateTime dt)
            {
                DateTime minSqlDate = new DateTime(1753, 1, 1);
                return dt < minSqlDate ? minSqlDate : dt;
            }

            var now = SqlSafeDate(DateTime.Now);
            var twoDaysAgo = SqlSafeDate(now.AddDays(-2));
            var oneDayAgo = SqlSafeDate(now.AddDays(-1));
            var oneMonthLater = SqlSafeDate(now.AddMonths(1));
            var oneYearLater = SqlSafeDate(now.AddYears(1));

            // ---------------- Roles ----------------
            context.Roles.AddOrUpdate(r => r.RoleName,
                new Role { IDRole = 1, RoleName = "Admin" },
                new Role { IDRole = 2, RoleName = "User" }
            );

            // ---------------- Users ----------------
            context.Users.AddOrUpdate(u => u.Username,
                 new User { IDUser = 1, Username = "admin", PasswordHash = "admin123", Salt = "salt_admin", FullName = "Administrator", Email = "admin@example.com", IDRole = 1 },
                 new User { IDUser = 2, Username = "john", PasswordHash = "123456", Salt = "salt_john", FullName = "John Doe", Email = "john@example.com", IDRole = 2 },
                 new User { IDUser = 3, Username = "jane", PasswordHash = "123456", Salt = "salt_jane", FullName = "Jane Smith", Email = "jane@example.com", IDRole = 2 }
            );

            // ---------------- Categories ----------------
            context.Categories.AddOrUpdate(c => c.Name,
                new Category { IDCategory = 1, Name = "Hành động" },
                new Category { IDCategory = 2, Name = "Tâm lý / Gia đình" },
                new Category { IDCategory = 3, Name = "Hài / Giải trí" },
                new Category { IDCategory = 4, Name = "Kinh dị" },
                new Category { IDCategory = 5, Name = "Tình cảm" }
            );

            // ---------------- Movies ----------------
            context.Movies.AddOrUpdate(m => m.Title,
                new Movie { IDMovie = 1, Title = "Hai Phượng", Description = "Một người mẹ quyết cứu con gái bị bắt cóc.", Poster = "/Content/posters/Hai_Phuong_poster.jpg", Thumbnail = "/Content/thumbs/haiphuong.jpg", TrailerUrl = "https://www.youtube.com/watch?v=haiphuong", IsSeries = false, IsPremium = true, IDCategory = 1 },
                new Movie { IDMovie = 2, Title = "Tôi thấy hoa vàng trên cỏ xanh", Description = "Câu chuyện tuổi thơ và ký ức tuổi nhỏ.", Poster = "/Content/posters/hoavang.jpg", Thumbnail = "/Content/thumbs/hoavang.jpg", TrailerUrl = "https://www.youtube.com/watch?v=hoavang", IsSeries = false, IsPremium = false, IDCategory = 2 },
                new Movie { IDMovie = 3, Title = "Bố già", Description = "Phim hài gia đình xoay quanh tình phụ tử.", Poster = "/Content/posters/bogia.jpg", Thumbnail = "/Content/thumbs/bogia.jpg", TrailerUrl = "https://www.youtube.com/watch?v=bogia", IsSeries = false, IsPremium = false, IDCategory = 3 },
                new Movie { IDMovie = 4, Title = "Mắt Biếc", Description = "Tình yêu tuổi học trò.", Poster = "/Content/posters/matbiec.jpg", Thumbnail = "/Content/thumbs/matbiec.jpg", TrailerUrl = "https://www.youtube.com/watch?v=matbiec", IsSeries = false, IsPremium = false, IDCategory = 5 },
                new Movie { IDMovie = 5, Title = "Inception", Description = "A thief steals corporate secrets via dream-sharing.", Poster = "/Content/posters/inception.jpg", Thumbnail = "/Content/thumbs/inception.jpg", TrailerUrl = "https://www.youtube.com/watch?v=YoHD9XEInc0", IsSeries = false, IsPremium = true, IDCategory = 1 }
            );

            // ---------------- Episodes ----------------
            context.Episodes.AddOrUpdate(e => e.IDEpisode,
                new Episode { IDEpisode = 1, EpisodeNumber = 1, VideoUrl = "/Content/videos/series1_ep1.mp4", IDMovie = 1 },
                new Episode { IDEpisode = 2, EpisodeNumber = 2, VideoUrl = "/Content/videos/series1_ep2.mp4", IDMovie = 1 }
            );

            // ---------------- Subscriptions ----------------
            context.Subscriptions.AddOrUpdate(s => s.Name,
                new Subscription { IDSub = 1, Name = "VIP Monthly", Price = 100000 },
                new Subscription { IDSub = 2, Name = "VIP Yearly", Price = 1000000 }
            );

            // ---------------- UserSubscriptions ----------------
            context.UserSubscriptions.AddOrUpdate(us => new { us.IDUser, us.IDSub },
                new UserSubscription { IDUser = 2, IDSub = 1, StartDate = SqlSafeDate(now), EndDate = SqlSafeDate(oneMonthLater) },
                new UserSubscription { IDUser = 3, IDSub = 2, StartDate = SqlSafeDate(now), EndDate = SqlSafeDate(oneYearLater) }
            );

            // ---------------- Payments ----------------
            context.Payments.AddOrUpdate(p => p.IDPayment,
                new Payment { IDPayment = 1, IDUser = 2, IDSub = 1, Amount = 100000, CreatedAt = SqlSafeDate(now) },
                new Payment { IDPayment = 2, IDUser = 3, IDSub = 2, Amount = 1000000, CreatedAt = SqlSafeDate(now) }
            );

            // ---------------- WatchHistories ----------------
            context.WatchHistories.AddOrUpdate(w => new { w.IDUser, w.IDMovie },
                new WatchHistory { IDUser = 2, IDMovie = 1, WatchedAt = SqlSafeDate(twoDaysAgo) },
                new WatchHistory { IDUser = 2, IDMovie = 5, WatchedAt = SqlSafeDate(oneDayAgo) },
                new WatchHistory { IDUser = 3, IDMovie = 3, WatchedAt = SqlSafeDate(now) }
            );
        }
    }
}
//Update-Database -TargetMigration:0
// Update-Database -Verbose
