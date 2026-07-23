namespace CalcadosStore.Web.Infrastructure;

/// <summary>
/// A guest shopper needs a stable identity for their cart before they create an account.
/// We store a random Guid in a long-lived cookie; CartService.MergeAnonymousCartIntoCustomerAsync
/// folds it into the customer's cart the moment they log in.
/// </summary>
public static class AnonymousCartHelper
{
    private const string CookieName = "cs_anon_id";

    public static string GetOrCreateAnonymousId(HttpContext httpContext)
    {
        if (httpContext.Request.Cookies.TryGetValue(CookieName, out var existing) && !string.IsNullOrWhiteSpace(existing))
            return existing;

        var newId = Guid.NewGuid().ToString("N");
        httpContext.Response.Cookies.Append(CookieName, newId, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(90),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });
        return newId;
    }
}
