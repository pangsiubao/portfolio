-- Kent een rol toe aan een bestaande gebruiker in de LOKALE database.
-- Pas de twee waarden hieronder aan. Er staan geen wachtwoorden in dit script.
-- Uitvoeren: sqlcmd -S "(localdb)\mssqllocaldb" -d PortfolioDb -i rol-toekennen.sql
-- Daarna moet de gebruiker OPNIEUW INLOGGEN: de rollen zitten in de cookie.

DECLARE @Email nvarchar(256) = N'';
DECLARE @Rol   nvarchar(256) = N'';   -- N'Editor' of N'Admin'

DECLARE @UserId nvarchar(450) = (SELECT Id FROM AspNetUsers WHERE NormalizedEmail = UPPER(@Email));
DECLARE @RoleId nvarchar(450) = (SELECT Id FROM AspNetRoles WHERE NormalizedName = UPPER(@Rol));

IF @UserId IS NULL PRINT 'Gebruiker niet gevonden. Heb je je al geregistreerd?';
ELSE IF EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId = @UserId AND RoleId = @RoleId) PRINT 'Gebruiker heeft deze rol al.';
ELSE
BEGIN
    INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@UserId, @RoleId);
    PRINT 'Rol toegekend. Log opnieuw in.';
END

-- Controleren:
SELECT u.Email, r.Name AS Rol
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON ur.UserId = u.Id
JOIN AspNetRoles r ON r.Id = ur.RoleId;