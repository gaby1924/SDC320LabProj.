/*
Name: Gabriela Malaka
<<<<<<< HEAD
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
=======
Date: 11/28/2026
Assignment: SDC320 LAB PROJECT Week 3
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
Description: This file contains the code for updating an existing contact
in the Rolodex/Contact Management application. The user can modify a contact's
details such as first name, last name, phone number, email address, and 
which group the contact belongs to: Business, Family, or Friends.
*/
public class UpdateContact : ContactOperation
{
    // CONSTRUCTOR: Chains contact list up to abstract ContactOperation base class.
    public UpdateContact(List<Contact> contacts) : base(contacts)
    {
    }

    // ABSTRACTION IMPLEMENTATION: Uses protected FindContactByName() from base class
    // and calls abstract UpdateSpecificDetails() on the matched Contact object.
    public override void Execute()
    {
        Console.WriteLine("\n--- UPDATE CONTACT ---");
        Contact? target = FindContactByName();

        if (target == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }

        Console.WriteLine("Press Enter on any prompt to keep the current value.");
        target.PhoneNumber = PromptOptionalUpdate("Phone Number", target.PhoneNumber);
        target.Email = PromptOptionalUpdate("Email", target.Email);

        Console.WriteLine("Phone number and email updated successfully.");
    }

    // ACCESS SPECIFIER (private): Internal helper used only by UpdateContact.
    private string PromptOptionalUpdate(string fieldName, string currentValue)
    {
        Console.Write($"New {fieldName} (current: {currentValue}): ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? currentValue : input.Trim();
    }
}