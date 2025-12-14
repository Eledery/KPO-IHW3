namespace Commons.Factory
{
    public class HttpClientFactory
    {
        public HttpClient CreateClient(string url)
        {
            var client = new HttpClient()
            {
                BaseAddress = new Uri(url)
            };
            return client;
        }
    }
}
