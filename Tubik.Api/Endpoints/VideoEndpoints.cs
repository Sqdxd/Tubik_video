using Tubik.Api.Models;
using Tubik.Api.Storage;

namespace Tubik.Api.Endpoints;

public static class VideoEndpoints
{
    public static void MapVideoEndpoints(this WebApplication app, JsonDataStore dataStore)
    {
        app.MapGet("/api/videos", () =>
            dataStore.Data.Videos.OrderByDescending(video => video.Id));

        app.MapPost("/api/videos", async (string login, string title, IFormFile file) =>
        {
            var user = dataStore.Data.Users.FirstOrDefault(user => user.Login == login);
            if (user is null) return Results.Unauthorized();
            if (file.Length == 0 || !file.ContentType.StartsWith("video/"))
                return Results.BadRequest("Выберите видеофайл.");

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(dataStore.UploadsFolder, fileName);
            await using (var stream = File.Create(filePath))
                await file.CopyToAsync(stream);

            var video = new Video
            {
                Id = dataStore.Data.Videos.Count == 0
                    ? 1
                    : dataStore.Data.Videos.Max(video => video.Id) + 1,
                Title = title.Trim(),
                Author = user.Login,
                FileName = fileName
            };

            dataStore.Data.Videos.Add(video);
            dataStore.Save();
            return Results.Ok(video);
        }).DisableAntiforgery();

        app.MapPost("/api/videos/{id:int}/reaction", (int id, ReactionInput input) =>
        {
            if (!dataStore.Data.Users.Any(user => user.Login == input.Login))
                return Results.Unauthorized();

            var video = dataStore.Data.Videos.FirstOrDefault(video => video.Id == id);
            if (video is null) return Results.NotFound();

            var reaction = video.Reactions.FirstOrDefault(item => item.Login == input.Login);
            var newReaction = input.Liked ? "like" : input.Disliked ? "dislike" : "";

            if (reaction is not null)
            {
                if (reaction.Type == "like") video.Likes--;
                if (reaction.Type == "dislike") video.Dislikes--;
                reaction.Type = newReaction;
            }
            else
            {
                reaction = new VideoReaction { Login = input.Login, Type = newReaction };
                video.Reactions.Add(reaction);
            }

            if (newReaction == "like") video.Likes++;
            if (newReaction == "dislike") video.Dislikes++;

            dataStore.Save();
            return Results.Ok(video);
        });

        app.MapDelete("/api/videos/{id:int}", (int id, string login) =>
        {
            var user = dataStore.Data.Users.FirstOrDefault(user =>
                user.Login == login && user.Role == "admin");
            if (user is null) return Results.Forbid();

            var video = dataStore.Data.Videos.FirstOrDefault(video => video.Id == id);
            if (video is null) return Results.NotFound();

            dataStore.Data.Videos.Remove(video);
            if (video.FileName.Length > 0)
                File.Delete(Path.Combine(dataStore.UploadsFolder, video.FileName));

            dataStore.Save();
            return Results.NoContent();
        });
    }
}
