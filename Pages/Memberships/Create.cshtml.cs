using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_ostapchuk.Data;
using wt_lab5_5razor_ostapchuk.Models;

namespace wt_lab5_5razor_ostapchuk.Pages.Memberships;

public class CreateModel : PageModel
{
    [BindProperty]
    public Membership Membership { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        Membership.Id = MembershipStore.Memberships.Any()
            ? MembershipStore.Memberships.Max(x => x.Id) + 1
            : 1;

        MembershipStore.Memberships.Add(Membership);
        return RedirectToPage("./Index");
    }
}