using System;


public interface IName
{
	string GetName();
}
public class Person:IName
{

	public void Call(Student s)
	{
		Console.WriteLine(s.GetName());
	}
}

public class person:IName
{
	public string GetName()
	{
		return "Person";
	}
}
public class Student:person
{
		
}
public class Teacher:IName
{
	public string GetName()
	{
		return "Teacher";
	}
}
public class Caller
{
	public void CallGetName(IName name)
	{
		Console.WriteLine(name.GetName());
	}
}