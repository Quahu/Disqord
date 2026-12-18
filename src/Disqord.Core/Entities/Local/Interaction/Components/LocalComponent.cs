using System;
using System.Linq;
using Disqord.Models;
using Qommon;

namespace Disqord;

public abstract partial class LocalComponent : ILocalConstruct<LocalComponent>, IJsonConvertible<BaseComponentJsonModel>
{
    /// <summary>
    ///     Gets or sets the ID of this component.
    ///     If not set, Discord will set it based on an incrementing value.
    /// </summary>
    public Optional<int> Id { get; set; }

    protected LocalComponent()
    { }

    protected LocalComponent(LocalComponent other)
    {
        Id = other.Id;
    }

    /// <inheritdoc/>
    public abstract LocalComponent Clone();

    /// <inheritdoc/>
    public virtual BaseComponentJsonModel ToModel()
    {
        if (!IsComponentV2())
        {
            return CreateComponentJsonModel();
        }

        BaseComponentJsonModel model;
        switch (this)
        {
            case LocalSectionComponent section:
            {
                model = new SectionComponentJsonModel
                {
                    Components = Optional.ConvertOrDefault(section.Components, static components => components.Select(static component => component.ToModel()).ToArray()) ?? [],
                    Accessory = Optional.ConvertOrDefault(section.Accessory, static accessory => accessory.ToModel())!
                };

                break;
            }
            case LocalTextDisplayComponent textDisplay:
            {
                OptionalGuard.HasValue(textDisplay.Content);

                model = new TextDisplayComponentJsonModel
                {
                    Content = textDisplay.Content.Value
                };

                break;
            }
            case LocalThumbnailComponent thumbnail:
            {
                OptionalGuard.HasValue(thumbnail.Media);

                model = new ThumbnailComponentJsonModel
                {
                    Media = thumbnail.Media.Value.ToModel(),
                    Description = thumbnail.Description,
                    Spoiler = thumbnail.IsSpoiler,
                    Size = thumbnail.Size,
                };

                break;
            }
            case LocalMediaGalleryComponent mediaGallery:
            {
                model = new MediaGalleryComponentJsonModel
                {
                    Items = Optional.ConvertOrDefault(mediaGallery.Items, static items => items.Select(static item => item.ToModel()).ToArray()) ?? []
                };

                break;
            }
            case LocalFileComponent file:
            {
                OptionalGuard.HasValue(file.File);

                model = new FileComponentJsonModel
                {
                    File = file.File.Value.ToModel(),
                    Spoiler = file.IsSpoiler
                };

                break;
            }
            case LocalSeparatorComponent separator:
            {
                model = new SeparatorComponentJsonModel
                {
                    Divider = separator.IsDivider,
                    Spacing = separator.SpacingSize
                };

                break;
            }
            case LocalContainerComponent container:
            {
                model = new ContainerComponentJsonModel
                {
                    Components = Optional.ConvertOrDefault(container.Components, static components => components.Select(static component => component.ToModel()).ToArray()) ?? [],
                    AccentColor = Optional.Convert(container.AccentColor, static color => color?.RawValue),
                    Spoiler = container.IsSpoiler
                };

                break;
            }
            case LocalLabelComponent label:
            {
                OptionalGuard.HasValue(label.Label);
                OptionalGuard.HasValue(label.Component);

                model = new LabelComponentJsonModel
                {
                    Label = label.Label.Value,
                    Description = label.Description,
                    Component = label.Component.Value.ToModel()
                };

                break;
            }
            case LocalFileUploadComponent fileUpload:
            {
                OptionalGuard.HasValue(fileUpload.CustomId);

                model = new FileUploadComponentJsonModel
                {
                    CustomId = fileUpload.CustomId.Value,
                    MinValues = fileUpload.MinimumUploadedFiles,
                    MaxValues = fileUpload.MaximumUploadedFiles,
                    Required = fileUpload.IsRequired,
                    FileTypes = Optional.Convert(fileUpload.FileTypes, static fileTypes => fileTypes?.ToArray())!,
                };

                break;
            }
            case LocalRadioGroupComponent radioGroup:
            {
                OptionalGuard.HasValue(radioGroup.CustomId);

                model = new RadioGroupComponentJsonModel
                {
                    CustomId = radioGroup.CustomId.Value,
                    Options = Optional.Convert(radioGroup.Options, static options => options.Select(static option => option.ToModel()).ToArray()),
                    Required = radioGroup.IsRequired,
                    Disabled = radioGroup.IsDisabled
                };

                break;
            }
            case LocalCheckboxGroupComponent checkboxGroup:
            {
                OptionalGuard.HasValue(checkboxGroup.CustomId);

                model = new CheckboxGroupComponentJsonModel
                {
                    CustomId = checkboxGroup.CustomId.Value,
                    Options = Optional.Convert(checkboxGroup.Options, static options => options.Select(static option => option.ToModel()).ToArray()),
                    MinValues = checkboxGroup.MinimumSelectedOptions,
                    MaxValues = checkboxGroup.MaximumSelectedOptions,
                    Required = checkboxGroup.IsRequired,
                    Disabled = checkboxGroup.IsDisabled
                };

                break;
            }
            case LocalCheckboxComponent checkbox:
            {
                OptionalGuard.HasValue(checkbox.CustomId);

                model = new CheckboxComponentJsonModel
                {
                    CustomId = checkbox.CustomId.Value,
                    Default = checkbox.IsDefault,
                    Label = checkbox.Label,
                    Disabled = checkbox.IsDisabled
                };

                break;
            }
            case LocalCollapsibleComponent collapsible:
            {
                model = new CollapsibleComponentJsonModel
                {
                    Items = Optional.ConvertOrDefault(collapsible.Items, static items => items.Select(static item => item.ToModel()).ToArray()) ?? [],
                };

                break;
            }
            case LocalOverflowMenuComponent overflowMenu:
            {
                model = new OverflowMenuComponentJsonModel
                {
                    Groups = Optional.ConvertOrDefault(overflowMenu.Groups, static groups => groups.Select(static group => group.ToModel()).ToArray()) ?? [],
                };

                break;
            }
            case LocalMenuActionItemComponent menuActionItem:
            {
                OptionalGuard.HasValue(menuActionItem.CustomId);
                OptionalGuard.HasValue(menuActionItem.Label);

                model = new MenuActionItemComponentJsonModel
                {
                    CustomId = menuActionItem.CustomId,
                    Label = menuActionItem.Label.Value,
                    Style = Optional.Convert(menuActionItem.Style, static style => (MenuActionItemComponentStyle) style),
                    Description = menuActionItem.Description,
                    Emoji = Optional.Convert(menuActionItem.Emoji, static emoji => emoji.ToModel()),
                    Disabled = menuActionItem.IsDisabled,
                };

                break;
            }
            case LocalLinkMenuActionItemComponent linkMenuActionItem:
            {
                OptionalGuard.HasValue(linkMenuActionItem.Url);
                OptionalGuard.HasValue(linkMenuActionItem.Label);

                model = new MenuActionItemComponentJsonModel
                {
                    Url = linkMenuActionItem.Url,
                    Label = linkMenuActionItem.Label.Value,
                    Style = MenuActionItemComponentStyle.Link,
                    Description = linkMenuActionItem.Description,
                    Emoji = Optional.Convert(linkMenuActionItem.Emoji, static emoji => emoji.ToModel()),
                    Disabled = linkMenuActionItem.IsDisabled,
                };

                break;
            }
            case LocalColorPickerComponent colorPicker:
            {
                OptionalGuard.HasValue(colorPicker.CustomId);

                model = new ColorPickerComponentJsonModel
                {
                    CustomId = colorPicker.CustomId.Value,
                    Required = colorPicker.IsRequired,
                    Default = Optional.Convert(colorPicker.DefaultColor, static color => color.RawValue),
                };

                break;
            }
            default:
            {
                throw new InvalidOperationException("Unknown local component type.");
            }
        }

        model.Id = Id;

        return model;
    }

    private ComponentJsonModel CreateComponentJsonModel()
    {
        // TODO: maybe split this via inheritance
        var model = new ComponentJsonModel();

        if (this is ILocalCustomIdentifiableEntity customIdentifiableEntity)
            model.CustomId = customIdentifiableEntity.CustomId;

        if (this is LocalRowComponent rowComponent)
        {
            model.Type = ComponentType.Row;
            model.Components = Optional.Convert(rowComponent.Components, components => components.Select(component => component.ToModel()).ToArray());
        }
        else if (this is LocalButtonComponentBase buttonComponentBase)
        {
            model.Type = ComponentType.Button;
            model.Label = buttonComponentBase.Label;
            model.Emoji = Optional.Convert(buttonComponentBase.Emoji, emoji => emoji.ToModel());
            model.Disabled = buttonComponentBase.IsDisabled;

            if (buttonComponentBase is LocalButtonComponent buttonComponent)
            {
                model.Style = Optional.Convert(buttonComponent.Style, style => (byte) style);
            }
            else if (buttonComponentBase is LocalLinkButtonComponent linkButtonComponent)
            {
                model.Style = (byte) ButtonComponentStyle.Link;
                model.Url = linkButtonComponent.Url;
            }
            else
            {
                throw new InvalidOperationException("Unknown local button component type.");
            }
        }
        else if (this is LocalSelectionComponent selectionComponent)
        {
            model.Type = (ComponentType) selectionComponent.Type;
            model.ChannelTypes = Optional.Convert(selectionComponent.ChannelTypes, channelTypes => channelTypes?.ToArray())!;
            model.Placeholder = selectionComponent.Placeholder;
            model.DefaultValues = Optional.Convert(selectionComponent.DefaultValues, defaultValues => defaultValues.Select(defaultValue => defaultValue.ToModel()).ToArray());
            model.MinValues = selectionComponent.MinimumSelectedOptions;
            model.MaxValues = selectionComponent.MaximumSelectedOptions;
            model.Disabled = selectionComponent.IsDisabled;
            model.Options = Optional.Convert(selectionComponent.Options, options => options.Select(option => option.ToModel()).ToArray());
            model.Required = selectionComponent.IsRequired;
        }
        else if (this is LocalTextInputComponent textInputComponent)
        {
            model.Type = ComponentType.TextInput;
            model.Style = Optional.Convert(textInputComponent.Style, style => (byte) style);
            model.CustomId = textInputComponent.CustomId;

#pragma warning disable CS0618 // Type or member is obsolete
            model.Label = textInputComponent.Label;
#pragma warning restore CS0618 // Type or member is obsolete

            model.MinLength = textInputComponent.MinimumInputLength;
            model.MaxLength = textInputComponent.MaximumInputLength;
            model.Required = textInputComponent.IsRequired;
            model.Value = textInputComponent.PrefilledValue;
            model.Placeholder = textInputComponent.Placeholder;
        }
        else
        {
            throw new InvalidOperationException("Unknown local component type.");
        }

        return model;
    }

    /// <summary>
    ///     Converts the specified component to a <see cref="LocalComponent"/>.
    /// </summary>
    /// <param name="component"> The component to convert. </param>
    /// <returns>
    ///     The output <see cref="LocalComponent"/>.
    /// </returns>
    public static LocalComponent CreateFrom(IComponent component)
    {
        return component switch
        {
            IRowComponent rowComponent => LocalRowComponent.CreateFrom(rowComponent),
            IButtonComponent buttonComponent => LocalButtonComponentBase.CreateFrom(buttonComponent),
            ISelectionComponent selectionComponent => LocalSelectionComponent.CreateFrom(selectionComponent),
            ITextInputComponent textInputComponent => LocalTextInputComponent.CreateFrom(textInputComponent),
            ISectionComponent sectionComponent => LocalSectionComponent.CreateFrom(sectionComponent),
            ITextDisplayComponent textDisplayComponent => LocalTextDisplayComponent.CreateFrom(textDisplayComponent),
            IThumbnailComponent thumbnailComponent => LocalThumbnailComponent.CreateFrom(thumbnailComponent),
            IMediaGalleryComponent mediaGalleryComponent => LocalMediaGalleryComponent.CreateFrom(mediaGalleryComponent),
            IFileComponent => Throw.ArgumentException<LocalComponent>(
                "Cannot convert file components to local file components as they do not support arbitrary external urls."
                + "You must use the `attachment://` reference system instead."),
            ISeparatorComponent separatorComponent => LocalSeparatorComponent.CreateFrom(separatorComponent),
            IContainerComponent containerComponent => LocalContainerComponent.CreateFrom(containerComponent),
            ILabelComponent labelComponent => LocalLabelComponent.CreateFrom(labelComponent),
            ICollapsibleComponent collapsibleComponent => LocalCollapsibleComponent.CreateFrom(collapsibleComponent),
            IOverflowMenuComponent overflowMenuComponent => LocalOverflowMenuComponent.CreateFrom(overflowMenuComponent),
            IMenuActionItemComponent menuActionItemComponent => LocalMenuActionItemComponentBase.CreateFrom(menuActionItemComponent),
            _ => Throw.ArgumentException<LocalComponent>("Unsupported component type.", nameof(component)),
        };
    }

    internal bool IsComponentV2()
    {
        return this is not (LocalRowComponent or LocalButtonComponentBase or LocalSelectionComponent or LocalTextInputComponent);
    }
}
