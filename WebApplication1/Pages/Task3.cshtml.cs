using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Task3 : PageModel
    {
        private readonly ILogger<Task3> _logger;

        public string CurrentDate { get; private set; } 
        public string CurrentTime { get; private set; }


        public Task3(ILogger<Task3> logger)
        {
            _logger = logger;
            CurrentDate = DateTime.Now.ToShortDateString();
            CurrentTime = DateTime.Now.ToShortTimeString();
        }

        public void OnGet()
        {
            CurrentDate = DateTime.Now.ToShortDateString();
            CurrentTime = DateTime.Now.ToShortTimeString();

        }
    }
}
