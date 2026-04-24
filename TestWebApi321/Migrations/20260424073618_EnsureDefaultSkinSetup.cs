using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestWebApi321.Migrations
{
    /// <inheritdoc />
    public partial class EnsureDefaultSkinSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM ""Skins""
        WHERE ""Name"" = 'Ball'
    ) THEN
        INSERT INTO ""Skins"" (""Name"", ""Price"", ""ImageUrl"", ""IsAvailable"", ""CreatedAt"", ""RarityLevel"", ""Description"")
        VALUES ('Ball', 0, 'ball_default', TRUE, NOW(), 1, 'Default equipped ball');
    END IF;
END $$;
");

            migrationBuilder.Sql(@"
WITH default_skin AS (
    SELECT ""id_Skin""
    FROM ""Skins""
    WHERE ""IsAvailable"" = TRUE
    ORDER BY ""id_Skin""
    LIMIT 1
)
INSERT INTO ""UserSkins"" (""id_User"", ""id_Skin"", ""IsEquipped"", ""PurchasedAt"")
SELECT u.""id_User"", ds.""id_Skin"", TRUE, NOW()
FROM ""Users"" u
CROSS JOIN default_skin ds
WHERE NOT EXISTS (
    SELECT 1 FROM ""UserSkins"" us WHERE us.""id_User"" = u.""id_User""
);
");

            migrationBuilder.Sql(@"
WITH first_skin_per_user AS (
    SELECT DISTINCT ON (us.""id_User"")
           us.""id_UserSkin"",
           us.""id_User""
    FROM ""UserSkins"" us
    ORDER BY us.""id_User"", us.""id_UserSkin""
)
UPDATE ""UserSkins"" us
SET ""IsEquipped"" = CASE WHEN us.""id_UserSkin"" = fs.""id_UserSkin"" THEN TRUE ELSE FALSE END
FROM first_skin_per_user fs
WHERE fs.""id_User"" = us.""id_User""
  AND NOT EXISTS (
      SELECT 1
      FROM ""UserSkins"" check_us
      WHERE check_us.""id_User"" = us.""id_User""
        AND check_us.""IsEquipped"" = TRUE
  );
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM ""UserSkins""
WHERE ""id_Skin"" IN (
    SELECT ""id_Skin"" FROM ""Skins"" WHERE ""Name"" = 'Ball'
);
");

            migrationBuilder.Sql(@"
DELETE FROM ""Skins""
WHERE ""Name"" = 'Ball'
  AND ""Price"" = 0
  AND ""ImageUrl"" = 'ball_default';
");
        }
    }
}
