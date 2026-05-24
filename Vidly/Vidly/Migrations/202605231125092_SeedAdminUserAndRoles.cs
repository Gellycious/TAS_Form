namespace Vidly.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class SeedAdminUserAndRoles : DbMigration
    {
        public override void Up()
        {
            // 1. Smart Check for Role: Only insert if 'CanManageMovies' doesn't exist yet
            Sql(@"IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [Name] = 'CanManageMovies')
                  BEGIN
                      INSERT INTO [dbo].[AspNetRoles] ([Id], [Name]) 
                      VALUES (N'6f3984be-50be-45cc-a05e-ceec2714578b', N'CanManageMovies')
                  END");

            // 2. Smart Check for Admin: Only insert if 'admin@vidly.com' doesn't exist yet
            Sql(@"IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUsers] WHERE [UserName] = 'admin@vidly.com')
                  BEGIN
                      INSERT INTO [dbo].[AspNetUsers] ([Id], [Email], [EmailConfirmed], [PasswordHash], [SecurityStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEndDateUtc], [LockoutEnabled], [AccessFailedCount], [UserName]) 
                      VALUES (N'bd19efb1-7a61-4fa3-94c3-bfa5ee9ebf9d', N'admin@vidly.com', 0, N'AHH6H6vFSmbH63I8FqpR0Xm4E9A7K9Yy6F3pGz8=', N'8a46b0a2-25de-4d37-8e67-d8c9a3b2b4d1', NULL, 0, 0, NULL, 1, 0, N'admin@vidly.com')
                  END");

            // 3. Smart Check for User-to-Role Mapping: Link them up securely
            Sql(@"
                DECLARE @UserId NVARCHAR(128) = (SELECT [Id] FROM [dbo].[AspNetUsers] WHERE [UserName] = 'admin@vidly.com')
                DECLARE @RoleId NVARCHAR(128) = (SELECT [Id] FROM [dbo].[AspNetRoles] WHERE [Name] = 'CanManageMovies')

                IF @UserId IS NOT NULL AND @RoleId IS NOT NULL
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUserRoles] WHERE [UserId] = @UserId AND [RoleId] = @RoleId)
                    BEGIN
                        INSERT INTO [dbo].[AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UserId, @RoleId)
                    END
                END");
        }

        public override void Down()
        {
        }
    }
}