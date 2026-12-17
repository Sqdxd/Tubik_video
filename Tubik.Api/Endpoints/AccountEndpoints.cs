using Tubik.Api.Models;
using Tubik.Api.Storage;

namespace Tubik.Api.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app, JsonDataStore dataStore)
    {
        app.MapPost("/api/register", (Credentials input) =>
        {
            var login = input.Login.Trim();
            if (login.Length < 3 || input.Password.Length < 3)
                return Results.BadRequest("Логин и пароль должны быть не короче 3 символов.");

            if (dataStore.Data.Users.Any(user =>
                    user.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
                return Results.Conflict("Этот логин уже занят.");

            var user = new User { Login = login, Password = input.Password, Role = "user" };
            dataStore.Data.Users.Add(user);
            dataStore.Save();

            return Results.Ok(new { user.Login, user.Role });
        });

        app.MapPost("/api/login", (Credentials input) =>
        {
            var user = dataStore.Data.Users.FirstOrDefault(user =>
                user.Login.Equals(input.Login.Trim(), StringComparison.OrdinalIgnoreCase)
                && user.Password == input.Password);

            return user is null
                ? Results.Unauthorized()
                : Results.Ok(new { user.Login, user.Role });
        });
    }
}
