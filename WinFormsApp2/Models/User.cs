using System;
using System.Collections.Generic;

namespace WinFormsApp2.Models;

public partial class User
{
    public int Id { get; set; }

    public string RolSotrudnika { get; set; } = null!;

    public string Fio { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Parol { get; set; } = null!;
}
