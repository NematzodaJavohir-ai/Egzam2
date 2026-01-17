using System;

namespace ConsoleApp;

public class Book
{
  public string Name;
  public string Author;
  public int Year;
  public Book(string name,string author,int year)
    {
        Name=name;
        Author=author;
        Year=year;

    }

   public string ToString()
    {
        string result=$"Nazvanie: {Name} , Avtor: {Author}, Year: {Year}";
        return result;
    }
   public bool IsClassic()
    {
       if(2026-Year > 50)
        {
            return true;
        } 
        else return false;
    }
}
