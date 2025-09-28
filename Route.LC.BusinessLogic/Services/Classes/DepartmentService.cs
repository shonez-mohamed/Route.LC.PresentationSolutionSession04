using Route.LC.BusinessLogic.DTOS;
using Route.LC.BusinessLogic.Factories;
using Route.LC.BusinessLogic.Services.Interfaces;
using Route.LC.DataAccess.Data.Contexts;
using Route.LC.DataAccess.Repositories.Interfaces;

namespace Route.LC.BusinessLogic.Services.Classes
{
    public class DepartmentService(IDepartmentRepository _departmentRepository) : IDepartmentService
    {
        // Methods ==> Repository
        private readonly IDepartmentRepository _departmentRepository = _departmentRepository;

        public void Test(int id)
        {
            // create object from DepartmentService depends on create object from DepatmentRepository and create object from DepatmentRepository depends on create object from ApplicationDbContext and  create object from ApplicationDbContext depends on having options 
            //DepartmentRepository departmentRepository = new DepartmentRepository(new ApplicationDbContext()); // ==> So allow dependency injection

            var result = _departmentRepository.GetById(id);
        }

        // GetAll ==> Id , Code , Name , Description , DateOffCreation [Date part only]
        // Using DTO (Data Transfer Object) ==> we using it inside ServiceLayer
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            // Call GetAll Method in Repo
            var departments = _departmentRepository.GetAll();
            //return departments; // Model 
            //return departments.Select(d => new DepartmentDto() { 
            //     DeptId = d.Id,
            //     Code = d.Code,
            //     Name = d.Name,
            //     Description = d.Description,
            //     DateOfCreation = d.CreatedOn.HasValue ? DateOnly.FromDateTime(d.CreatedOn.Value) : default
            //});

            // Using Extention Method Mapping
            return departments.Select(d => d.ToDepartmentDto());
        }

        // GetById
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var department = _departmentRepository.GetById(id);
            //if(department == null) 
            //{
            //    return null;
            //}
            //Mapping ==> Depatment to DepartmentDetailsDto
            // Manual Mapping
            //return new DepartmentDetailsDto()
            //{
            //    Id = department.Id,
            //    Code = department.Code,
            //    Name = department.Name,
            //    Description = department.Description,
            //    CreatedBy = department.CreatedBy,
            //    IsDeleted = department.IsDeleted,
            //    ModifiedBy = department.ModifiedBy,
            //    CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value) : default,
            //    ModifiedOn = department.ModifiedOn.HasValue? DateOnly.FromDateTime(department.ModifiedOn.Value) : default
            //};

            // Constructor Mapping ==> not good in readability 
            //return new DepartmentDetailsDto(department);

            // Using Extention Method Mapping
            //return department.ToDepartmentDetailsDto();

            return department is null ? null : department.ToDepartmentDetailsDto();

        }

        // Mapping Types : 
        // 1. Manual Mapping
        // 2. Auto Mapping ==> AutoMapper (Nuget Package)
        // 3. Extention Method Mapping
        // 4. Constructor Mapping

        // Add
        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            //var department = departmentDto.ToEntity(); // Extention Method Mapping
            return _departmentRepository.Add(departmentDto.ToEntity());
        }

        // Update
        public int UpdateDepartment(UpdatedDepartmentDto updatedDepartmentDto)
        {
            return _departmentRepository.Update(updatedDepartmentDto.ToEntity());
        }

        // Delete
        public bool DeleteDepartment(int id)
        {
            var deptartment = _departmentRepository.GetById(id);
            if (deptartment == null)
                return false;
            int numOfRows = _departmentRepository.Remove(deptartment);
            return numOfRows > 0 ? true : false;
        }

    }
}
