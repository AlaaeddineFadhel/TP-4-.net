using Microsoft.Build.Framework;
using TP1.Models;

namespace TP1.VM;

public class MovieListItemVm
{
    public string name { get; set; }
    public string? genreName { get; set; }
    public bool isAvailable { get; set; }
}