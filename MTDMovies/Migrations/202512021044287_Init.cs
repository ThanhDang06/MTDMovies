namespace MTDMovies.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Init : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Actors",
                c => new
                    {
                        IDActor = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Avatar = c.String(),
                    })
                .PrimaryKey(t => t.IDActor);
            
            CreateTable(
                "dbo.MovieActors",
                c => new
                    {
                        IDMovieActor = c.Int(nullable: false, identity: true),
                        IDMovie = c.Int(nullable: false),
                        IDActor = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDMovieActor)
                .ForeignKey("dbo.Actors", t => t.IDActor, cascadeDelete: true)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .Index(t => t.IDMovie)
                .Index(t => t.IDActor);
            
            CreateTable(
                "dbo.Movies",
                c => new
                    {
                        IDMovie = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Description = c.String(),
                        Poster = c.String(),
                        Thumbnail = c.String(),
                        TrailerUrl = c.String(),
                        IsSeries = c.Boolean(nullable: false),
                        IsPremium = c.Boolean(nullable: false),
                        IDCategory = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDMovie)
                .ForeignKey("dbo.Categories", t => t.IDCategory, cascadeDelete: true)
                .Index(t => t.IDCategory);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        IDCategory = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.IDCategory);
            
            CreateTable(
                "dbo.Episodes",
                c => new
                    {
                        IDEpisode = c.Int(nullable: false, identity: true),
                        IDMovie = c.Int(nullable: false),
                        Name = c.String(),
                        EpisodeNumber = c.Int(nullable: false),
                        VideoUrl = c.String(),
                    })
                .PrimaryKey(t => t.IDEpisode)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .Index(t => t.IDMovie);
            
            CreateTable(
                "dbo.Favorites",
                c => new
                    {
                        IDFavorite = c.Int(nullable: false, identity: true),
                        IDUser = c.Int(nullable: false),
                        IDMovie = c.Int(nullable: false),
                        AddedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.IDFavorite)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.IDUser, cascadeDelete: true)
                .Index(t => t.IDUser)
                .Index(t => t.IDMovie);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        IDUser = c.Int(nullable: false, identity: true),
                        RoleName = c.String(),
                        User_IDUser = c.Int(),
                        Role_IDRole = c.Int(),
                    })
                .PrimaryKey(t => t.IDUser)
                .ForeignKey("dbo.Users", t => t.User_IDUser)
                .ForeignKey("dbo.Roles", t => t.Role_IDRole)
                .Index(t => t.User_IDUser)
                .Index(t => t.Role_IDRole);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        IDPayment = c.Int(nullable: false, identity: true),
                        IDUser = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Method = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        TransactionId = c.String(),
                    })
                .PrimaryKey(t => t.IDPayment)
                .ForeignKey("dbo.Users", t => t.IDUser, cascadeDelete: true)
                .Index(t => t.IDUser);
            
            CreateTable(
                "dbo.Reviews",
                c => new
                    {
                        IDReview = c.Int(nullable: false, identity: true),
                        IDMovie = c.Int(nullable: false),
                        IDUser = c.Int(nullable: false),
                        Rating = c.Int(nullable: false),
                        Comment = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.IDReview)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.IDUser, cascadeDelete: true)
                .Index(t => t.IDMovie)
                .Index(t => t.IDUser);
            
            CreateTable(
                "dbo.MovieDirectors",
                c => new
                    {
                        IDMovieDirector = c.Int(nullable: false, identity: true),
                        IDMovie = c.Int(nullable: false),
                        IDDirector = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDMovieDirector)
                .ForeignKey("dbo.Directors", t => t.IDDirector, cascadeDelete: true)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .Index(t => t.IDMovie)
                .Index(t => t.IDDirector);
            
            CreateTable(
                "dbo.Directors",
                c => new
                    {
                        IDDirector = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.IDDirector);
            
            CreateTable(
                "dbo.Reports",
                c => new
                    {
                        IDReport = c.Int(nullable: false, identity: true),
                        IDMovie = c.Int(nullable: false),
                        IDEpisode = c.Int(),
                        IDUser = c.Int(nullable: false),
                        Message = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.IDReport)
                .ForeignKey("dbo.Episodes", t => t.IDEpisode)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.IDUser, cascadeDelete: true)
                .Index(t => t.IDMovie)
                .Index(t => t.IDEpisode)
                .Index(t => t.IDUser);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        IDRole = c.Int(nullable: false, identity: true),
                        RoleName = c.String(),
                    })
                .PrimaryKey(t => t.IDRole);
            
            CreateTable(
                "dbo.Subscriptions",
                c => new
                    {
                        IDSub = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Days = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDSub);
            
            CreateTable(
                "dbo.UserSubscriptions",
                c => new
                    {
                        IDUserSub = c.Int(nullable: false, identity: true),
                        IDUser = c.Int(nullable: false),
                        IDSub = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        ExpiredDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.IDUserSub)
                .ForeignKey("dbo.Subscriptions", t => t.IDSub, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.IDUser, cascadeDelete: true)
                .Index(t => t.IDUser)
                .Index(t => t.IDSub);
            
            CreateTable(
                "dbo.WatchHistories",
                c => new
                    {
                        IDWatch = c.Int(nullable: false, identity: true),
                        IDUser = c.Int(nullable: false),
                        IDMovie = c.Int(nullable: false),
                        IDEpisode = c.Int(),
                        WatchedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.IDWatch)
                .ForeignKey("dbo.Episodes", t => t.IDEpisode)
                .ForeignKey("dbo.Movies", t => t.IDMovie, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.IDUser, cascadeDelete: true)
                .Index(t => t.IDUser)
                .Index(t => t.IDMovie)
                .Index(t => t.IDEpisode);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WatchHistories", "IDUser", "dbo.Users");
            DropForeignKey("dbo.WatchHistories", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.WatchHistories", "IDEpisode", "dbo.Episodes");
            DropForeignKey("dbo.UserSubscriptions", "IDUser", "dbo.Users");
            DropForeignKey("dbo.UserSubscriptions", "IDSub", "dbo.Subscriptions");
            DropForeignKey("dbo.Users", "Role_IDRole", "dbo.Roles");
            DropForeignKey("dbo.Reports", "IDUser", "dbo.Users");
            DropForeignKey("dbo.Reports", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.Reports", "IDEpisode", "dbo.Episodes");
            DropForeignKey("dbo.MovieActors", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.MovieDirectors", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.MovieDirectors", "IDDirector", "dbo.Directors");
            DropForeignKey("dbo.Favorites", "IDUser", "dbo.Users");
            DropForeignKey("dbo.Users", "User_IDUser", "dbo.Users");
            DropForeignKey("dbo.Reviews", "IDUser", "dbo.Users");
            DropForeignKey("dbo.Reviews", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.Payments", "IDUser", "dbo.Users");
            DropForeignKey("dbo.Favorites", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.Episodes", "IDMovie", "dbo.Movies");
            DropForeignKey("dbo.Movies", "IDCategory", "dbo.Categories");
            DropForeignKey("dbo.MovieActors", "IDActor", "dbo.Actors");
            DropIndex("dbo.WatchHistories", new[] { "IDEpisode" });
            DropIndex("dbo.WatchHistories", new[] { "IDMovie" });
            DropIndex("dbo.WatchHistories", new[] { "IDUser" });
            DropIndex("dbo.UserSubscriptions", new[] { "IDSub" });
            DropIndex("dbo.UserSubscriptions", new[] { "IDUser" });
            DropIndex("dbo.Reports", new[] { "IDUser" });
            DropIndex("dbo.Reports", new[] { "IDEpisode" });
            DropIndex("dbo.Reports", new[] { "IDMovie" });
            DropIndex("dbo.MovieDirectors", new[] { "IDDirector" });
            DropIndex("dbo.MovieDirectors", new[] { "IDMovie" });
            DropIndex("dbo.Reviews", new[] { "IDUser" });
            DropIndex("dbo.Reviews", new[] { "IDMovie" });
            DropIndex("dbo.Payments", new[] { "IDUser" });
            DropIndex("dbo.Users", new[] { "Role_IDRole" });
            DropIndex("dbo.Users", new[] { "User_IDUser" });
            DropIndex("dbo.Favorites", new[] { "IDMovie" });
            DropIndex("dbo.Favorites", new[] { "IDUser" });
            DropIndex("dbo.Episodes", new[] { "IDMovie" });
            DropIndex("dbo.Movies", new[] { "IDCategory" });
            DropIndex("dbo.MovieActors", new[] { "IDActor" });
            DropIndex("dbo.MovieActors", new[] { "IDMovie" });
            DropTable("dbo.WatchHistories");
            DropTable("dbo.UserSubscriptions");
            DropTable("dbo.Subscriptions");
            DropTable("dbo.Roles");
            DropTable("dbo.Reports");
            DropTable("dbo.Directors");
            DropTable("dbo.MovieDirectors");
            DropTable("dbo.Reviews");
            DropTable("dbo.Payments");
            DropTable("dbo.Users");
            DropTable("dbo.Favorites");
            DropTable("dbo.Episodes");
            DropTable("dbo.Categories");
            DropTable("dbo.Movies");
            DropTable("dbo.MovieActors");
            DropTable("dbo.Actors");
        }
    }
}
