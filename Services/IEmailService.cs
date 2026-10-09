using NeooreWebsite.ViewModels;

namespace NeooreWebsite.Services
{
    public interface IEmailService
    {
        Task<bool> SendContactEnquiryAsync(ContactViewModel model);
    }
}
