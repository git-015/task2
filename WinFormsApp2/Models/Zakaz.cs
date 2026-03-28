using System;
using System.Collections.Generic;

namespace WinFormsApp2.Models;

public partial class Zakaz
{
    public int Id { get; set; }

    public string? Articul { get; set; }

    public string? DataZakaza { get; set; }

    public string? DataDostavki { get; set; }

    public int? AddressPunktaVidachi { get; set; }

    public string? FioAvtorizirovannogoClienta { get; set; }

    public int? KodPoluchenia { get; set; }

    public string? Status { get; set; }
}
