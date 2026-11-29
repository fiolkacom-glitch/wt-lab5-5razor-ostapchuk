using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_ostapchuk.Data;
using wt_lab5_5razor_ostapchuk.Models;

namespace wt_lab5_5razor_ostapchuk.Pages.Memberships;

public class IndexModel : PageModel
{
    public List<Membership> Memberships { get; set; } = new();

    public void OnGet()
    {
        Memberships = MembershipStore.Memberships;
    }

    public IActionResult OnPostDelete(int id)
    {
        var item = MembershipStore.Memberships.FirstOrDefault(x => x.Id == id);
        if (item != null)
        {
            MembershipStore.Memberships.Remove(item);
        }
        return RedirectToPage("./Index");
    }
}