/*
Name: Gabriela Malaka
<<<<<<< HEAD
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
=======
Date: 11/28/2026
Assignment: SDC320 LAB PROJECT Week 3
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
Description: Abstract base class for all Rolodex CRUD operations inside the Operations folder.
Provides shared protected access to the contact collection and input/search helpers.
*/
// ABSTRACTION: Marked 'abstract' because a generic operation cannot run on its own;
// every concrete operation (Add, Remove, Update, Display) must implement Execute().
public abstract class ContactOperation
{
    // ACCESS SPECIFIER (protected): Allows derived operation classes (AddContact, RemoveContact,
    // UpdateContact, DisplayContacts) to read/modify the list while hiding it from outside callers.
    protected readonly List<Contact> Contacts;

    // ACCESS SPECIFIER (protected): Ensures that only derived classes can access this constructor.
    protected ContactOperation(List<Contact> contacts)
    {
        Contacts = contacts ?? new List<Contact>();
    }

    // ABSTRACTION: Forces all derived classes to implement their specific operation logic.
    public abstract void Execute();

    // ACCESS SPECIFIER (protected): Shared helper methods available only to derived operations,
    // eliminating duplicated search and prompt logic across separate files.
    protected Contact? FindContactByName()
    {
        string first = PromptRequired("Enter First Name: ");
        string last = PromptRequired("Enter Last Name: ");

        return Contacts.FirstOrDefault(c =>
            c.FirstName.Equals(first, StringComparison.OrdinalIgnoreCase) &&
            c.LastName.Equals(last, StringComparison.OrdinalIgnoreCase));
    }
    protected string PromptRequired(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    }
}