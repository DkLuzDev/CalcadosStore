using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CalcadosStore.Web.Areas.Admin.Controllers;

/// <summary>
/// Every controller under the Admin area inherits from here, so the [Area]/[Authorize]
/// rules are declared once instead of repeated on each controller.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public abstract class AdminBaseController : Controller
{
}
