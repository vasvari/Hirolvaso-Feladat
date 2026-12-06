using System.Net.Http.Json;

namespace Hirolvaso.Repositories
{
    public enum OldalTipus
    {
        Hatterkep,
        Hirek,
    }

    public class GenericAPIRepository<T>
    {
        private const string HATTERKEP_PATH = "https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n=1";
        private const string HIREK_PATH = "https://api.rss2json.com/v1/api.json?rss_url=https%3A%2F%2Fwww.gsplus.hu%2Fsite%2Frss%2Frss.xml";

        private readonly string url;
        private readonly HttpClient httpClient;

        public GenericAPIRepository(OldalTipus tipus)
        {
            httpClient = new();
            url = string.Empty;
            switch (tipus)
            {
                case OldalTipus.Hatterkep:
                    url = HATTERKEP_PATH;
                    break;
                case OldalTipus.Hirek:
                    url = HIREK_PATH;
                    break;
            }
        }

        public async Task<T> GetValueAsync()
        {
            return await httpClient.GetFromJsonAsync<T>(url) ?? throw new InvalidOperationException("Failed to retrieve data");
        }
    }
}
