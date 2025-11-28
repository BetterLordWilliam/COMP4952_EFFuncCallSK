using System;

namespace EfFuncCallSK.Models;

public class Student
{
    public int StudentId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? School { get; set; }
    public int BirthYear { get; set; }

    public override string ToString()
    {
        return $"Student ID: {StudentId}, First Name: {FirstName}, Last Name: {LastName}, School: {School}, DateOfBirth: {BirthYear}";
    }
}
