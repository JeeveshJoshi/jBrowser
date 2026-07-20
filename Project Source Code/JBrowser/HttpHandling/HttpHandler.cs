using System.Net.Http;
using System.Threading.Tasks;

namespace JBrowser.HttpHandling
{
    /*
     * Manages all the HTTP operations
     */
    public class HttpHandler
    {
        private readonly HttpClient _client;

        public HttpHandler()
        {
            _client = new HttpClient();
        }

        /*
         * Method to asynchronously fetche the web content of the specified URL
         * 
         * input param 
         * url - String param which is the url to be called by the browser
         */
        public async Task<string> FetchWebContent(string url)
        {
            HttpResponseMessage response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        /*
         * Method to asynchronously fetch the complete HTTP response for a specified URL.
         * 
         * input param 
         * url - String param which is the url to be called by the browser
         */
        public async Task<HttpResponseMessage> FetchHttpResponse(string url)
        {
            HttpResponseMessage response = await _client.GetAsync(url);
            //response.EnsureSuccessStatusCode();
            return response;
        }

        /*
         * Utility method to fix the url, if the start of the browser does not have 
         * a https or http, this method will append it to the start of the string
         * 
         * input param 
         * url - String param which is the url to be called by the browser
         */
        public string ensureUrlFormat(string inputUrl)
        {
            if (!inputUrl.StartsWith("http://") && !inputUrl.StartsWith("https://"))
            {
                return "http://" + inputUrl;
            }
            return inputUrl;
        }
    }
}
