/*
Name: Gabriela Malaka
<<<<<<< HEAD
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
Description: Base Contact class containing shared attributes for all 
contact types. Demonstrates composition via the Address property.
*/
//BASE CLASS FOR ALL CONTACT TYPES
public class Contact
=======
Date: 11/12/2026
Assignment: SDC320 LAB PROJECT - WEEK 1
Description: Base Contact class containing shared attributes for all 
contact types. Demonstrates composition via the Address property.
*/
// INTERFACE IMPLEMENTATION & COMPOSITION: Contact implements IDisplayable and "has-a" Address
public class Contact : IDisplayable
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    //DEMONSTRATING COMPOSITION: Contact HAS AN Address
    public Address ContactAddress { get; set; }

    //CONSTRUCTOR FOR INITIALIZING CONTACT OBJECTS
    public Contact(string firstName, string lastName, string email, string phoneNumber, Address contactAddress)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        ContactAddress = contactAddress;
    }
<<<<<<< HEAD
    //METHOD TO DISPLAY CONTACT DETAILS
=======
    //IMPLEMENTING IDISPLAYABLE INTERFACE
>>>>>>> 0977f03966c6d37fdc00f9dbeccf9483e85b791c
    public virtual void DisplayContact()
    {
        Console.WriteLine($"Name: {FirstName} {LastName}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Phone: {PhoneNumber}");
        Console.WriteLine($"Address: {ContactAddress}");
    }
}