using System;
using System.Collections.Generic;
using System.Text;

namespace Application.User
{
    public interface IUserService
    {
        public Task<List<UserDto>> GetUsers();
        public Task<UserDto?> GetUserById(uint id);
        public Task<bool> CreateUser(string username, string password, bool isAdmin);
        public Task<bool> UpdateUser(uint id, string username, string? password, bool isAdmin);
        public Task<bool> DeleteUser(uint id);
    }
}
