using Imis.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Imis.Services
{
    public class UserService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly MyDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;
        public UserService(
            UserManager<IdentityUser> userManager, 
            MyDbContext context, 
            SignInManager<IdentityUser> signInManager
        )
        {
            _userManager = userManager;
            _context = context;
            _signInManager = signInManager;
        }
        public async Task<IdentityResult> ChangePasswordAsync(IdentityUser user, string oldPassword, string newPassword)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
            }
            else
            {
            }

            return result;
        }
    }
}
