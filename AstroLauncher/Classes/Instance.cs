using System;

namespace AstroLauncher.Classes;

public class Instance
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = "";
    public string MinecraftVersion { get; init; } = "";
    public string? JavaArguments { get; init; }
}