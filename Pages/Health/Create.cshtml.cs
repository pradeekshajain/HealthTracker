using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HealthTracker.Models;

namespace HealthTracker.Pages.Health
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public HealthEntry Entry { get; set; }

        public bool IsSubmitted { get; set; }

        public void OnGet()
        {
            Entry = new HealthEntry();
            IsSubmitted = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                IsSubmitted = false;
                return Page();
            }

            IsSubmitted = true;
            return Page();
        }
    }
}