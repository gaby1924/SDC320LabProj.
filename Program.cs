/*
Name: Gabriela Malaka
<<<<<<< HEAD
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
=======
Date: 11/12/2026
Assignment: SDC320 LAB PROJECT
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
Description: this is the main program file for the Rolodex/Contact
Management application. This file contains the main program logic
for adding, updating, removing, and displaying contacts.*/
//DISPLAY MENU AND GET USER CHOICE
Menu menu = new Menu();
<<<<<<< HEAD

//Initialize an empty collection of abstract Contact objects
//User-entered BusinessContacts and PersonalContacts are stored here
=======
//initialize an empty collection of abstract contact references
//user-entered BusinessContact and PersonalContacts are stored here
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
List<Contact> rolodexRecords = new List<Contact>();

bool running = true;
while (running)
{
    menu.DisplayMenu();
    int choice = menu.GetUserChoice();
<<<<<<< HEAD
    //ABSTRACTION & POLYMORPHISM IN ACITON: Each menu selection instantiates a concrete subclass
=======
    //ABSTRACTION & POLYMORPHISM IN ACTION: Each menu selection instantiates a concrete subclass
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
    // of ContactOperation and runs its overridden Execute() method.
    ContactOperation? operation = choice switch
    {
        1 => new AddContact(rolodexRecords),
        2 => new RemoveContact(rolodexRecords),
        3 => new UpdateContact(rolodexRecords),
        4 => new DisplayContacts(rolodexRecords),
        _ => null
    };
    if (choice == 5)
    {
        Console.WriteLine("\nExiting the Rolodex application. Goodbye!");
        running = false;
    }
    else if (operation != null)
    {
        operation.Execute();
    }
    else
    {
<<<<<<< HEAD
        Console.WriteLine("Invalid choice. Please select a valid option from the menu.");
    }
=======
        Console.WriteLine("\nInvalid choice. Please enter a number between 1 and 5.");
    } 
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
}