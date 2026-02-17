using Assignment2_RazorPages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Xml.Linq;


namespace Assignment2_RazorPages.Pages
{
    public class PrivacyModel : PageModel
    {
        /*- Privacy Page View-Model
    - Add a bound property to the Privacy page View-Model (code behind) that is of type PersonModel? (the question mark means it can be a null value).
    - Add an OnGet handler (if necessary).
    - Log a message in the OnGet handler saying “Privacy OnGet”.
    - if PersonModel is not null
    - Log a message saying “Name={PersonModel.Name}”.
    - Log a message saying “Age={PersonModel.Age}”.
    - Do the same for the OnPost handler. */
        private readonly ILogger<PrivacyModel> _logger;

        public PrivacyModel(ILogger<PrivacyModel> logger)
        {
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public PersonModel? PersonModel { get; set; }

        public void OnGet()
        {
            _logger.LogInformation("Privacy OnGet");
              
            if (PersonModel != null)
            {
                _logger.LogInformation("Name={Name}", PersonModel.Name);
                _logger.LogInformation("Age={Age}", PersonModel.Age);
            }
        }

        public void OnPost()
        {
            _logger.LogInformation("Privacy OnPost");

            if (PersonModel != null)
            {
                _logger.LogInformation("Name={Name}", PersonModel.Name);
                _logger.LogInformation("Age={Age}", PersonModel.Age);
            }
        }
    }

}
