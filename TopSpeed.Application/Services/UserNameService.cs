using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using TopSpeed.Application.Services.Interface;

namespace TopSpeed.Application.Services
{
    public class UserNameService : IUserNameService
    {

        private readonly UserManager<IdentityUser> _userManager;

        public UserNameService(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

         public async Task<string> GetUserName(string UserId)
        {
            if (string.IsNullOrEmpty(UserId))
            {
                return string.Empty;
            }

            var user = await _userManager.FindByIdAsync(UserId);

            if (user != null)
            {
                return user.UserName;
            }

            return "NB";
        }
    }
}
