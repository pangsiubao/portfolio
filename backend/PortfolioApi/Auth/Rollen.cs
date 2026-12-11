namespace PortfolioApi.Auth;

// Eén plek voor de namen van rollen en policies, zodat je nergens een typefout kunt maken.
public static class Rollen
{
    public const string Gast = "Gast";
    public const string Editor = "Editor";
    public const string Admin = "Admin";
}

public static class Policies
{
    // Mag projecten en blogposts aanmaken, wijzigen en verwijderen.
    public const string KanSchrijven = "KanSchrijven";
}