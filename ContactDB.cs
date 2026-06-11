/*******************************************************************
* Name: James Lanagan
* Date: 06/07/2026
* Assignment: SDC320 Week 4 Project - Database
*
* Handles CRUD operations for the Contacts table.
*******************************************************************/
using System.Data.SQLite;

public class ContactDB
{
    public static void CreateTable(SQLiteConnection conn)
    {
        string sql =
        "CREATE TABLE IF NOT EXISTS Contacts (\n"
        + " ID INTEGER PRIMARY KEY,\n"
        + " FirstName TEXT,\n"
        + " LastName TEXT,\n"
        + " Phone TEXT,\n"
        + " Email TEXT );";
        
        SQLiteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    public static void AddContact(SQLiteConnection conn, Contact c)
    {
        string sql = string.Format(
        "INSERT INTO Contacts(FirstName, LastName, Phone, Email) " +
        "VALUES('{0}','{1}','{2}','{3}')",
        c.FirstName, c.LastName, c.Phone, c.Email);
        SQLiteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    public static void UpdateContact(SQLiteConnection conn, Contact c)
    {
        string sql = string.Format(
        "UPDATE Contacts SET FirstName='{0}', LastName='{1}', " +
        "Phone='{2}', Email='{3}' WHERE ID={4}",
        c.FirstName, c.LastName, c.Phone, c.Email, c.ID);
        SQLiteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    public static void DeleteContact(SQLiteConnection conn, int id)
    {
        string sql = "DELETE FROM Contacts WHERE ID=" + id;
        SQLiteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    public static List<Contact> GetAllContacts(SQLiteConnection conn)
    {
        List<Contact> contacts = new List<Contact>();
        string sql = "SELECT * FROM Contacts";
        SQLiteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        SQLiteDataReader rdr = cmd.ExecuteReader();

        while (rdr.Read())
        {
            contacts.Add(new Contact(
                rdr.GetInt32(0),
                rdr.GetString(1),
                rdr.GetString(2),
                rdr.GetString(3),
                rdr.GetString(4)
            ));
        }

        return contacts;
    }

    public static Contact GetContact(SQLiteConnection conn, int id)
    {
        string sql =
            "SELECT * FROM Contacts WHERE ID=" + id;

        SQLiteCommand cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        SQLiteDataReader rdr = cmd.ExecuteReader();

        if (rdr.Read())
        {
            return new Contact(
                rdr.GetInt32(0),
                rdr.GetString(1),
                rdr.GetString(2),
                rdr.GetString(3),
                rdr.GetString(4)
            );
        }

        return new Contact(-1, "", "", "", "");
    }
}