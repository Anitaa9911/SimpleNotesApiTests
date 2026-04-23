using NUnit.Framework;
using RestSharp;
using System.Text.Json;
using SimpleNotesApiTests.Models;
using System.Net;
using System.Linq;

namespace SimpleNotesApiTests
{
    public class SimpleNotesTests
    {
        private RestClient client;
        private string token;
        private static string? createdNoteId;

        [OneTimeSetUp]
        public void Setup()
        {
            string baseUrl = "http://144.91.123.158:5005/api";
            client = new RestClient(baseUrl);

            string email = "test1234@test.com";
            string password = "test123test";

            var loginRequest = new RestRequest("/User/Authorization", Method.Post);
            loginRequest.AddJsonBody(new
            {
                email,
                password
            });

            var response = client.Execute(loginRequest);

            var json = JsonSerializer.Deserialize<JsonElement>(response.Content!);
            token = json.GetProperty("accessToken").GetString()!;
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public void CreateNote_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/Note/Create", Method.Post);
            request.AddHeader("Authorization", $"Bearer {token}");

            request.AddJsonBody(new { });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(2)]
        public void CreateNote_WithRequiredFields_ShouldCreateSuccessfully()
        {
            var request = new RestRequest("/Note/Create", Method.Post);
            request.AddHeader("Authorization", $"Bearer {token}");

            request.AddJsonBody(new
            {
                title = "Test Note",
                description = "This is a test description that is definitely longer than thirty characters.",
                status = "New"
            });

            var response = client.Execute(request);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(
                response.Content!,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseDto!.Msg, Is.EqualTo("Note created successfully!"));
        }

        [Test, Order(3)]
        public void GetAllNotes_ShouldReturnNonEmptyList_AndStoreId()
        {
            var request = new RestRequest("/Note/AllNotes", Method.Get);
            request.AddHeader("Authorization", $"Bearer {token}");

            var response = client.Execute(request);

            var notes = JsonSerializer.Deserialize<List<NoteDto>>(
                JsonDocument.Parse(response.Content!)
                    .RootElement
                    .GetProperty("allNotes")
                    .GetRawText()
            );

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(notes, Is.Not.Null);
            Assert.That(notes!.Count, Is.GreaterThan(0));

            createdNoteId = notes.Last().Id;

            Assert.That(createdNoteId, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void EditNote_WithValidId_ShouldEditSuccessfully()
        {
            var request = new RestRequest($"/Note/Edit/{createdNoteId}", Method.Put);
            request.AddHeader("Authorization", $"Bearer {token}");

            request.AddJsonBody(new
            {
                title = "Edited Note",
                description = "This is an edited description that is also longer than thirty characters.",
                status = "Done"
            });

            var response = client.Execute(request);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(
                response.Content!,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseDto!.Msg, Is.EqualTo("Note edited successfully!"));
        }

        [Test, Order(5)]
        public void DeleteNote_WithValidId_ShouldDeleteSuccessfully()
        {
            var request = new RestRequest($"/Note/Delete/{createdNoteId}", Method.Delete);
            request.AddHeader("Authorization", $"Bearer {token}");

            var response = client.Execute(request);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(
                response.Content!,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseDto!.Msg, Is.EqualTo("Note deleted successfully!"));
        }
    }
}