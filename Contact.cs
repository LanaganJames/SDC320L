/*******************************************************************
* Name: James Lanagan
* Date: 06/07/2026
* Assignment: SDC320 Week 4 Project - Database
*
* Represents a Contact in the database.
*******************************************************************/

public class Contact
{
    public int ID { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Phone { get; set; }

    public string Email { get; set; }

    public Contact(int id, string firstName,
        string lastName, string phone, string email)
    {
        ID = id;
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Email = email;
    }

    public Contact(string firstName,
        string lastName, string phone, string email)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Email = email;
    }
}