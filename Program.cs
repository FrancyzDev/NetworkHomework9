using Newtonsoft.Json;
using RestSharp;
using System.Net;
using System.Net.Mail;
using System.Text;

class MovieResponse
{
    [JsonProperty("docs")]
    public List<Movie>? Movies { get; set; }
}

class Rating
{
    [JsonProperty("filmCritics")]
    public float? rate { get; set; }
}

class Movie
{
    [JsonProperty("name")]
    public string? Name { get; set; }
    [JsonProperty("description")]
    public string? Description { get; set; }
    [JsonProperty("year")]
    public int? Year { get; set; }
    [JsonProperty("ageRating")]
    public int? AgeRating { get; set; }
    [JsonProperty("movieLength")]
    public int? Duration { get; set; }
    [JsonProperty("rating")]
    public Rating? Rating { get; set; }
}




class MovieApi
{
    private readonly RestClient client;

    public MovieApi(string baseUrl)
    {
        client = new RestClient(baseUrl);
    }

    public async Task<List<Movie>> GetMoviesByNameAsync(string film_name)
    {
        var request = new RestRequest($"v1.4/movie/search?page=1&limit=1&query={film_name}", Method.Get);
        request.AddHeader("Accept", "application/json");
        request.AddHeader("X-API-KEY", "DRAM4J9-PC74ZP7-J8GG2J5-5A1JKA0");
        try
        {
            var response = await client.ExecuteAsync(request);
            if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
            {
                var movieResponse = JsonConvert.DeserializeObject<MovieResponse>(response.Content);
                return movieResponse?.Movies ?? new List<Movie>();
            }
            else
            {
                Console.WriteLine($"Помилка запиту: {response.StatusCode} - {response.StatusDescription}");
                if (!string.IsNullOrEmpty(response.Content))
                {
                    Console.WriteLine("Відповідь сервера:");
                    Console.WriteLine(response.Content);
                }
                return new List<Movie>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка виконання запиту: {ex.Message}");
            return new List<Movie>();
        }
    }

    public async Task SendMovieData(string senderEmail, string senderPassword, string receiverEmail, Movie data)
    {
        var mail = new MailMessage();
        mail.From = new MailAddress(senderEmail);
        mail.To.Add(receiverEmail);
        mail.Subject = $"Фiльм \"{data.Name}\"";
        mail.Body = @"
                <html>
                <head>
                    <style>
                        body { font-family: 'Segoe UI', Arial, sans-serif; color: #333; background-color: #f5f5f5; padding: 20px; }
                        .container { max-width: 600px; margin: 0 auto; background-color: #fff; border-radius: 15px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); padding: 20px; }
                        h2 { color: #1a73e8; font-size: 28px; margin-bottom: 10px; }
                        p { font-size: 16px; line-height: 1.5; }
                        .highlight { background-color: #e8f0fe; padding: 15px; border-left: 4px solid #1a73e8; border-radius: 5px; }
                        .image-container { text-align: center; margin: 20px 0; }
                        img { max-width: 100%; height: auto; border-radius: 10px; border: 2px solid #ddd; }
                        .footer { font-size: 12px; color: #888; text-align: center; margin-top: 20px; }
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h2>Привіт це фiльм, який ти запросив!</h2>
                        <div class='highlight'>
                            <p>Назва: " + data.Name + @"</p>
                            <p>Опис: " + data.Description + @"</p>
                            <p>Год виходу: " + data.Year + @"</p>
                            <p>Возрастные ограничения: " + data.AgeRating + @"+</p>
                            <p>Тривалiсть: " + data.Duration + @" хвилин</p>
                            <p>Рейтинг: " + data.Rating.rate + @"/10</p>
                        </div>
                        <div class='footer'>
                            Відправлено: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + @"
                        </div>
                    </div>
                </body>
                </html>";
        mail.IsBodyHtml = true;
        var smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(senderEmail, senderPassword),
            EnableSsl = true
        };
        smtpClient.Send(mail);
    }
}

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var api = new MovieApi("https://api.kinopoisk.dev/");
        while (true)
        {
            Console.Write("Укажiть назву фiльму: ");
            var movie_name = Console.ReadLine();
            var movies = await api.GetMoviesByNameAsync(movie_name);
            if (movies != null && movies.Count > 0)
            {
                var target_movie = movies[0];
                Console.Write("Укажiть почту вiдправника: ");
                var sender_email = Console.ReadLine();
                Console.Write("Укажiть пароль вiдправника: ");
                var sender_password = Console.ReadLine();
                Console.Write("Укажiть почту одержувача: ");
                var receive_email = Console.ReadLine();
                await api.SendMovieData(sender_email, sender_password, receive_email, target_movie);
                Console.WriteLine($"Лист було вiдправлено на почту {receive_email}");
            }
            else
            {
                Console.WriteLine($"Фiльм не знайдено");
            }
        }
    }
}