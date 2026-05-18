using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class AdminAuthService
    {
        private readonly AdminRepo repo;

        public AdminAuthService(AdminRepo repo)
        {
            this.repo = repo;
        }

        public bool ValidateAdminLogin(string username, string password)
        {
            var admin = repo.VerifyCredentials(username, password);
            return admin != null;
        }
    }
}
