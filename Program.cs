/*******************************************************************
* Name: James Lanagan
* Date: 06/07/2026
* Assignment: SDC320 Week 4 Project - Database
*
* Main application class for the Contact Manager database system.
*******************************************************************/

using System.Data.SQLite;

public class Program
{
    public static void Main(string[] args)
    {
        const string dbName = "JamesLanagan.db";

        Console.WriteLine("\nJames Lanagan - Week 4 Database Project\n");

        Console.WriteLine("Welcome to the Contact Manager!");

        SQLiteConnection conn = SQLiteDatabase.Connect(dbName);

        if (conn != null)
        {
            ContactDB.CreateTable(conn);

            ContactDB.AddContact(conn,
                new Contact("John", "Smith", "555-1234", "john@email.com"));

            ContactDB.AddContact(conn,
                new Contact("Jane", "Miller", "555-2222", "jane@email.com"));

            ContactDB.AddContact(conn,
                new Contact("Sam", "Wilson", "555-3333", "sam@email.com"));

            ContactDB.AddContact(conn,
                new Contact("Lisa", "Brown", "555-4444", "lisa@email.com"));

            Console.WriteLine("All Contacts in Database");
            PrintContacts(ContactDB.GetAllContacts(conn));

            Console.WriteLine("Get Contact Using Invalid ID");
            PrintContact(ContactDB.GetContact(conn, -1));

            Contact updated =
                new Contact(2, "Jane", "Johnson",
                "555-9999", "updated@email.com");

            ContactDB.UpdateContact(conn, updated);

            Console.WriteLine("Updated Contact");
            PrintContact(ContactDB.GetContact(conn, 2));

            ContactDB.DeleteContact(conn, 2);

            Console.WriteLine("All Contacts After Delete");
            PrintContacts(ContactDB.GetAllContacts(conn));
        }
    }

    private static void PrintContacts(List<Contact> contacts)
    {
        foreach (Contact c in contacts)
        {
            PrintContact(c);
        }
    }

    private static void PrintContact(Contact c)
    {
        Console.WriteLine("Contact " + c.ID + ":");

        Console.WriteLine("    " + c.FirstName + " " + c.LastName);
        Console.WriteLine("    Phone: " + c.Phone);
        Console.WriteLine("    Email: " + c.Email);

        Console.WriteLine();
    }
}