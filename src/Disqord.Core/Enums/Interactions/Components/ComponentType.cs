namespace Disqord;

public enum ComponentType : byte
{
    Row = 1,

    Button = 2,

    StringSelection = 3,

    TextInput = 4,

    UserSelection = 5,

    RoleSelection = 6,

    MentionableSelection = 7,

    ChannelSelection = 8,

    // Components V2
    Section = 9,

    TextDisplay = 10,

    Thumbnail = 11,

    MediaGallery = 12,

    File = 13,

    Separator = 14,

    Container = 17,

    Label = 18,

    FileUpload = 19,

    RadioGroup = 21,

    CheckboxGroup = 22,

    Checkbox = 23,

    Collapsible = 24,

    OverflowMenu = 25,

    MenuActionItem = 26,

    ColorPicker = 28,
}
