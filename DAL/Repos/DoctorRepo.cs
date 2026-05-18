using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class DoctorRepo
    {
        private readonly HospitalMgmtSysDbContext db;
        public DoctorRepo(HospitalMgmtSysDbContext db)
        {
            this.db = db;
        }

        public bool Create(Doctor d)
        {
            db.Doctors.Add(d);
            return db.SaveChanges() > 0;
        }

        public Doctor Get(int id)
        {
            return db.Doctors.Find(id);
        }

        public List<Doctor> Get()
        {
            return db.Doctors.ToList();
        }

        public bool Update(Doctor d)
        {
            var exobj = Get(d.Id);
            if (exobj == null) return false;
            db.Entry(exobj).CurrentValues.SetValues(d);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            if (exobj == null) return false;
            db.Doctors.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}
