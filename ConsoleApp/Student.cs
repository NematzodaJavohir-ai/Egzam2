using System;

namespace ConsoleApp;

public class Student
{
  public string Name;
  public int Age=20;

  public Student(string name)
    {
        Name=name;
    }
     public Student(string name,int age)
    {
        Name=name;
        Age=age;
    }
    public bool IsAdult()
    {
        if (Age >= 18)
        {
            return true;
        }
        else return false;
    }
}
