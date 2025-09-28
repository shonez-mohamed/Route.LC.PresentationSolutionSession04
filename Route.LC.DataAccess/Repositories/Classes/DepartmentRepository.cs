using Route.LC.DataAccess.Data.Contexts;
using Route.LC.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route.LC.DataAccess.Repositories.Classes
{
    // Controller [PresentationLayer] ==> Service [BLL BusinessLogicLayer] ==> Repository [DAL DataAccessLayer]==> DbContext[DAL DataAccessLayer] ==> Database 
    // C# 12 .Net 8 Feature ==> Primary Constructor
    public class DepartmentRepository(ApplicationDbContext _dbContext) : IDepartmentRepository
    {
        //private readonly ApplicationDbContext _dbContext = dbContext; // Inside scope

        //public DepartmentRepository(ApplicationDbContext dbContext) //1] Injection Object needed
        //{
        //    _dbContext = dbContext;
        //}

        // 1] Injection Object needed ==> here inside constructor
        // 2] LifeTime [Memory]


        // 5 CRUD Operations

        // GetAll
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
                return _dbContext.Departments.ToList();
            else
                return _dbContext.Departments.AsNoTracking().ToList();

        }

        // GetById
        //public Department GetById(int id)
        //{
        //    var department = _dbContext.Departments.Find(id);
        //    return department;
        //}
        public Department GetById(int id) => _dbContext.Departments.Find(id);

        // Add
        public int Add(Department department)
        {
            _dbContext.Departments.Add(department); // Add Locally
            return _dbContext.SaveChanges();
            // _dbContext.Add(department);
            // _dbContext.Set<Department>().Add(department);
        }

        // Update
        public int Update(Department department)
        {
            _dbContext.Departments.Update(department);
            return _dbContext.SaveChanges(); // num of row affected
        }

        // Delete
        public int Remove(Department department)
        {
            _dbContext.Departments.Remove(department);
            return _dbContext.SaveChanges();
        }

     
    }
}
