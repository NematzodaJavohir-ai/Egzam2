using System;

namespace ConsoleApp;

public class Car
{
    private string _marke;
    private int _year;
    private int _probeg;
    public Car(string marke,int year,int probeg)
    {
        _marke=marke;
        _year=year;
        _probeg=probeg;
    }
    public string ShowInfo()
    {
      string result=$"Mark-{_marke}\n";
      result+=$"YearOfCar- {_year}\n";
      result+=$"Probeg- {_probeg}\n";
      return result;
    }
    public bool IsOld()
    {
        if (_year > 10)
        {
            return true;
        }
        else return false;
    }

}
