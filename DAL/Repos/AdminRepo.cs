using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class AdminRepo
    {
        private readonly HospitalMgmtSysDbContext db;

        public AdminRepo(HospitalMgmtSysDbContext db)
        {
            this.db = db;
        }


        public AdminUser VerifyCredentials(string username, string password)
        {
            return db.AdminUsers.FirstOrDefault(a => a.Username == username && a.Password == password);
        }
    }
}
