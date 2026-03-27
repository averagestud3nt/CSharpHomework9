using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ConsoleApp1
{
    internal class ClassWorkWork11
    {
        static void SortListByParameter (List<Employee> list, int chosenAction)
        {
            switch (chosenAction)
            {
                case 1:
                    for (int j = 0; j < list.Count; j++)
                    {
                        for (int i = 0; i < list.Count - 1; i++)
                        {
                            if (String.Compare(list[i].m_fullName, list[i + 1].m_fullName) > 0)
                            {
                                Employee temp = list[i];
                                list[i] = list[i+1];
                                list[i + 1] = temp;
                            }
                        }
                    }
                    break;
                case 2:
                    for (int i = 0; i < list.Count - 1; i++)
                    {
                        if (String.Compare(list[i].m_position, list[i + 1].m_position) > 0)
                        {
                            Employee temp = list[i];
                            list[i] = list[i + 1];
                            list[i + 1] = temp;
                        }
                    }
                    break;
                case 3:
                    for (int i = 0; i < list.Count - 1; i++)
                    {
                        if (list[i].m_salary > list[i + 1].m_salary)
                        {
                            Employee temp = list[i];
                            list[i] = list[i + 1];
                            list[i + 1] = temp;
                        }
                    }
                    break;
                case 4:
                    for (int i = 0; i < list.Count - 1; i++)
                    {
                        if (String.Compare(list[i].m_workEmail, list[i + 1].m_workEmail) > 0)
                        {
                            Employee temp = list[i];
                            list[i] = list[i + 1];
                            list[i + 1] = temp;
                        }
                    }
                    break;
            }
        }
        static void Main(string[] args)
        {
            List<Employee>? employeeList = new List<Employee>();

            employeeList.Add(new Employee("Micheal guy", "Office worker", 120343, "helodfdfd@smth.com"));

            int chosenAction = -1;
            while (chosenAction != 0)
            {
                Console.WriteLine("Action phase, 1 - add, 2 - remove, 3 - chagne, 4 - search by parameter, 5 - sort by parameter, 6 - print list, 0 - exti");
                chosenAction = int.Parse(Console.ReadLine());
                switch (chosenAction)
                {
                    case 0:
                        break;

                    case 1:
                        Console.WriteLine("Full name");
                        string tempStr1 = Console.ReadLine();
                        Console.WriteLine("Position");
                        string tempStr2 = Console.ReadLine();
                        Console.WriteLine("Salary");
                        int tempInt = int.Parse(Console.ReadLine());
                        Console.WriteLine("Email");
                        string tempStr3 = Console.ReadLine();
                        employeeList.Add(new Employee(tempStr1, tempStr2, tempInt, tempStr3));
                        break;

                    case 2:
                        if (employeeList.Count() != 0)
                        {
                            Console.WriteLine("Enter Employee list index to delete");
                            tempInt = int.Parse(Console.ReadLine());
                            employeeList.Remove(employeeList[tempInt]);
                        }
                        break;
                    case 3:
                        if (employeeList.Count() != 0)
                        {
                            Console.WriteLine("Enter Employee list index to replace");
                            int tempInt2 = employeeList.Count;
                            while (tempInt2 >= employeeList.Count)
                            {
                                tempInt2 = int.Parse(Console.ReadLine());
                            }
                            Console.WriteLine("Full name");
                            tempStr1 = Console.ReadLine();
                            Console.WriteLine("Position");
                            tempStr2 = Console.ReadLine();
                            Console.WriteLine("Salary");
                            tempInt = int.Parse(Console.ReadLine());
                            Console.WriteLine("Email");
                            tempStr3 = Console.ReadLine();
                            Employee tempEmployee = new Employee(tempStr1, tempStr2, tempInt, tempStr3);
                            employeeList.Remove(employeeList[tempInt2]);
                            employeeList[tempInt2] = tempEmployee;
                        }
                        break;
                    case 4:
                        Console.WriteLine("search by, 1 - name, 2 - position, 3 - salary, 4 - email");
                        int tempAction = int.Parse(Console.ReadLine());
                        switch (tempAction)
                        { 
                            case 1:
                                Console.WriteLine("Full name");
                                tempStr1 = Console.ReadLine();
                                for (int i = 0; i < employeeList.Count; i++)
                                {
                                    if (employeeList[i].m_fullName == tempStr1)
                                    {
                                        Console.WriteLine("Found at " + i);
                                        Console.WriteLine(employeeList[i]);
                                    }
                                }
                                break;
                            case 2:
                                Console.WriteLine("Position");
                                tempStr2 = Console.ReadLine();
                                for (int i = 0; i < employeeList.Count; i++)
                                {
                                    if (employeeList[i].m_position == tempStr2)
                                    {
                                        Console.WriteLine("Found at " + i);
                                        Console.WriteLine(employeeList[i]);
                                    }
                                }
                                break;
                            case 3:
                                Console.WriteLine("Salary");
                                tempInt = int.Parse(Console.ReadLine());
                                for (int i = 0; i < employeeList.Count; i++)
                                {
                                    if (employeeList[i].m_salary == tempInt)
                                    {
                                        Console.WriteLine("Found at " + i);
                                        Console.WriteLine(employeeList[i]);
                                    }
                                }
                                break;
                            case 4:
                                Console.WriteLine("Email");
                                tempStr3 = Console.ReadLine();
                                for (int i = 0; i < employeeList.Count; i++)
                                {
                                    if (employeeList[i].m_workEmail == tempStr3)
                                    {
                                        Console.WriteLine("Found at " + i);
                                        Console.WriteLine(employeeList[i]);
                                    }
                                }
                                break;
                        }
                        break;
                    case 5:
                        Console.WriteLine("sort by, 1 - name, 2 - position, 3 - salary, 4 - email");
                        tempAction = int.Parse(Console.ReadLine());
                        SortListByParameter(employeeList,tempAction);
                        break;
                    case 6:
                        for (int i = 0; i < employeeList.Count; i++)
                        {
                            Console.WriteLine(employeeList[i]);
                        }
                        break;

                }

            }
        }
    }

    class Employee
    {
        public string? m_fullName;
        public string? m_position;
        public int m_salary;
        public string? m_workEmail;

        public Employee(string fullName, string position, int salary, string workEmail)
        {
            m_fullName = fullName;
            m_position = position;
            m_salary = salary;
            m_workEmail = workEmail;
        }

        public override bool Equals(object? obj)
        {
            return obj is Employee employee &&
                   m_fullName == employee.m_fullName &&
                   m_position == employee.m_position &&
                   m_workEmail == employee.m_workEmail;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(m_fullName, m_position, m_workEmail);
        }

        public static bool operator == (Employee lhv, Employee rhv)
        {
            if (lhv == rhv)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool operator !=(Employee lhv, Employee rhv)
        {
            if (lhv == rhv)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public override string ToString()
        {
            return m_fullName + " " + m_position + " " + m_salary + " " + m_workEmail;
        }
    }

}
