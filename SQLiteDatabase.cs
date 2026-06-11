/*******************************************************************
* Name: James Lanagan
* Date: 06/07/2026
* Assignment: SDC320 Week 4 Project - Database
*
* Provides support for connecting to a SQLite database.
*******************************************************************/
using System.Data.SQLite;

public class SQLiteDatabase
{
    public static SQLiteConnection Connect(string database)
    {
        string cs = @"Data Source=" + database;

        SQLiteConnection conn = new SQLiteConnection(cs);

        try
        {
            conn.Open();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return conn;
    }
}