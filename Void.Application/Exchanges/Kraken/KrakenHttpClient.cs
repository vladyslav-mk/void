using Void.Application.Exchanges.Kraken.Contracts;

namespace Void.Application.Exchanges.Kraken;

public class KrakenHttpClient : IKrakenExchange
{
    private readonly HttpClient httpClient;

    public KrakenHttpClient(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<KrakenWrapper<KrakenTicker>> GetTickerInformation(CancellationToken cancellationToken = default)
    {
        var httpMethod = HttpMethod.Get;
        var route = "/0/public/Ticker";

        var request = new HttpRequestMessage(httpMethod, route);
        var response = await httpClient.SendAsync(request, cancellationToken);
        return await response.Content.ReadAsAsync<KrakenWrapper<KrakenTicker>>(cancellationToken);
    }

    public async Task<KrakenWrapper<KrakenOrderBook>> GetOrderBook(string pair, CancellationToken cancellationToken = default)
    {
        var httpMethod = HttpMethod.Get;
        var route = "/0/public/Depth";
        var query = $"?pair={pair}";

        var request = new HttpRequestMessage(httpMethod, route + query);
        var response = await httpClient.SendAsync(request, cancellationToken);
        return await response.Content.ReadAsAsync<KrakenWrapper<KrakenOrderBook>>(cancellationToken);
    }
}
