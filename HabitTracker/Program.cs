using System;
using System.Globalization;
using Microsoft.Data.Sqlite;
namespace HabitTracker
{
    class Progam
    {
        static string connectionString = @"Data Source=habit-Tracker.db";
        static void Main(string[] args)
        {


            using(var connection = new SqliteConnection(connectionString)){
                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText = 
                    @"CREATE TABLE IF NOT EXISTS drinking_water (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date TEXT,
                        Quantity INTEGER
                        )";
                tableCmd.ExecuteNonQuery();
                connection.Close();
            } 
            GetUserInput();
        }
        
        static void GetUserInput()
        {
            Console.Clear();
            bool closeApp = false;
            while (!closeApp)
            {
                Console.WriteLine("\n\nMAIN MENU");
                Console.WriteLine("\n 0: Close application");
                Console.WriteLine("1: View all records");
                Console.WriteLine("2: Insert Record");
                Console.WriteLine("3: Delete Record");
                Console.WriteLine("4: Update Record");
                Console.WriteLine("--------------------------------------------------");
                var input = Console.ReadLine();
                if (!int.TryParse(input, out var choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number from the menu.");
                    continue;
                }
                switch (choice)
                {
                    case 0:
                        closeApp = true;
                        break;
                    case 1:
                        GetAllRecords();
                        break;
                    case 2:
                        Insert();
                        break;
                    case 3:
                        Delete();
                        break;
                    case 4:
                        Update();
                        break;
                    default:
                        Console.WriteLine("Invalid command");
                        break;
                }

            }
        }
        private static void Insert()
        {
            string date = getDateInput();
            int quantity = getNumberInput("Please choose your daily liqued amount");
            using(var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                
                tableCmd.CommandText = 
                    $"INSERT INTO drinking_water(date, quantity) VALUES('{date}', {quantity})";

                tableCmd.ExecuteNonQuery();
                
                connection.Close();
            } 
        }
        internal static string getDateInput()
        {
            Console.WriteLine("Please insert the date or write 0");
            var input = Console.ReadLine();
            if (input == "0")
            {
                DateTime date = DateTime.Now;
                return date.ToString();   

            } else {

                return input ?? string.Empty;
            }
            

        }
        internal static int getNumberInput(String message)
        {
            Console.WriteLine(message);
            string? numberInput = Console.ReadLine();
            if (numberInput == "0") GetUserInput();
            int finalInput = int.Parse(numberInput ?? "0");
            return finalInput;
        }

        private static void GetAllRecords()
        {
            using(var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                
                tableCmd.CommandText = 
                    $"SELECT * FROM drinking_water";

                List<DrinkingWater> tableData = new();
                SqliteDataReader reader = tableCmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        tableData.Add(
                            new DrinkingWater
                            {
                                Id = reader.GetInt32(0),
                                Date = DateTime.ParseExact(reader.GetString(1), "dd/MM/yyyy HH.mm.ss", CultureInfo.InvariantCulture),
                                Quantity = reader.GetInt32(2),
                            } ); ;
                    }
                } else {
                    Console.WriteLine("No rows found");
                }

                connection.Close();

                foreach (var dw in tableData)
                {
                    Console.WriteLine($"{dw.Id}, {dw.Date}, {dw.Quantity}");
                }
            } 
        }

        private static void Delete()
        {
            Console.Clear();
            GetAllRecords();
            var recordId = getNumberInput("Insert id for index you want to delete");
            using(var connection = new SqliteConnection(connectionString))
              {
                    connection.Open();
                    var tableCmd = connection.CreateCommand();
                    
                    tableCmd.CommandText = 
                        $"DELETE FROM drinking_water WHERE Id = '{recordId}'";
                    int rowCount = tableCmd.ExecuteNonQuery();

                    if (rowCount == 0)
                    {
                        Console.WriteLine($"The ID {recordId} does not exist \n\n");
                        Delete();        
                    }
                    Console.WriteLine($"\nID {recordId} was deleted \n\n");
              }
        }
        private static void Update()
        {
            Console.Clear();
            GetAllRecords();
            var recordId = getNumberInput("Insert id for index you want to update\n\n");
            using(var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var checkCmd = connection.CreateCommand();
                checkCmd.CommandText = $"SELECT EXISTS(SELECT 1 FROM drinking_water WHERE Id = {recordId})";
                int checkQuery = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (checkQuery == 0)
                {
                    Console.WriteLine($"\n\nRecord with Id {recordId}, doesn't exist\n\n");
                    connection.Close();
                    Update();
                }

                string date = getDateInput();
                var quantity = getNumberInput("Please insert number of units");
                var tableCmd = connection.CreateCommand();
                
                tableCmd.CommandText = @$"
                    UPDATE drinking_water 
                    SET date = '{date}', 
                    quantity = {quantity} 
                    WHERE Id = {recordId}";

                tableCmd.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
    
}
public class DrinkingWater
{
    public int Id {get; set;}
    public DateTime Date {get; set;}
    public int Quantity {get; set;}
    
}

