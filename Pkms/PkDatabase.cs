using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
namespace Test.Pkms
{
    public class PkDatabase
    {

        string sql = @"
CREATE TABLE Pokemon (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Type1 TEXT NOT NULL,
    Type2 TEXT,
    Ability TEXT NOT NULL,
    MaxHP INTEGER,
    Atk INTEGER,
    Def INTEGER,
    SpAINTEGER,
    SpD INTEGER,
    Speed INTEGER
);

CREATE TABLE Moves (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Type TEXT NOT NULL,
    Category TEXT NOT NULL,
    Power INTEGER,
    Accuracy INTEGER
);

INSERT INTO Pokemon VALUES (6, 'Charizard', 'Fire', 'Flying', 78, 84, 78, 109, 85, 100);
INSERT INTO Pokemon VALUES (9, 'Blastoise', 'Water', NULL, 79, 83, 100, 85, 105, 78);

INSERT INTO Moves VALUES (1, 'Flamethrower', 'Fire', 'Special', 90, 100);
INSERT INTO Moves VALUES (2, 'Surf', 'Water', 'Special', 90, 100);";

        /*using var connection = new SqliteConnection("Data Source=pokemon.db");
            connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();*/

    }

}
class Dtbase
{

}
