using Route.LC.BusinessLogic.DTOS;

namespace Route.LC.BusinessLogic.Services.Interfaces
{
    public interface IDepartmentService
    {
        int AddDepartment(CreateDepartmentDto departmentDto);
        bool DeleteDepartment(int id);
        IEnumerable<DepartmentDto> GetAllDepartments();
        DepartmentDetailsDto? GetDepartmentById(int id);
        void Test(int id);
        int UpdateDepartment(UpdatedDepartmentDto updatedDepartmentDto);
    }
}