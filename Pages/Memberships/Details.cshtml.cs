using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_ostapchuk.Data;
using wt_lab5_5razor_ostapchuk.Models;

namespace wt_lab5_5razor_ostapchuk.Pages.Memberships;

public class DetailsModel : PageModel
{
    public Membership? Membership { get; set; }

    public IActionResult OnGet(int id)
    {
        Membership = MembershipStore.Memberships.FirstOrDefault(x => x.Id == id);
        if (Membership == null) return NotFound();
        return Page();
    }
}