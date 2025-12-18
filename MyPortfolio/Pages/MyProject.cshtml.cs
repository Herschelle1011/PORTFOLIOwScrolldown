using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyPortfolio.Models;

namespace MyPortfolio.Pages
{
    public class MyProjectModel : PageModel
    {
        [BindProperty]
        public MyPortfolio.Models.Project MyProject { get; set; }

        public void OnGet()
        {

        }
    }
}
