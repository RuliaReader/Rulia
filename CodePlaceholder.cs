using System;

namespace RuliaReader;

internal class Placeholder {
  public string Name { get; } = "Rulia Reader";
  public string Description { get; } = "A modernized manga and comic reader for the Windows desktop";

  public override string ToString() {
    return $"{Name}: {Description}";
  }

  private static void Main() {
    Console.WriteLine(new Placeholder());
  }
}
