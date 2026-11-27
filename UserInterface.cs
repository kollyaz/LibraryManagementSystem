using Spectre.Console;
using LibraryManagementSystem.Controllers;
using static LibraryManagementSystem.Enums;

namespace LibraryManagementSystem;

internal class UserInterface
{
  private readonly BooksController _booksController = new();
  private readonly MagazineController _magazineController = new();
  private readonly NewspaperController _newspaperController = new();
  internal void MainMenu()
  {
    // bool exit = false;
    while (true)
    {
      Console.Clear();

      var choice = AnsiConsole.Prompt(
              new SelectionPrompt<MenuOption>()
              .Title("What do you want to do next?")
              .AddChoices(Enum.GetValues<MenuOption>()));

      if (choice == MenuOption.Exit)
      {
        return;
      }

      var itemTypeChoice = AnsiConsole.Prompt(
              new SelectionPrompt<ItemType>()
              .Title("Select the type of item:")
              .AddChoices(Enum.GetValues<ItemType>()));

      switch (choice)
      {
        case MenuOption.ViewBooks:
          ViewItems(itemTypeChoice);
          break;

        case MenuOption.AddBook:
          AddItem(itemTypeChoice);
          break;

        case MenuOption.DeleteBook:
          DeleteItem(itemTypeChoice);
          break;

        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  private void ViewItems(ItemType itemType)
  {
    switch (itemType)
    {
      case ItemType.Book:
        _booksController.ViewItems();
        break;

      case ItemType.Magazine:
        _magazineController.ViewItems();
        break;

      case ItemType.Newspaper:
        _newspaperController.ViewItems();
        break;

      default:
        throw new ArgumentOutOfRangeException(nameof(itemType), itemType, null);
    }
  }
  private void AddItem(ItemType itemType)
  {
    switch (itemType)
    {
      case ItemType.Book:
        _booksController.AddItem();
        break;

      case ItemType.Magazine:
        _magazineController.AddItem();
        break;

      case ItemType.Newspaper:
        _newspaperController.AddItem();
        break;

      default:
        throw new ArgumentOutOfRangeException(nameof(itemType), itemType, null);
    }
  }
  private void DeleteItem(ItemType itemType)
  {
    switch (itemType)
    {
      case ItemType.Book:
        _booksController.DeleteItem();
        break;

      case ItemType.Magazine:
        _magazineController.DeleteItem();
        break;

      case ItemType.Newspaper:
        _newspaperController.DeleteItem();
        break;

      default:
        throw new ArgumentOutOfRangeException(nameof(itemType), itemType, null);
    }
  }
}