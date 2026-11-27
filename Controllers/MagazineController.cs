using Spectre.Console;
using LibraryManagementSystem.Models;


namespace LibraryManagementSystem.Controllers;

internal class MagazineController : BaseController, IBaseController
{

    public void ViewItems()
    {
        var table = new Table();

        table.Border(TableBorder.Rounded);

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Publisher[/]");
        table.AddColumn("[yellow]Date[/]");
        table.AddColumn("[yellow]Issue Number[/]");
        table.AddColumn("[yellow]Location[/]");

        var magazines = MockDatabase.LibraryItems.OfType<Magazine>();

        foreach (var magazine in magazines)
        {
            table.AddRow(
                  magazine.Id.ToString(),
                  $"[cyan]{magazine.Name}[/]",
                  $"[cyan]{magazine.Publisher}[/]",
                  $"[cyan]{magazine.PublishDate:MMMM dd, yyyy}[/]",
                  magazine.IssueNumber.ToString(),
                  $"[blue]{magazine.Location}[/]"
                  );
        }

        AnsiConsole.Write(table);
        DisplayMessage("Press Any Key to Continue.", "green");
        Console.ReadKey();
    }

    public void AddItem()
    {
        var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the magazine to add:");
        var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the magazine:");
        var publishDate = AnsiConsole.Ask<DateTime>("Enter the [green]publish date[/] of the magazine (yyyy-mm-dd):");
        var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the magazine:");
        var issueNumber = AnsiConsole.Ask<int>("Enter the [green]issue number[/] of the magazine:");


        if (MockDatabase.LibraryItems.OfType<Magazine>().Any(b => b.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
        {
            DisplayMessage("This magazine already exists.", "red");
        }
        else
        {
            var newmagazine = new Magazine(MockDatabase.LibraryItems.Count + 1, title, publisher, location, publishDate, issueNumber);
            MockDatabase.LibraryItems.Add(newmagazine);
            DisplayMessage("Magazine added successfully!", "green");
        }


        DisplayMessage("Press Any Key to Continue.", "green");
        Console.ReadKey();
    }


    public void DeleteItem()
    {
        var magazines = MockDatabase.LibraryItems.OfType<Magazine>().ToList();

        if (magazines.Count == 0)
        {
            DisplayMessage("No magazines available to delete.", "red");
            Console.ReadKey();
            return;
        }

        var magazineToDelete = AnsiConsole.Prompt(
            new SelectionPrompt<Magazine>()
            .Title("Select a [red]magazine[/] to delete: ")
            .UseConverter(m => $"{m.Name} (Issue {m.IssueNumber})")
            .AddChoices(magazines));

        if (ConfirmDeletion(magazineToDelete.Name))
        {
            DisplayMessage(MockDatabase.LibraryItems.Remove(magazineToDelete)
                    ? "Magazine deleted successfully![/]"
                    : "Magazine not found.[/]", "red");
        }
        else
        {
            DisplayMessage("Deletion canceled.", "yellow");
        }

        DisplayMessage("Press Any Key to Continue.", "green");
        Console.ReadKey();
    }
}