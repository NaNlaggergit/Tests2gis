using NUnit.Framework.Legacy;
using RestSharp;
using System.Globalization;
using System.Net;

namespace FavoritesApiTests
{
    [TestFixture]
    public class FavoritesTests
    {
        private const string BaseUrl = "https://regions-test.2gis.com";
        private RestClient _client;
        private CookieContainer _cookieContainer;
        [SetUp]
        public void SetUp()
        {
            _cookieContainer = new CookieContainer();

            var options = new RestClientOptions(BaseUrl)
            {
                CookieContainer = _cookieContainer
            };
            _client = new RestClient(options);
        }

        private string GetToken()
        {
            var request = new RestRequest("/v1/auth/tokens", Method.Post);
            var response = _client.Execute(request);
            var tokenCookie = response.Cookies.FirstOrDefault(c => c.Name == "token");
            _cookieContainer.Add(tokenCookie);
            ClassicAssert.IsNotNull(tokenCookie, "Token cookie not found");
            return tokenCookie.Value;
        }

        private RestRequest CreateFavoritesRequest(object body)
        {
            var request = new RestRequest("/v1/favorites", Method.Post);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            foreach (var prop in body.GetType().GetProperties())
            {
                var value = prop.GetValue(body);
                string stringValue;

                switch (value)
                {
                    case double d:
                        stringValue = d.ToString(CultureInfo.InvariantCulture);
                        break;
                    default:
                        stringValue = value.ToString();
                        break;
                }
                request.AddParameter(prop.Name, stringValue);
            }
                return request;
        }

        [Test]
        public void CreateFavorite_Minimal()
        {
            string token = GetToken();
            var reqBody = new { title = "Home", lat = 55.028254, lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Content, Does.Contain("\"title\": \"Home\""));
            Assert.That(response.Content, Does.Contain("\"lat\": 55.028254"));
            Assert.That(response.Content, Does.Contain("\"lon\": 82.918501"));
        }

        [Test]
        public void CreateFavorite_Color()
        {
            string token = GetToken();
            var reqBodyGreen = new { title = "Work", lat = 55.028254, lon = 82.918501, color = "GREEN" };
            var reqBodyBlue = new { title = "Work", lat = 55.028254, lon = 82.918501, color = "BLUE" };
            var reqBodyRed = new { title = "Work", lat = 55.028254, lon = 82.918501, color = "RED" };
            var reqBodyYellow = new { title = "Work", lat = 55.028254, lon = 82.918501, color = "YELLOW" };

            var request = CreateFavoritesRequest(reqBodyGreen);
            var response = _client.Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Content, Does.Contain("\"color\": \"GREEN\""));

            request = CreateFavoritesRequest(reqBodyBlue);
            response = _client.Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Content, Does.Contain("\"color\": \"BLUE\""));

            request = CreateFavoritesRequest(reqBodyRed);
            response = _client.Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Content, Does.Contain("\"color\": \"RED\""));

            request = CreateFavoritesRequest(reqBodyYellow);
            response = _client.Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Content, Does.Contain("\"color\": \"YELLOW\""));
        }

        [Test]
        public void CreateFavorite_MissingTitle()
        {
            string token = GetToken();
            var reqBody = new { lat = 55.028254, lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_MisisingLat()
        {
            string token = GetToken();
            var reqBody = new { title = "Home", lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_MisisingLon()
        {
            string token = GetToken();
            var reqBody = new { title = "Home", lat = 55.028254 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_EmptyTitle()
        {
            string token = GetToken();
            var reqBody = new { title = "", lat = 55.028254, lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_InvalidColor()
        {
            string token = GetToken();
            var reqBody = new { title = "BadColor", lat = 55.028254, lon = 82.918501, color = "BLACK" };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_TooLongTitle()
        {
            string token = GetToken();
            var longTitle = new string('A', 1000);
            var reqBody = new { title = longTitle, lat = 55.028254, lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_InvalidCoordinates()
        {
            string token = GetToken();
            var reqBody = new { title = "BadCoord", lat = 999, lon = 999 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.GreaterThanOrEqualTo(400));
        }

        [Test]
        public void CreateFavorite_ExpiredToken()
        {
            string token = GetToken();
            Thread.Sleep(2000); // Ждём 2 секунды, токен протухает
            var reqBody = new { title = "Expired", lat = 55.028254, lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.EqualTo(401).Or.EqualTo(403));
        }

        [Test]
        public void CreateFavorite_CyrillicTitle()
        {
            string token = GetToken();
            var reqBody = new { title = "Дом №12, ул. Ленина!", lat = 55.028254, lon = 82.918501 };
            var request = CreateFavoritesRequest(reqBody);
            var response = _client.Execute(request);

            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Content, Does.Contain("Дом №12, ул. Ленина!"));
        }
    }
}