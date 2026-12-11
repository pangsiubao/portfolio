using System.Net.Http.Json;
using PortfolioApi.Dtos;

namespace PortfolioApi.Tests.Helpers;

// Doet in de tests wat de React-frontend doet: vóór elk POST/PUT/DELETE-verzoek
// eerst een vers CSRF-token ophalen en dat in de header X-CSRF-TOKEN meesturen.
public class CsrfHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get)
        {
            var tokenVerzoek = new HttpRequestMessage(HttpMethod.Get, new Uri(request.RequestUri!, "/api/auth/csrf"));
            var antwoord = await base.SendAsync(tokenVerzoek, cancellationToken);
            var csrf = await antwoord.Content.ReadFromJsonAsync<CsrfTokenDto>(cancellationToken);
            request.Headers.Add("X-CSRF-TOKEN", csrf!.Token);
        }
        return await base.SendAsync(request, cancellationToken);
    }
}