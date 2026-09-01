using System;
using System.Collections.Generic;

namespace Car
{
    public static class CsvTest
    {
        public static void Main() //entry point of the program
        {
            var repo = new FuelLogRepository("fuel_log.csv"); //creates an instance of FuelLogRepository with the file path "fuel_log.csv" to store fuel records
            var inputReader = new ConsoleInputReader(); //creates an instance of ConsoleInputReader to handle user input from the console

            bool keepRunning = true; //A control flag used to keep the main menu loop active until the user decides to exit

            while (keepRunning) //infinite loop until keepRunning is false (when user exits the program)
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine("    CAR FUEL LOG MANAGER");
                Console.WriteLine("=================================");
                Console.WriteLine("1) Add New Fuel Record");
                Console.WriteLine("2) Display All Saved Records");
                Console.WriteLine("3) Delete Record");
                Console.WriteLine("4) Exit");
                Console.WriteLine("=================================");
                Console.Write("Select an option (1-4): ");

                string choice = (Console.ReadLine() ?? "").Trim(); //reads user's choice and trims whitespace, if input is null, defaults to an empty string

                switch (choice) 
                {
                    case "1": //triggers method AddNewRecord to add a new fuel record
                        AddNewRecord(repo, inputReader); 
                        break;

                    case "2": //triggers method DisplayAllRecords to display all saved fuel records
                        DisplayAllRecords(repo); 
                        break;

                    case "3": //triggers method DeleteRecord to delete a fuel record
                        DeleteRecord(repo, inputReader);
                        break;

                    case "4": //breaks while loop and exits the program
                        Console.WriteLine("\nExiting program. Goodbye!");
                        keepRunning = false;
                        break;
                    
                    default: //any invaliid input defaults to prompting user to try again
                        Console.WriteLine("\nInvalid option! Press any key to try again...");
                        Console.ReadKey(true);
                        break;
                }
            }
        }

        private static void AddNewRecord(FuelLogRepository repo, ConsoleInputReader inputReader) //method to add a new fuel record
        {
            while (true) 
            {
                Console.Clear();
                Console.WriteLine("=== Add New Fuel Record ===");

                //checks for valid input for each field, if invalid input is given, returns to main menu
                DateOnly? date = inputReader.ReadDate("date in format yyyy-mm-dd: ");
                if (date == null) return;

                int? mileage = inputReader.ReadInt("mileage in integer format: ");
                if (mileage == null) return;

                decimal? fuel = inputReader.ReadDecimal("fuel volume with 3 decimal places: ");
                if (fuel == null) return;

                decimal? paid = inputReader.ReadDecimal("amount paid with 2 decimal places: ");
                if (paid == null) return;

                //creates a new FuelRecord object with the validated input values
                FuelRecord record = new FuelRecord(date.Value, mileage.Value, fuel.Value, paid.Value);

                //gets the last record from the existing records to pass as the previous record for calculations in the ToString method
                List<FuelRecord> existingRecords = repo.GetAllRecords();
                FuelRecord? previousRecord = existingRecords.Count > 0 ? existingRecords[existingRecords.Count - 1] : null;

                //pass the previous record so calculations display correctly right away
                Console.WriteLine($"\nYou entered:\n{record.ToString(previousRecord)}");
                Console.Write("Is this information correct? (1 = save / 2 = retry / any key = return to main menu): ");
                string choice = (Console.ReadLine() ?? "").Trim();

                if (choice == "1") //if user confirms the information is correct, appends the record to the CSV file and notifies the user
                {
                    repo.AppendRecord(record);
                    Console.WriteLine("\nData successfully saved to CSV!");
                    Console.WriteLine("Press any key to return to main menu...");
                    Console.ReadKey(true);
                    break;
                }
                else if (choice == "2") //restarts entry form
                {
                    continue;
                }
                else //returns to main menu
                {
                    break;
                }
            }
        }

        private static void DisplayAllRecords(FuelLogRepository repo) //method to display all saved fuel records
        {
            Console.Clear();
            Console.WriteLine("=== Saved Fuel Records ===");

            List<FuelRecord> records = repo.GetAllRecords(); //retrieves all saved records from the CSV file and stores them in a list of FuelRecord objects

            if (records.Count == 0) //checks if the returned list is empty, if so, notifies the user that no records were found
            {
                Console.WriteLine("\nNo records found in fuel_log.csv.");
            }
            else //if records exist, loops through the list and prints each record
            {
                Console.WriteLine($"\nFound {records.Count} record(s):\n"); //displays the number of records found
                for (int i = 0; i < records.Count; i++)
                {
                    FuelRecord? previousRecord = i > 0 ? records[i - 1] : null; //stores the previous record for calculating traveled distance and fuel economy, if it exists (null for the first record)

                    Console.WriteLine($"Record #{i + 1}:"); //displays the record number (1-based index) for user reference
                    Console.WriteLine(records[i].ToString(previousRecord)); //calls the ToString method of the FuelRecord class to display the record's details, passing in the previous record for calculations
                }
            }

            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey(true); //waits for user input before returning to the main menu
        }

        private static void DeleteRecord(FuelLogRepository repo, ConsoleInputReader inputReader) //method to delete a fuel record
        {
            Console.Clear();
            Console.WriteLine("=== Delete a Fuel Record ===");

            List<FuelRecord> records = repo.GetAllRecords(); //retrieves all saved records from the CSV file and stores them in a list of FuelRecord objects

            if (records.Count == 0) //if returned list empty, notifies user that there are no records and returns to the main menu
            {
                Console.WriteLine("\nNo records available to delete.");
                Console.WriteLine("Press any key to return to main menu...");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine($"\nSelect a record number to delete (1 to {records.Count}):\n"); //display all records with 1-based index numbers
            for (int i = 0; i < records.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {records[i].Date:yyyy-MM-dd} | {records[i].Mileage} mi | {records[i].FuelVolume} lt | {records[i].AmountPaid} gel");
            }

            int? selectedIndex = inputReader.ReadInt("\nEnter record number to delete (or press Enter/3 invalid attempts to cancel): "); //prompts user to select num of record to delete, return to main menu if invalid input

            if (selectedIndex.HasValue) //if input is valid, deletes selected record
            {
                int recordNumber = selectedIndex.Value; //stores the 1-based record number selected by the user
                int actualIndex = recordNumber - 1; //convert 1-based display number to 0-based list index

                if (actualIndex >= 0 && actualIndex < records.Count) //checks if selected record number is valid (within the bounds of the list)
                {
                    FuelRecord targetRecord = records[actualIndex]; //stores FuelRecord object for confirmation before deletion

                    Console.WriteLine($"\nAre you sure you want to delete Record #{recordNumber}?");
                    Console.WriteLine(targetRecord);
                    Console.Write("Confirm deletion? (1 = Yes, Delete / Any other key = Cancel): "); //confirms with user before deleting

                    if ((Console.ReadLine() ?? "").Trim() == "1") //if confirmed, calls DeleteRecordAt method and deletes record
                    {
                        bool success = repo.DeleteRecordAt(actualIndex); 
                        if (success) //if deleted successfuly 
                        {
                            Console.WriteLine("\nRecord successfully deleted!");
                        }
                        else //if not deleted 
                        {
                            Console.WriteLine("\nFailed to delete record.");
                        }
                    }
                    else //if user cancels deletion
                    {
                        Console.WriteLine("\nDeletion cancelled.");
                    }
                }
                else //if selected record number is invalid, notifies user
                {
                    Console.WriteLine("\nInvalid record number selected.");
                }
            }

            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey(true); //waits for user input before returning to the main menu
        }
    }
}