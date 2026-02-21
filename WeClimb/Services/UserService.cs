using WeClimb.Services; // adaugă asta dacă FirebaseService e în alt folder/namespace
using WeClimb.Models;

public class UserService
{
    private readonly FirebaseService _firebase;

    public UserService(FirebaseService firebase)
    {
        _firebase = firebase;
    }
    
    public async Task RegisterNewUserAsync(string email, string password,
        string username, string firstName,
        string secondName, string role, string bio,
        string profileImage, int age)
    {
        try
        {
            string uid = await _firebase.RegisterUserAsync(email, password);
            
            var user = new User(
                email,
                username,
                firstName,
                secondName,
                password,
                role,
                bio,
                profileImage,
                age
            );
    
            await _firebase.CreateUserAsync(uid, user);
        }
        catch (Exception ex)
        {
            throw new Exception("Authentication failed: " + ex.Message);
        }
    }
    
    public async Task<(string idToken, string uid)> LoginUser(string email, string password)
    {
        try
        {
            var (idToken, uid) = await _firebase.LoginUserAsync(email, password);
            return (idToken, uid);
        }
        catch (Exception ex)
        {
            throw new Exception("Login failed: " + ex.Message);
        }
    }
    
    public async Task<User?> GetUserProfile(string uid)
    {
        return await _firebase.GetUserAsync(uid);
    }
    
    public async Task CompleteRouteAsync(string userId, string routeId)
    {
        try
        {
            string documentId = $"{userId}_{routeId}";

            var link = new UserRouteLink
            {
                Id = documentId,
                UserId = userId,
                RouteId = routeId,
                CompletedAt = DateTime.UtcNow,
                Rating = 0,
                Like = false
            };

            await _firebase.SaveUserRouteLinkAsync(link);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la completarea traseului: " + ex.Message);
            throw;
        }
    }
    
    public async Task AddRatingToRouteAsync(string userId, string routeId, double rating)
    {
        try
        {
            await _firebase.UpdateUserRouteLinkAsync(userId, routeId, rating: rating, like: null);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la adăugarea ratingului: " + ex.Message);
            throw;
        }
    }

    public async Task SetLikeForRouteAsync(string userId, string routeId, bool like)
    {
        try
        {
            await _firebase.UpdateUserRouteLinkAsync(userId, routeId, rating: null, like: like);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la setarea like-ului: " + ex.Message);
            throw;
        }
    }

    public async Task EditUserPartialAsync(string userId, User userPatch)
    {
        var fields = new Dictionary<string, object>();

        if (userPatch.Username != null) fields["Username"] = userPatch.Username;
        if (userPatch.FirstName != null) fields["FirstName"] = userPatch.FirstName;
        if (userPatch.SecondName != null) fields["SecondName"] = userPatch.SecondName;
        if (userPatch.Email != null) fields["Email"] = userPatch.Email;
        if (userPatch.Password != null) fields["Password"] = userPatch.Password;
        if (userPatch.Role != null) fields["Role"] = userPatch.Role;
        if (userPatch.ProfileImage != null) fields["ProfileImage"] = userPatch.ProfileImage;
        if (userPatch.Bio != null) fields["Bio"] = userPatch.Bio;
        if (userPatch.Age != 0) fields["Age"] = userPatch.Age;
        fields["isAdult"] = userPatch.Age >= 18;

        await _firebase.PatchUserProfileAsync(userId, fields);
    }
    
    public async Task CreateNewRouteAsync(string createdById, string name, string difficulty, string location, string routeType, string imageUrl, string videoUrl)
    {
        var route = new ClimbingRoute
        {
            CreatedById = createdById,
            Name = name,
            Difficulty = difficulty,
            Location = location,
            RouteType = routeType,
            ImageUrl = imageUrl,
            VideoUrl = videoUrl,
            CreatedAt = DateTime.UtcNow,
            Deleted = false,
            AverageRating = 0.0
        };

        await _firebase.CreateRouteAsync(route);
    }
    
    public async Task EditRoutePartialAsync(string routeId, ClimbingRoute routePatch)
    {
        var fields = new Dictionary<string, object>();

        if (!string.IsNullOrWhiteSpace(routePatch.Name)) fields["Name"] = routePatch.Name;
        if (!string.IsNullOrWhiteSpace(routePatch.Difficulty)) fields["Difficulty"] = routePatch.Difficulty;
        if (!string.IsNullOrWhiteSpace(routePatch.Location)) fields["Location"] = routePatch.Location;
        if (!string.IsNullOrWhiteSpace(routePatch.RouteType)) fields["RouteType"] = routePatch.RouteType;
        if (!string.IsNullOrWhiteSpace(routePatch.ImageUrl)) fields["ImageUrl"] = routePatch.ImageUrl;
        if (!string.IsNullOrWhiteSpace(routePatch.VideoUrl)) fields["VideoUrl"] = routePatch.VideoUrl;
        if (routePatch.AverageRating != 0) fields["AverageRating"] = routePatch.AverageRating;
        if (!string.IsNullOrWhiteSpace(routePatch.CreatedById)) fields["CreatedById"] = routePatch.CreatedById;
        if (routePatch.Deleted) fields["Deleted"] = true;

        await _firebase.PatchRouteAsync(routeId, fields);
    }
    public async Task SoftDeleteRouteAsync(string routeId)
    {
        try
        {
            await _firebase.MarkRouteAsDeletedAsync(routeId);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la ștergerea traseului (soft delete): " + ex.Message);
            throw;
        }
    }
    public async Task<ClimbingRoute?> GetRouteByIdAsync(string routeId)
    {
        return await _firebase.GetRouteAsync(routeId);
    }
    public async Task<List<ClimbingRoute>> GetCompletedRoutesForUserAsync(string userId)
    {
        var completedLinks = await _firebase.GetCompletedRouteLinksAsync(userId);
        var completedRoutes = new List<ClimbingRoute>();

        foreach (var link in completedLinks)
        {
            var route = await _firebase.GetRouteAsync(link.RouteId);
            if (route != null)
                completedRoutes.Add(route);
        }

        return completedRoutes;
    }
    public async Task AddCommentToRouteAsync(string userId, string routeId, string text)
    {
        try
        {
            await _firebase.AddCommentaryAsync(userId, routeId, text);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la adăugarea comentariului: " + ex.Message);
            throw;
        }
    }

}