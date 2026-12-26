namespace ToysWarehouse.Domain.Entities;

/// <summary>A category-specific characteristic of a toy, such as "Material: cotton".</summary>
public sealed record ToyAttribute(string Name, string Value);
