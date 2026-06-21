using EmployeeManagement.Application.Shared;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/Employee")]
    public class EmployeeController : BaseApiController
    {

        public EmployeeController() { }

        //public ApiResult<Employee> GetEmployeeById()
        //{
        //    var address = new
        //    {
        //        AddressLine1 = "12 Baker Street",
        //        AddressLine2 = "Flat 3",
        //        City = "London",
        //        County = "Greater London",
        //        PostalCode = "NW1 6XE",
        //        Country = "United Kingdom"
        //    };
        //    var employee = new
        //    {
        //        FirstName = "James",
        //        MiddleName = "William",
        //        LastName = "Anderson",
        //        DateOfBirth = new DateTime(1988, 4, 15),
        //        Gender = Gender.Male,
        //        NationalId = "NI-123456A",
        //        Email = "james.anderson@company.com",
        //        PhoneNumber = "+44 7700 900123",
        //        EmployeeCode = "EMP-001",
        //        Address = address
        //    };

        //    var data = new Employee(employee.);


        //    return ApiResult<Employee>.Success(data);
        //}
    }
}
