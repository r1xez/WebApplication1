using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace WebApplication1.Pages
{
    public class Task4Model : PageModel
    {
        private readonly IConfiguration _configuration;

        
        public string Task4Text { get; set; }

        public Task4Model(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
            Task4Text = _configuration["Task4:Task4Text"];
        }
    }
}
