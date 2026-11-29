using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_ostapchuk.Data;
using wt_lab5_5razor_ostapchuk.Models;

namespace wt_lab5_5razor_ostapchuk.Pages.Memberships;

public class EditModel : PageModel
{
    [BindProperty]
    public Membership Membership { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var item = MembershipStore.Memberships.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        
        Membership = item;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        var existing = MembershipStore.Memberships.FirstOrDefault(x => x.Id == Membership.Id);
        if (existing == null) return NotFound();

        existing.Name = Membership.Name;
        existing.Category = Membership.Category;
        existing.Price = Membership.Price;
        existing.IsAvailable = Membership.IsAvailable;

        return RedirectToPage("./Index");
    }
}