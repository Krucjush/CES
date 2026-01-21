using System.Diagnostics;
using Netcompany.Net.DomainDrivenDesign.Models;

namespace RoutePlanning.Domain.Locations;

[DebuggerDisplay("${Value}")]
public sealed record Cost : IValueObject
{
    public Cost(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Cost cannot be negative");
        }

        Value = value;
    }

    public decimal Value { get; private set; }

    public static implicit operator Cost(decimal cost) => new(cost);
    public static implicit operator decimal(Cost cost) => cost.Value;
}
