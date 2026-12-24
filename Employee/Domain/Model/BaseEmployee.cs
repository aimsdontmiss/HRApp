using System;
using System.Collections.Generic;
using System.Text;

namespace HRApp.EmployeeCore.Domain.Model
{
    public enum EmployeeType
    {
        CommissionEmployee, HourlyEmployee, SalaryEmployee, SalaryPlusCommissionEmployee
    }

    // Employee abstract base class
    public abstract class BaseEmployee
    {
        // private fields
        private Guid _employeeId;
        private EmployeeType _empType;
        private string _firstName;
        private string _lastName;


        // properties
        public Guid EmployeeId
        {
            get { return _employeeId; }
            private set { _employeeId = value; }
        }

        public EmployeeType EmpType
        {
            get { return _empType; }
            set { _empType = value; }
        }

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }


        //constructor
        public BaseEmployee(EmployeeType empType, string firstName, string lastName)
        {
            EmployeeId = Guid.NewGuid();
            EmpType = empType;
            FirstName = firstName;
            LastName = lastName;
        }


        // abstract method overridden by derived classes
        public abstract double Earnings();     // no implementation here


        // overridden ToString method -- string representation of Employee object
        public override string ToString()
        {
            return $"{FirstName} {LastName} \nEmployee Id: {EmployeeId}" +
                $"\nEmployee Type: {EmpType}";
        }
    }
}