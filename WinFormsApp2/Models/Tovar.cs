using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WinFormsApp2.Models;

public partial class Tovar : IEditableObject
{
    Ispr2523MakarovAiZadanieContext context;

    public void BeginEdit()
    {
        context = new();
        context.Update(this);
    }

    public void CancelEdit()
    {
        var entry = context.Entry(this);
        if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Modified) entry.Reload();
    }

    public void EndEdit()
    {
        string[] notNull = new string[6] { Articul, Naiminovanie, EdenitsaIszmereniya, Postovshik, Proizvoditel, Opistanie };

        foreach (var item in notNull)
        {
            if (item == null) throw new FormatException($"{nameof(item)} не может быть пустым.");
        }

        context.SaveChanges();
    }


    public int Id { get; set; }

    public string Articul { get; set; } = null!;

    public string Naiminovanie { get; set; } = null!;

    public string EdenitsaIszmereniya { get; set; } = null!;

    public int Tsena { get; set; }

    public string Postovshik { get; set; } = null!;

    public string Proizvoditel { get; set; } = null!;

    public int Categoria { get; set; }

    public long Skidka { get; set; }

    public long Colichestvo { get; set; }

    public string Opistanie { get; set; } = null!;

    public byte[] Photo { get; set; } = null!;
}
