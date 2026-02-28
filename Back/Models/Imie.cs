using System;
using System.ComponentModel.DataAnnotations;

namespace Math;

public class Imie
{
    [Key]
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
    public char Plec { get; set; }
}