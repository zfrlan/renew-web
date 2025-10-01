using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;


namespace ppa_web2a.Pages;

public class ContactModel : PageModel
{
    private readonly ILogger<ContactModel> _logger;
    private readonly HttpClient _httpClient;

    private readonly IConfiguration _configuration;

    public ContactModel(IHttpClientFactory httpClientFactory, ILogger<ContactModel> logger,
     IConfiguration configuration)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient("ppaApiClient");
        _configuration = configuration;




    }

    [BindProperty]
    public ContactInputModel Contact { get; set; }
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page(); // Ako validacija ne prođe, ostani na stranici
        }



        var captchaResponse = Request.Form["g-recaptcha-response"].ToString();


        if (!await VerifyCaptcha(captchaResponse))
        {
            ModelState.AddModelError(string.Empty, "Please confirm that you are not a robot.");
            return Page();
        }

        try
        {




            Contact.ApiKey = _configuration["EmailSettings:ApiKey"] ?? "";
            Contact.Subject = _configuration["EmailSettings:Subject"] ?? "";

            var apiMethod = _configuration["EmailSettings:ApiMethod"] ?? "";
            var jsonContent = JsonSerializer.Serialize(Contact);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Poziv API-ja
            HttpResponseMessage response = await _httpClient.PostAsync(apiMethod, content);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Message sent successfully!";
                return RedirectToPage("Success");
            }
            else
            {
                _logger.LogError("Greška pri slanju poruke. HTTP Status: {StatusCode}", response.StatusCode);
                ModelState.AddModelError(string.Empty, "Error sending message.");
                return Page();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška prilikom poziva API-ja.");
            ModelState.AddModelError(string.Empty, "An error occurred. Please try again.");
            return Page();
        }
    }

    private async Task<bool> VerifyCaptcha(string captchaResponse)
    {
        var secret = "6LejLrcrAAAAAGtFDkInwxFm6YfJNRovt8QfF-zZ"; // tajni ključ sa Google-a
        using var client = new HttpClient();
        var response = await client.PostAsync(
            $"https://www.google.com/recaptcha/api/siteverify?secret={secret}&response={captchaResponse}",
            null);

        var json = await response.Content.ReadAsStringAsync();
        var captchaResult = JsonSerializer.Deserialize<RecaptchaVerifyResponse>(json);

        return captchaResult?.success ?? false;
    }

    private class RecaptchaVerifyResponse
    {
        public bool success { get; set; }
        public string? challenge_ts { get; set; }
        public string? hostname { get; set; }
    }

    public class ContactInputModel
    {
        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Name")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Mail")]
        public required string Mail { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Phone")]
        public required string Phone { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [Display(Name = "Message")]
        public required string Message { get; set; }

        public required string ApiKey { get; set; } = "1234-5678";  /// todo - staviti u appsetings.json
        public required string Subject { get; set; } = "Contact form ( public web)";  /// todo - staviti u appsetings.json
    }
}
