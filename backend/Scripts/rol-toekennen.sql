USE PortfolioDb;

DECLARE @Email nvarchar(256) = N'admin@email.com';
DECLARE @Rol   nvarchar(256) = N'Admin';   -- N'Gast', N'Editor' of N'Admin'

DECLARE @UserId nvarchar(450) = (SELECT Id FROM AspNetUsers WHERE NormalizedEmail = UPPER(@Email));
DECLARE @RoleId nvarchar(450) = (SELECT Id FROM AspNetRoles WHERE NormalizedName = UPPER(@Rol));

IF @UserId IS NULL PRINT 'Gebruiker niet gevonden. Heb je je al geregistreerd?';
ELSE IF @RoleId IS NULL PRINT 'Rol niet gevonden. Kies Gast, Editor of Admin.';
ELSE
BEGIN
    -- Een gebruiker heeft precies één rol: haal eerst de oude rol(len) weg, zet dan de nieuwe.
    DELETE FROM AspNetUserRoles WHERE UserId = @UserId;
    INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@UserId, @RoleId);
    PRINT 'Rol vervangen door ' + @Rol + '. Log opnieuw in.';
END

-- Controleren:
SELECT u.Email, r.Name AS Rol
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON ur.UserId = u.Id
JOIN AspNetRoles r ON r.Id = ur.RoleId;
