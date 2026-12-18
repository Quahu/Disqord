using Qommon;

namespace Disqord;

public class LocalColorPickerComponent : LocalComponent, ILocalCustomIdentifiableEntity, ILocalConstruct<LocalColorPickerComponent>
{
    /// <inheritdoc/>
    public Optional<string> CustomId { get; set; }

    /// <summary>
    ///     Gets or sets whether this color picker is required.
    /// </summary>
    public Optional<bool> IsRequired { get; set; }

    /// <summary>
    ///     Gets or sets the color this color picker is pre-filled with.
    /// </summary>
    public Optional<Color> DefaultColor { get; set; }

    /// <summary>
    ///     Instantiates a new <see cref="LocalColorPickerComponent"/>.
    /// </summary>
    public LocalColorPickerComponent()
    { }

    /// <summary>
    ///     Instantiates a new <see cref="LocalColorPickerComponent"/> with the properties copied from another instance.
    /// </summary>
    /// <param name="other"> The other instance to copy properties from. </param>
    protected LocalColorPickerComponent(LocalColorPickerComponent other)
        : base(other)
    {
        CustomId = other.CustomId;
        IsRequired = other.IsRequired;
        DefaultColor = other.DefaultColor;
    }

    /// <inheritdoc/>
    public override LocalColorPickerComponent Clone()
    {
        return new(this);
    }
}
