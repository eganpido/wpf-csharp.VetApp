using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstCustomerPetRepository
    {
        private vetappdbDataContext db = null;
        public MstCustomerPetRepository()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public MstArticlePetModel Get(int id)
        {
            var pet = from d in db.MstArticlePets
                      where d.Id == id
                      select new MstArticlePetModel
                      {
                          Id = d.Id,
                          CustomerId = d.CustomerId,
                          PetName = d.PetName,
                          Species = d.Species,
                          Breed = d.Breed,
                          DateOfBirth = d.DateOfBirth.ToString(),
                          Gender = d.Gender,
                          IsLocked = d.IsLocked,
                          CreatedById = d.CreatedById,
                          CreatedByUsername = d.MstUser.UserName,
                          CreatedDateTime = d.CreatedDateTime,
                          UpdatedById = d.UpdatedById,
                          UpdatedByUsername = d.MstUser1.UserName,
                          UpdatedDateTime = d.UpdatedDateTime
                      };
            return pet.Single();
        }
        public List<MstArticlePetModel> GetAll(int customerId)
        {
            var pets = from d in db.MstArticlePets
                       where d.CustomerId == customerId
                       select new MstArticlePetModel
                       {
                           Id = d.Id,
                           CustomerId = d.CustomerId,
                           PetName = d.PetName,
                           Species = d.Species,
                           Breed = d.Breed,
                           DateOfBirth = d.DateOfBirth.ToString(),
                           Gender = d.Gender,
                           IsLocked = d.IsLocked,
                           CreatedById = d.CreatedById,
                           CreatedByUsername = d.MstUser.UserName,
                           CreatedDateTime = d.CreatedDateTime,
                           UpdatedById = d.UpdatedById,
                           UpdatedByUsername = d.MstUser1.UserName,
                           UpdatedDateTime = d.UpdatedDateTime
                       };

            return pets.ToList();
        }
        public int AddRecord(MstArticlePetModel record)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            if (record != null)
            {
                DateTime? dateOfBirth = null;
                if(record.DateOfBirth != null)
                {
                    dateOfBirth = Convert.ToDateTime(record.DateOfBirth);
                }
                MstArticlePet newRecord = new MstArticlePet()
                {
                    Id = record.Id,
                    CustomerId = record.CustomerId,
                    PetName = record.PetName,
                    Species = record.Species,
                    Breed = record.Breed,
                    DateOfBirth = dateOfBirth,
                    Gender = record.Gender,
                    IsLocked = true,
                    CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    CreatedDateTime = DateTime.Now,
                    UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    UpdatedDateTime = DateTime.Now
                };
                db.MstArticlePets.InsertOnSubmit(newRecord);
                db.SubmitChanges();
                return newRecord.Id;
            }
            else
            {
                return 0;
            }
        }
        public void UpdateRecord(MstArticlePetModel data)
        {
            DateTime? dateOfBirth = null;
            var record = (from d in db.MstArticlePets where d.Id == data.Id select d).Single();
            if (record != null)
            {
                if (record.DateOfBirth != null)
                {
                    dateOfBirth = Convert.ToDateTime(record.DateOfBirth);
                }
                record.PetName = data.PetName;
                record.Species = data.Species;
                record.Breed = data.Breed;
                record.DateOfBirth = dateOfBirth;
                record.Gender = data.Gender;
                record.IsLocked = true;
                record.UpdatedById = data.UpdatedById;
                record.UpdatedDateTime = DateTime.Now;

                db.SubmitChanges();
            }
        }
        public void UpdateIsLocked(int id)
        {
            var record = (from d in db.MstArticlePets where d.Id == id select d).Single();
            if (record != null)
            {
                if (record.IsLocked == true)
                {
                    record.IsLocked = false;
                }
                else
                {
                    record.IsLocked = true;
                }
                db.SubmitChanges();
            }
        }
        public void DeleteRecord(int id)
        {
            var record = (from d in db.MstArticlePets where d.Id == id select d).Single();
            if (record != null)
            {
                db.MstArticlePets.DeleteOnSubmit(record);
                db.SubmitChanges();
            }
        }
    }
}
