using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class TestModel : PageModel
    {
        // Mark properties as nullable to avoid CS8618 warnings
        public string? Text { get; set; }
        public string? WelcomeText { get; set; }

        private readonly IConfiguration _configuration;

        public TestModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void OnGet()
        {
            Text = "Hello World!";
            WelcomeText = _configuration["ApplicationInfo:WelcomeText"];
        }
    }
}
