using EmployeeManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EmployeeManagement.Domain.Entities
{
    public class Employee
    {
        public int EmpoyeeId { get; private set; }
        public string FirstName { get; private set; }
        public string MiddleName { get; private set; }
        public string LastName { get; private set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        public Address Address { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public Gender Gender { get; private set; }
        public string NationalId { get; private set; }        // Passport / NI Number / SSN

        // Contact
        public string Email { get; private set; }
        public string PhoneNumber { get; private set; }
        public string EmployeeCode { get; private set; }


        public Employee(
            string firstName, string middelName, string lastName, Address address,
            DateTime dateOfBirth, Gender gender, string nationalId, string email, string phoneNumber,
            string employeeCode
            )
        {
            FirstName = firstName;
            MiddleName = middelName;
            LastName = lastName;
            Address = address;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            NationalId = nationalId;
            Email = email;
            PhoneNumber = phoneNumber;
            EmployeeCode = employeeCode;

        }

    }
}
