using System;
using System.Collections.Generic;
using System.Text;

namespace TopSpeed.Application.Services.Interface
{
    public interface IUserNameService
    {
        public Task<string> GetUserName(string UserId);
    }
}
