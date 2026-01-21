using System.Diagnostics;
using Netcompany.Net.DomainDrivenDesign.Models;

namespace RoutePlanning.Domain.Locations;

[DebuggerDisplay("{Value}")]
public sealed record TravelTime : IValueObject
{
    public TravelTime(TimeSpan value)
    {
        if (value < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Travel time cannot be negative");
        }

        Value = value;
    }

    public TimeSpan Value { get; private set; }

    public static implicit operator TravelTime(TimeSpan time) => new(time);
    public static implicit operator TimeSpan(TravelTime time) => time.Value;
}
