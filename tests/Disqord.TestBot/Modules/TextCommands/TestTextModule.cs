using System;
using System.Collections.Generic;
using System.Linq;
using Disqord.Bot.Commands.Text;
using Qmmands;
using Qmmands.Text;

namespace Disqord.TestBot.Modules.TextCommands;

public class TestTextModule : DiscordTextModuleBase
{
    [TextCommand("options")]
    public IResult Options(

        // Example usage:
        // options 42 -i 10 -n 1 -n 2 -n 3 -s a b c -- hello world
        int intValue,
        [Option('i', "int-option")] int intOption,
        [Option('n', "numbers")] int[] numbers,
        [Option('s', "strings", IsGreedy = true)] string[] strings,
        [Remainder] string stringValue)
    {
        return Response($"Arguments:\n{string.Join('\n', Context.RawArguments!.Select(x => $"{x.Key.Name}: {string.Join(", ", x.Value.Select(x => $"'{x}'"))}"))}");
    }

    // These commands send components used by the commands in TestComponentModule.
    [TextCommand("button1")]
    public IResult Button1()
    {
        return Response(new LocalMessage()
            .WithComponents(LocalComponent.Row(
                LocalComponent.Button(nameof(Button1), "Button 1"))));
    }

    [TextCommand("button2")]
    public IResult Button2()
    {
        return Response(new LocalMessage()
            .WithComponents(LocalComponent.Row(
                LocalComponent.Button($"{nameof(Button2)}:{Context.AuthorId}", "Button 2"))));
    }

    [TextCommand("selection1")]
    public IResult Selection1()
    {
        return Response(new LocalMessage()
            .WithComponents(LocalComponent.Row(
                LocalComponent.Selection($"{nameof(Selection1)}:hello there:{Context.AuthorId}",
                        new LocalSelectionComponentOption("First Option", "first"),
                        new LocalSelectionComponentOption("Second Option", "second"),
                        new LocalSelectionComponentOption("Third Option", "third"))
                    .WithMaximumSelectedOptions(3))));
    }

    [TextCommand("colorpicker")]
    public IResult ColorPicker()
    {
        return Response(new LocalMessage()
            .WithComponents(LocalComponent.Row(
                LocalComponent.Button(nameof(ColorPicker), "Pick colors"))));
    }

    [TextCommand("collapsible")]
    public IResult Collapsible()
    {
        return Response(new LocalMessage()
            .WithComponents(
                LocalComponent.Collapsible(
                    new LocalCollapsibleItem()
                        .WithLabel("Expanded")
                        .WithDescription("This item starts expanded.")
                        .WithIsExpanded()
                        .WithComponents(
                            LocalComponent.TextDisplay("A text display, a separator, and a button."),
                            LocalComponent.Separator(),
                            LocalComponent.Row(LocalComponent.Button($"{nameof(Button2)}:{Context.AuthorId}", "Button"))),
                    new LocalCollapsibleItem()
                        .WithLabel("Collapsed")
                        .WithComponents(
                            LocalComponent.Section(
                                LocalComponent.Thumbnail(Context.Author.GetAvatarUrl()),
                                LocalComponent.TextDisplay("A section with a thumbnail"))),
                    new LocalCollapsibleItem()
                        .WithLabel("Label")
                        .WithDescription("Description")
                        .WithComponents(LocalComponent.TextDisplay("Text display"))),
                LocalComponent.Container(
                    LocalComponent.TextDisplay("A collapsible inside a container:"),
                    LocalComponent.Collapsible(
                        new LocalCollapsibleItem()
                            .WithLabel("Inside a container")
                            .WithComponents(LocalComponent.TextDisplay("Text display"))))));
    }

    [TextCommand("overflowmenu")]
    public IResult OverflowMenu()
    {
        return Response(new LocalMessage()
            .WithComponents(
                LocalComponent.Section(
                    CreateOverflowMenu("Section"),
                    LocalComponent.TextDisplay("An overflow menu as a section accessory.")),
                LocalComponent.TextDisplay("An overflow menu in a row, next to a button:"),
                LocalComponent.Row(
                    LocalComponent.Button($"{nameof(Button2)}:{Context.AuthorId}", "Button"),
                    CreateOverflowMenu("Row"))));
    }

    [TextCommand("thumbnails")]
    public IResult Thumbnails()
    {
        var avatarUrl = Context.Author.GetAvatarUrl(CdnAssetFormat.Png, 1024);
        var sections = new List<LocalComponent>();
        foreach (var size in Enum.GetValues<ThumbnailComponentSize>())
        {
            sections.Add(LocalComponent.Section(
                LocalComponent.Thumbnail(avatarUrl).WithSize(size),
                LocalComponent.TextDisplay($"### {size}.")));
        }

        return Response(new LocalMessage()
            .WithComponents(sections));
    }

    private static LocalOverflowMenuComponent CreateOverflowMenu(string location)
    {
        return LocalComponent.OverflowMenu(
            new LocalOverflowMenuGroup()
                .WithLabel("Actions")
                .WithComponents(
                    LocalComponent.MenuActionItem($"MenuActionItem:{location}:Edit", "Edit")
                        .WithDescription("A default item with a description and an emoji.")
                        .WithEmoji(LocalEmoji.Unicode("✏️")),
                    LocalComponent.MenuActionItem($"MenuActionItem:{location}:Disabled", "Disabled")
                        .WithEmoji(LocalEmoji.Unicode("🔒"))
                        .WithIsDisabled(),
                    LocalComponent.MenuActionItem($"MenuActionItem:{location}:Delete", "Delete")
                        .WithStyle(LocalMenuActionItemComponentStyle.Danger)
                        .WithEmoji(LocalEmoji.Unicode("🗑️"))),
            new LocalOverflowMenuGroup()
                .WithComponents(LocalComponent.LinkMenuActionItem("https://github.com/Quahu/Disqord", "Disqord on GitHub")));
    }

    // ---
}
