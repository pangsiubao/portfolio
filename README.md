# portfolio

https://pangsiubao.github.io/portfolio/

## Over de backend

| Onderdeel              | Keuze                                                           |
| ---------------------- | --------------------------------------------------------------- |
| .NET-versie            | **.NET 10**                                                     |
| API-stijl              | **Controllers** (`ProjectsController` en `BlogpostsController`) |
| Codestructuur          | **Lagen**: Controllers, Services en Data                        |
| Database               | **SQL Server LocalDB** via Entity Framework Core 10             |
| Database aanmaken      | **EF Core-migraties** (niet `EnsureCreated`)                    |
| Documentatie en testen | **Swagger UI** via Swashbuckle.AspNetCore                       |
| Authenticatie          | **ASP.NET Core Identity** met EF Core en een cookie             |
| Tests                  | **xUnit**, apart project `PortfolioApi.Tests` in dezelfde solution |

### Codestructuur

Alle code staat in `backend/PortfolioApi`:

| Map            | Wat doet het?                                                                                           |
| -------------- | ------------------------------------------------------------------------------------------------------- |
| `Controllers/` | Ontvangt de HTTP-verzoeken en geeft de juiste statuscode terug (200, 201, 204, 400, 404).               |
| `Services/`    | De applicatielogica: data ophalen, opslaan, wijzigen en verwijderen, en entiteiten omzetten naar DTO's. |
| `Data/`        | `PortfolioDbContext`: de verbinding met de database via EF Core, inclusief de startdata.                |
| `Models/`      | De EF Core-entiteiten `Project` en `Blogpost`. Deze worden alleen voor de database gebruikt.            |
| `Dtos/`        | Wat de API ontvangt en terugstuurt. Geen enkel endpoint ontvangt of verstuurt een entiteit.             |
| `Migrations/`  | De EF Core-migraties waarmee de database wordt aangemaakt en bijgewerkt.                                |

## De applicatie starten

### SQL Server configureren

De verbinding met de database staat in `backend/PortfolioApi/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

Met LocalDB hoef je hier niets aan te veranderen. Gebruik je een andere SQL Server, pas dan deze regel aan.

### 1. Naar de juiste map gaan

Open een terminal (in Visual Studio Code: menu **Terminal → New Terminal**) en ga naar de map van de API:

```
cd backend/PortfolioApi
```

### 2. De database aanmaken (alleen de eerste keer)

```
dotnet tool install --global dotnet-ef
dotnet ef database update
```

Dit maakt de database **PortfolioDb** aan met de tabellen `Projects` en `Blogposts`, en vult die met startdata (5 projecten en 6 blogposts).

### 3. De applicatie starten

```
dotnet run
```

Wacht tot je `Now listening on: http://localhost:5133` ziet. Laat de terminal open: de API draait zolang dit venster openstaat. Stoppen doe je met **Ctrl+C**.

## De API uitproberen met Swagger

Swagger is een pagina in je browser waarmee je de projecten en blogposts kunt opvragen en aanpassen zonder te programmeren. Je klikt gewoon op knoppen.

### Swagger openen

Ga in je browser naar:

http://localhost:5133/swagger

Je ziet nu twee groepen: **Blogposts** en **Projects**.

### Gegevens opvragen

Voorbeeld: alle projecten bekijken.

1. Klik op **GET /api/Projects**.
2. Klik rechts op **Try it out**.
3. Klik op de blauwe knop **Execute**.
4. Scroll naar beneden. Onder **Response body** staan nu alle projecten.

Voor één specifiek project:

1. Klik op **GET /api/Projects/{id}** en dan op **Try it out**.
2. Vul bij **id** een nummer in, bijvoorbeeld `1`.
3. Klik op **Execute**.

Voor de blogposts werkt het precies hetzelfde via **/api/Blogposts**.

### Gegevens toevoegen, aanpassen of verwijderen

- **Toevoegen (POST):** klik op **POST**, dan **Try it out**, vul de velden in en klik op **Execute**. Een datum schrijf je als `2026-11-01` (jaar-maand-dag). Het id vul je niet in, dat kiest de database zelf.
- **Aanpassen (PUT):** vul bij **id** het nummer in van wat je wilt wijzigen en pas de gegevens eronder aan.
- **Verwijderen (DELETE):** vul het id in en klik op **Execute**. Dit kan niet ongedaan worden gemaakt.

Alle wijzigingen worden opgeslagen in SQL Server. Ze blijven dus bestaan als je de applicatie opnieuw start.

### Overzicht van de endpoints

| Methode | Route                 | Wat doet het?             |
| ------- | --------------------- | ------------------------- |
| GET     | `/api/Projects`       | Alle projecten opvragen   |
| GET     | `/api/Projects/{id}`  | Eén project opvragen      |
| POST    | `/api/Projects`       | Nieuw project toevoegen   |
| PUT     | `/api/Projects/{id}`  | Project aanpassen         |
| DELETE  | `/api/Projects/{id}`  | Project verwijderen       |
| GET     | `/api/Blogposts`      | Alle blogposts opvragen   |
| GET     | `/api/Blogposts/{id}` | Eén blogpost opvragen     |
| POST    | `/api/Blogposts`      | Nieuwe blogpost toevoegen |
| PUT     | `/api/Blogposts/{id}` | Blogpost aanpassen        |
| DELETE  | `/api/Blogposts/{id}` | Blogpost verwijderen      |

## Inloggen en rechten

### Hoe werkt het?

De API gebruikt **ASP.NET Core Identity** met EF Core. De gebruikers en rollen staan in dezelfde database als de projecten en blogposts, in de tabellen `AspNetUsers`, `AspNetRoles` en `AspNetUserRoles`. Ze worden aangemaakt door de migratie `AddIdentity` als je `dotnet ef database update` uitvoert.

Na een geslaagde login geeft de API een cookie terug met de naam `PortfolioAuth`. In die cookie staat wie je bent en welke rollen je hebt. De cookie is `HttpOnly`: JavaScript kan hem niet lezen. De browser stuurt hem bij elk verzoek automatisch mee. Zo kan de latere React-frontend (op `http://localhost:5173`, toegestaan via CORS) zich ook via deze login aanmelden.

| Methode | Route                | Wat doet het?                                                     |
| ------- | -------------------- | ----------------------------------------------------------------- |
| POST    | `/api/Auth/register` | Account aanmaken via de `UserManager`. Je krijgt de rol **Gast**. |
| POST    | `/api/Auth/login`    | Inloggen. De API zet de cookie `PortfolioAuth`.                   |
| POST    | `/api/Auth/logout`   | Uitloggen. De cookie wordt verwijderd.                            |
| GET     | `/api/Auth/me`       | Laat zien wie er ingelogd is en met welke rollen.                 |

Een wachtwoord moet minstens 8 tekens hebben, met een hoofdletter, een kleine letter, een cijfer en een leesteken (de standaardregels van Identity). Elk e-mailadres kan maar één keer geregistreerd worden.

### Rollen en rechten

Er zijn drie rollen: **Gast**, **Editor** en **Admin**. Iedere nieuwe gebruiker krijgt automatisch de rol Gast. Schrijven mag alleen met de policy `KanSchrijven`. Daarin staan Editor **en** Admin expliciet. Admin krijgt dus geen rechten "omdat het de hoogste rol is", maar omdat de rol in de regel staat.

| Wie?              | Lezen (GET) | Aanmaken, wijzigen, verwijderen (POST, PUT, DELETE) |
| ----------------- | ----------- | --------------------------------------------------- |
| Niet ingelogd     | ja (200)    | nee: **401 Unauthorized**                           |
| Gast              | ja (200)    | nee: **403 Forbidden**                              |
| Editor            | ja (200)    | ja (201 of 204)                                     |
| Admin             | ja (200)    | ja (201 of 204)                                     |

De API controleert dit zelf met `[Authorize(Policy = "KanSchrijven")]` op de schrijfroutes van `ProjectsController` en `BlogpostsController`. De GET-routes zijn voor iedereen open.

### Een gebruiker Editor of Admin maken

Rollen ken je met de hand toe in je **lokale** database, met het script `backend/Scripts/rol-toekennen.sql`.

1. Start de API en registreer een account via `POST /api/Auth/register` in Swagger. Je bent nu Gast.
2. Open `backend/Scripts/rol-toekennen.sql` en vul bovenaan je e-mailadres en de rol in:
   ```sql
   DECLARE @Email nvarchar(256) = N'jouw-email@voorbeeld.nl';
   DECLARE @Rol   nvarchar(256) = N'Editor';   -- of N'Admin'
   ```
3. Voer het script uit op de database **PortfolioDb**. Dat kan in de terminal:
   ```
   sqlcmd -S "(localdb)\mssqllocaldb" -d PortfolioDb -i backend/Scripts/rol-toekennen.sql
   ```
   Of in VS Code of SQL Server Management Studio. Zorg dan dat je verbonden bent met `PortfolioDb` en niet met `master`.
4. Het script meldt `Rol toegekend. Log opnieuw in.` en laat onderaan alle gebruikers met hun rol zien.
5. **Log opnieuw in.** De rollen worden bij het inloggen in de cookie gezet. Een cookie van vóór de wijziging bevat de nieuwe rol nog niet. Zonder opnieuw inloggen krijg je dus nog steeds 403.

Vul geen echte e-mailadressen in het script in voordat je commit. Er staan geen wachtwoorden of sleutels in deze repository.

## Tests

De tests staan in een apart xUnit-project, `backend/PortfolioApi.Tests`, in dezelfde solution als de API. Je hebt er geen SQL Server voor nodig: de tests gebruiken een SQLite-database in het geheugen, en elke test krijgt een verse database.

### Tests uitvoeren

Vanuit de map `backend`:

```
dotnet test
```

Je ziet dan: `Passed! - Failed: 0, Passed: 53`.

In VS Code kan het ook via het erlenmeyer-icoon (Testing) aan de linkerkant.

### Wat wordt er getest?

| Map           | Aantal | Wat?                                                                                                                                                                       |
| ------------- | ------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Unit/`       | 32     | Alle CRUD-functies van `ProjectService`, `BlogpostService`, `ProjectsController` en `BlogpostsController`, met een bestaand en een onbekend id (200, 201, 204, 404).       |
| `Integratie/` | 21     | De hele API in het geheugen (`WebApplicationFactory`): registreren geeft Gast, inloggen zet de cookie, 401 zonder login, 403 als Gast, 201/204 als Editor of Admin, 400 bij ongeldige data, en een rolwijziging werkt pas na opnieuw inloggen. |
| `Helpers/`    | –      | `TestDatabase`: maakt per test een nieuwe SQLite-database in het geheugen.                                                                                                 |

Elke test heeft drie herkenbare delen, aangegeven met commentaar:

- **Arrange:** de database, service of client klaarzetten.
- **Act:** de methode of route aanroepen.
- **Assert:** controleren of het resultaat of de statuscode klopt.

### Coverage

Coverage meten, vanuit `backend`:

```
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

Resultaat voor de code die ik zelf geschreven heb (Controllers, Services, Data, Dtos, Models en Program.cs):

| Onderdeel                       | Regels gedekt     |
| ------------------------------- | ----------------- |
| Controllers (Auth, Projects, Blogposts) | 82 van 82 |
| Services (Project, Blogpost)    | 98 van 98         |
| Data (PortfolioDbContext)       | 28 van 28         |
| Dtos en Models                  | 34 van 34         |
| Program.cs                      | 52 van 52         |
| **Totaal**                      | **294 van 294 (100%)** |

**Onderbouwing:** het totaal dat Coverlet zelf geeft is veel lager, ongeveer 14%. Dat komt doordat het ook code meetelt die ik niet zelf geschreven heb:

- **Migrations/**: deze code is gegenereerd door EF Core. Dat de migraties werken, zie je aan `dotnet ef database update`. Die test je niet met unittests.
- **Gegenereerde OpenAPI-code** in `obj/`: die maakt de compiler zelf aan voor Swagger.

Daarom laat ik die twee buiten de berekening. Al mijn eigen code wordt door de tests geraakt. Elke CRUD-route is getest bij een toegestaan én een geweigerd verzoek.
