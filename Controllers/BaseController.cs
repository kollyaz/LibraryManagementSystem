using Spectre.Console;

namespace LibraryManagementSystem.Controllers;

internal abstract class BaseController
{
    protected static void DisplayMessage(string message, string color)
    {
        AnsiConsole.MarkupLine(($"[{color}]{message}[/]"));

    }

    protected static bool ConfirmDeletion(string itemName)
    {
        var confirm = AnsiConsole.Confirm($"Are you sure you want to delete [red]{itemName}[/]?");

        return confirm;
    }
}