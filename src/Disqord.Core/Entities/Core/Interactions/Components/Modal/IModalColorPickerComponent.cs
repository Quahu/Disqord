namespace Disqord;

/// <summary>
///     Represents a submitted color picker modal component.
/// </summary>
public interface IModalColorPickerComponent : IModalComponent, ICustomIdentifiableEntity
{
    /// <summary>
    ///     Gets the picked color.
    ///     Returns <see langword="null"/> if no color was picked.
    /// </summary>
    Color? Value { get; }
}
