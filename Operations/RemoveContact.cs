/*
Name: Gabriela Malaka
<<<<<<< HEAD
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
=======
Date: 11/28/2026
Assignment: SDC320 LAB PROJECT Week 3
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
Description: This file contains the code for removing a contact
from the Rolodex/Contact Management application. The user can select
which contact to be permanently deleted from the Rolodex.
*/
public class RemoveContact : ContactOperation
{
    // ACCESS SPECIFIER (private): Controls whether user confirmation is required before deletion.
    private readonly bool _requireConfirmation;

    // CONSTRUCTORS: Overloaded constructors allow standard removal with confirmation
    // or immediate removal without prompting.
    public RemoveContact(List<Contact> contacts) : this(contacts, true)
    {
    }

    public RemoveContact(List<Contact> contacts, bool requireConfirmation) : base(contacts)
    {
        _requireConfirmation = requireConfirmation;
    }

    // ABSTRACTION IMPLEMENTATION: Locates contact via inherited protected helper and removes it.
    public override void Execute()
    {
        Console.WriteLine("\n--- REMOVE CONTACT ---");
        Contact? target = FindContactByName();

        if (target == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }

        if (_requireConfirmation && !ConfirmDeletion(target))
        {
            Console.WriteLine("Removal cancelled.");
            return;
        }

        Contacts.Remove(target);
        Console.WriteLine($"Removed {target.FirstName} {target.LastName} from the Rolodex.");
    }

    // ACCESS SPECIFIER (private): Confirmation prompt is encapsulated inside RemoveContact.
    private bool ConfirmDeletion(Contact target)
    {
        Console.Write($"Are you sure you want to remove {target.FirstName} {target.LastName}? (y/n): ");
        return Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) ?? false;
    }
}