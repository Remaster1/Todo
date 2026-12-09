using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public interface IUserRepository
    {
        public Task<User?> GetUserById(uint id);
        public Task<int> CreateUser(User user);
        public Task<int> UpdateUser(User user);
        public Task<int> DeleteUser(User user);
        public Task<User?> GetUserByUsername(string username);
        public Task<List<User>> GetAllUsers();
}
}
