using System;

namespace ConsoleApp;

public class Employye
{
   public string Name;
   public  int Salary;

   public Employye(string name,int salary)
    {
        Name=name;
        Salary=salary;

    }
    public double IncreaseSalary(double percent)
    {
        return Salary+(percent*percent);
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Name- {Name} \n Zarplata- {Salary}");
    }
}
