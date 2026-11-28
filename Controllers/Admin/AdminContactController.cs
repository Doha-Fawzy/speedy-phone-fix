using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/contacts")]
    public class AdminContactController : Controller
    {
        private readonly IContactMessageService _contactMessageService;

        public AdminContactController(IContactMessageService contactMessageService)
        {
            _contactMessageService = contactMessageService ?? throw new ArgumentNullException(nameof(contactMessageService));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(
            [FromQuery] string? status = null, 
            [FromQuery] string? search = null, 
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 50)
        {
            var pagedResult = await _contactMessageService.GetAllMessagesAsync(status, search, page, pageSize);
            var counts = await _contactMessageService.GetStatusCountsAsync();

            ViewBag.CurrentStatus = string.IsNullOrWhiteSpace(status) ? "All" : status;
            ViewBag.CurrentSearch = search;
            ViewBag.Counts = counts;

            return View("~/Views/Admin/Contact/Index.cshtml", pagedResult);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> Details(long id)
        {
            var message = await _contactMessageService.GetMessageByIdAsync(id);
            if (message == null)
            {
                TempData["ErrorMessage"] = "Message not found.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Admin/Contact/Details.cshtml", message);
        }

        [HttpPost("update-status")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus([FromForm] long id, [FromForm] string newStatus, [FromForm] string? returnUrl = null)
        {
            if (!ContactMessageStatus.IsValid(newStatus))
            {
                TempData["ErrorMessage"] = $"Invalid message status '{newStatus}'.";
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction(nameof(Index));
            }

            bool success = await _contactMessageService.UpdateMessageStatusAsync(id, newStatus);
            if (success)
            {
                TempData["SuccessMessage"] = $"Message #{id} status updated to '{newStatus}'.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update message status.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("delete/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            bool success = await _contactMessageService.DeleteMessageAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"Message #{id} has been permanently deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete the message.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
