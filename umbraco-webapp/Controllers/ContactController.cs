using Microsoft.AspNetCore.Mvc;
using umbraco_webapp.Models;

namespace umbraco_webapp.Controllers;

[Route("contact")]
public class ContactController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return View(new ContactFormModel());
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ContactFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        TempData["SuccessMessage"] = "Thank you! Your message has been sent.";
     
        return RedirectToAction(nameof(Index));
    }
}
