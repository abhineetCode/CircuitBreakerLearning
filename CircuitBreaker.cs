using Polly.CircuitBreaker;


namespace CircuitBreakerLearning
{
    public interface IJokeService
    {
        public Task<string> GetRandomJokes();
    }

   public class JokeService : IJokeService
    {
        private IHttpClientFactory _httpClientFactory;
        public JokeService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<string> GetRandomJokes()
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("JokeServiceClient");
                var response = await httpClient.GetAsync("/random_joke");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return content;
                }
                return "Error Occurred";
            }
            catch (BrokenCircuitException ex)
            {
                return $"Circuit is open. Please try again later.{ex.Message}";
            }
            catch (HttpRequestException ex)
            {
                return $"Request failes. StatusCode={ex.StatusCode}, Message={ex.Message}";
            }
        }
    
    }
}

