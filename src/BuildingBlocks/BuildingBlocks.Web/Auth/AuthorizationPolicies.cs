namespace BuildingBlocks.Web.Auth;

public static class AuthorizationPolicies
{
    /// <summary>Platform administrators only.</summary>
    public const string AdminOnly = "AdminOnly";

    /// <summary>Authenticated passengers (admins implicitly allowed).</summary>
    public const string PassengerAccess = "PassengerAccess";

    /// <summary>Bus providers / operators (admins implicitly allowed).</summary>
    public const string ProviderAccess = "ProviderAccess";

    /// <summary>Any authenticated realm role (catalog / browse APIs).</summary>
    public const string AuthenticatedAccess = "AuthenticatedAccess";
}
