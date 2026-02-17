using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Assignment2_RazorPages.Models;


namespace Assignment2_RazorPages.Pages
{
    public class IndexModel : PageModel
    {

        /* - Log OnGet and OnPost events in the Index Page View Model
    - Add an OnGet handler if necessary.
    - Log a message in the OnGet handler saying “Index OnGet”.
    - if PersonModel is not null
        - Log a message saying “Name={PersonModel.Name}”.
        - Log a message saying “Age={PersonModel.Age}”.
    - Add an OnPost handler.
    - Log a message just like in the OnGet handler except it should say OnPost. */
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public PersonModel? PersonModel { get; set; }

        
        public void OnGet()
        {
            _logger.LogInformation("Index OnGet");

            if (PersonModel != null)
            {
                _logger.LogInformation("Name={Name}", PersonModel.Name);
                _logger.LogInformation("Age={Age}", PersonModel.Age);
            }
        }

        public IActionResult OnPost()
        {
            _logger.LogInformation("Index OnPost");

            if (PersonModel != null)
            {
                _logger.LogInformation("Name={Name}", PersonModel.Name);
                _logger.LogInformation("Age={Age}", PersonModel.Age);
            }
            return RedirectToPagePreserveMethod("/Privacy");
        }
    }
}
