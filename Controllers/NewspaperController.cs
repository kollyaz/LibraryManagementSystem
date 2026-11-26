using Spectre.Console;
using LibraryManagementSystem.Models;


namespace LibraryManagementSystem.Controllers;

internal class NewapaperController : BaseController, IBaseController
{

    public void ViewItems()
    {
        var table = new Table();

        table.Border(TableBorder.Rounded);

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Author[/]");
        table.AddColumn("[yellow]Category[/]");
        table.AddColumn("[yellow]Location[/]");
        table.AddColumn("[yellow]Pages[/]");

        var newspapers = MockDatabase.LibraryItems.OfType<Newspaper>();

        foreach (var newspaper in newspapers)
        {
            table.AddRow(
                  newspaper.Id.ToString(),
                  $"[cyan]{newspaper.Name}[/]",
                  $"[cyan]{newspaper.Publisher}[/]",
                  $"[cyan]{newspaper.PublishDate:MMMM dd, yyyy}[/]",
                  $"[blue]{newspaper.Location}[/]"
                  );
        }

        AnsiConsole.Write(table);
        DisplayMessage("Press Any Key to Continue.", "green");
        Console.ReadKey();
    }

    public void AddItem()
    {
        var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the newspaper to add:");
        var publisher = AnsiConsole.Ask<string>("Enter the [green]publisher[/] of the newspaper:");
        var publishDate = AnsiConsole.Ask<DateTime>("Enter the [green]publish date[/] of the newspaper (yyyy-mm-dd):");
        var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the newspaper:");


        if (MockDatabase.LibraryItems.OfType<Newspaper>().Any(b => b.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
        {
            DisplayMessage("This newspaper already exists.", "red");
        }
        else
        {
            var newnewspaper = new Newspaper(MockDatabase.LibraryItems.Count + 1, title, publisher, location, publishDate);
            MockDatabase.LibraryItems.Add(newnewspaper);
            DisplayMessage("Newspaper added successfully!", "green");
        }

        DisplayMessage("Press Any Key to Continue.", "green");
        Console.ReadKey();
    }


    public void DeleteItem()
    {
        var newspapers = MockDatabase.LibraryItems.OfType<Newspaper>().ToList();

        if (newspapers.Count == 0)
        {
            DisplayMessage("No newspapers available to delete.", "red");
            Console.ReadKey();
            return;
        }

        var newspaperToDelete = AnsiConsole.Prompt(
            new SelectionPrompt<Newspaper>()
            .Title("Select a [red]newspaper[/] to delete: ")
            .UseConverter(n => $"{n.Name} (Issue {n.Publisher})")
            .AddChoices(newspapers));

        if (ConfirmDeletion(newspaperToDelete.Name))
        {
            DisplayMessage(MockDatabase.LibraryItems.Remove(newspaperToDelete)
          ? "newspaper deleted successfully!"
          : "newspaper not found.", "red");
        }
        else
        {
            DisplayMessage("Deletion canceled.", "yellow");
        }

        DisplayMessage("Press Any Key to Continue.", "green");
        Console.ReadKey();
    }
}