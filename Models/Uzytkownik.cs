using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Math;

public class Uzytkownik
{
    [Key]
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}

public class ZnalezionyUzytkownik
{
    public bool Znaleziono { get; }
    public Uzytkownik Uzytkownik { get; } = new();

    public ZnalezionyUzytkownik(bool znaleziono, Uzytkownik uzytkownik)
    {
        this.Znaleziono = znaleziono;
        this.Uzytkownik = uzytkownik;
    }
}