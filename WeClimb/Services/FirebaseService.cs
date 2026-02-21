using System.Net.Http;
using System.Text;
using System.Text.Json;
using WeClimb.Models;

namespace WeClimb.Services
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;

        public FirebaseService()
        {
            _httpClient = new HttpClient();
        }

        // GET data from Firebase Realtime Database
        public async Task<string> GetDataAsync(string endpoint)
        {
            var url = $"{FirebaseConfig.DatabaseURL}{endpoint}.json?auth={FirebaseConfig.ApiKey}";
            var response = await _httpClient.GetAsync(url);
            return await response.Content.ReadAsStringAsync();
        }

        // POST data (add new child with auto-generated ID)
        public async Task<string> PostDataAsync(string endpoint, object data)
        {
            var url = $"{FirebaseConfig.DatabaseURL}{endpoint}.json?auth={FirebaseConfig.ApiKey}";
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }

        // Register a new user with Firebase Authentication
        public async Task<string> RegisterUserAsync(string email, string password)
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={FirebaseConfig.ApiKey}";

            var payload = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            var resultJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Firebase registration failed: {resultJson}");
            }

            using var doc = JsonDocument.Parse(resultJson);
            var uid = doc.RootElement.GetProperty("localId").GetString();
            return uid!;
        }

        // Save a new user's profile in Firebase Realtime Database
        public async Task<string> CreateUserAsync(string userId, User user)
        {
            var url = $"{FirebaseConfig.DatabaseURL}users/{userId}.json?auth={FirebaseConfig.ApiKey}";
            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<(string idToken, string uid)> LoginUserAsync(string email, string password)
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={FirebaseConfig.ApiKey}";

            var payload = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            var resultJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Login failed: {resultJson}");
            }

            using var doc = JsonDocument.Parse(resultJson);
            var idToken = doc.RootElement.GetProperty("idToken").GetString();
            var uid = doc.RootElement.GetProperty("localId").GetString();

            return (idToken!, uid!);
        }
        
        public async Task<User?> GetUserAsync(string userId)
        {
            var url = $"{FirebaseConfig.DatabaseURL}users/{userId}.json?auth={FirebaseConfig.ApiKey}";

            var response = await _httpClient.GetAsync(url);
            var resultJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode || string.IsNullOrWhiteSpace(resultJson) || resultJson == "null")
            {
                Console.WriteLine("User not found or fetch failed.");
                return null;
            }

            var user = JsonSerializer.Deserialize<User>(resultJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return user;
        }
        
        public async Task<string> SaveUserRouteLinkAsync(UserRouteLink link)
        {
            var documentId = link.Id;
            var url = $"{FirebaseConfig.DatabaseURL}user_trasee/{documentId}.json?auth={FirebaseConfig.ApiKey}";
            var json = JsonSerializer.Serialize(link);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }
        
        public async Task<string> UpdateUserRouteLinkAsync(string userId, string routeId, double? rating = null, bool? like = null)
        {
            string documentId = $"{userId}_{routeId}";
            var url = $"{FirebaseConfig.DatabaseURL}user_trasee/{documentId}.json?auth={FirebaseConfig.ApiKey}";

            // Creează un obiect parțial cu doar câmpurile ce trebuie actualizate
            var updateData = new Dictionary<string, object>();

            if (rating.HasValue)
                updateData["Rating"] = rating.Value;

            if (like.HasValue)
                updateData["Like"] = like.Value;

            if (updateData.Count == 0)
                throw new ArgumentException("Nu a fost specificat niciun câmp de actualizat.");

            var json = JsonSerializer.Serialize(updateData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), url) { Content = content };
            var response = await _httpClient.SendAsync(request);

            return await response.Content.ReadAsStringAsync();
        }
        
        public async Task<string> PatchUserProfileAsync(string userId, Dictionary<string, object> fieldsToUpdate)
        {
            if (fieldsToUpdate == null || fieldsToUpdate.Count == 0)
                throw new ArgumentException("Trebuie să specifici cel puțin un câmp de actualizat.");

            var url = $"{FirebaseConfig.DatabaseURL}users/{userId}.json?auth={FirebaseConfig.ApiKey}";
            var json = JsonSerializer.Serialize(fieldsToUpdate);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = content
            };

            var response = await _httpClient.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        
        public async Task<string> CreateRouteAsync(ClimbingRoute route)
        {
            var url = $"{FirebaseConfig.DatabaseURL}trasee.json?auth={FirebaseConfig.ApiKey}";
            var json = JsonSerializer.Serialize(route);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            return await response.Content.ReadAsStringAsync();
        }
        
        public async Task<string> PatchRouteAsync(string routeId, Dictionary<string, object> fieldsToUpdate)
        {
            if (fieldsToUpdate == null || fieldsToUpdate.Count == 0)
                throw new ArgumentException("Trebuie să specifici cel puțin un câmp de actualizat.");

            var url = $"{FirebaseConfig.DatabaseURL}trasee/{routeId}.json?auth={FirebaseConfig.ApiKey}";
            var json = JsonSerializer.Serialize(fieldsToUpdate);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = content
            };

            var response = await _httpClient.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> MarkRouteAsDeletedAsync(string routeId)
        {
            var url = $"{FirebaseConfig.DatabaseURL}trasee/{routeId}.json?auth={FirebaseConfig.ApiKey}";

            var updateData = new Dictionary<string, object>
            {
                { "Deleted", true }
            };

            var json = JsonSerializer.Serialize(updateData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = content
            };

            var response = await _httpClient.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<ClimbingRoute?> GetRouteAsync(string routeId)
        {
            var url = $"{FirebaseConfig.DatabaseURL}trasee/{routeId}.json?auth={FirebaseConfig.ApiKey}";

            var response = await _httpClient.GetAsync(url);
            var resultJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode || string.IsNullOrWhiteSpace(resultJson) || resultJson == "null")
            {
                Console.WriteLine("Traseul nu a fost găsit sau a apărut o eroare.");
                return null;
            }

            var route = JsonSerializer.Deserialize<ClimbingRoute>(resultJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return route;
        }
        public async Task<List<UserRouteLink>> GetCompletedRouteLinksAsync(string userId)
        {
            var url = $"{FirebaseConfig.DatabaseURL}user_trasee.json?orderBy=\"UserId\"&equalTo=\"{userId}\"&auth={FirebaseConfig.ApiKey}";
            var response = await _httpClient.GetAsync(url);
            var resultJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode || resultJson == "null")
                return new List<UserRouteLink>();

            var routeLinks = new List<UserRouteLink>();

            using var doc = JsonDocument.Parse(resultJson);
            foreach (var element in doc.RootElement.EnumerateObject())
            {
                var link = JsonSerializer.Deserialize<UserRouteLink>(element.Value.GetRawText(), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (link != null)
                    routeLinks.Add(link);
            }

            return routeLinks;
        }
        public async Task<string> AddCommentaryAsync(string userId, string routeId, string text)
        {
            // 1. Generează ID unic pentru comentariu
            string commentaryId = Guid.NewGuid().ToString();

            // 2. Creează obiect Commentary
            var commentary = new Commentary
            {
                Id = commentaryId,
                UserId = userId,
                Text = text,
                CreatedAt = DateTime.UtcNow,
                Deleted = false
            };

            // 3. Salvează în /commentary/{id}
            var commentUrl = $"{FirebaseConfig.DatabaseURL}commentary/{commentaryId}.json?auth={FirebaseConfig.ApiKey}";
            var commentJson = JsonSerializer.Serialize(commentary);
            var commentContent = new StringContent(commentJson, Encoding.UTF8, "application/json");
            var commentResponse = await _httpClient.PutAsync(commentUrl, commentContent);

            if (!commentResponse.IsSuccessStatusCode)
                throw new Exception("Eroare la salvarea comentariului.");

            // 4. Creează link CommentaryRouteLink
            var link = new CommentaryRouteLink(commentaryId, routeId);
            var linkJson = JsonSerializer.Serialize(link);
            var linkContent = new StringContent(linkJson, Encoding.UTF8, "application/json");
            var linkUrl = $"{FirebaseConfig.DatabaseURL}commentary_route_links/{link.Id}.json?auth={FirebaseConfig.ApiKey}";
            var linkResponse = await _httpClient.PutAsync(linkUrl, linkContent);

            if (!linkResponse.IsSuccessStatusCode)
                throw new Exception("Eroare la salvarea legăturii comentariu-traseu.");

            return commentaryId;
        }

    }
}
