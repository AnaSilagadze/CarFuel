using System;
using System.Collections.Generic;
using System.Linq;

namespace CarFuel
{
    public static class CsvTest
    {
        public static void Main() //entry point of the program, responsible for initializing the application and handling user interactions
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var repo = new FuelLogRepository(); //creates an instance of the FuelLogRepository class, which manages the storage and retrieval of car and fuel records from CSV files
            var inputReader = new ConsoleInputReader(); //creates an instance of the ConsoleInputReader class, which handles user input from the console

            bool keepRunning = true; //flag to control the main loop of the program, allowing the user to continue interacting with the application until they choose to exit

            while (keepRunning) //main loop of the program, which continues to run until the user chooses to exit
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine("    CAR FUEL LOG MANAGER");
                Console.WriteLine("=================================");

                List<CarModel> cars = repo.GetAllCars(); //retrieves the list of all car records from the repository, which reads from the cars.csv file

                if (cars.Count == 0) //checks if there are no car records available, prompting the user to add a new car or exit
                {
                    Console.WriteLine("No cars found! Please add a car first.\n");
                    Console.WriteLine("1) Add a New Car");
                    Console.WriteLine("2) Exit");
                    Console.WriteLine("=================================");
                    Console.Write("Select an option (1-2): ");

                    string initChoice = (Console.ReadLine() ?? "").Trim();
                    if (initChoice == "1")
                    {
                        AddNewCar(repo);
                    }
                    else if (initChoice == "2")
                    {
                        keepRunning = false;
                    }
                    continue;
                }

                Console.WriteLine("Available Cars:"); 
                foreach (var car in cars) //loops through the list of car records and displays each car's ID and name in the console, allowing the user to see which cars are available for management
                {
                    Console.WriteLine($"  [{car.Id}] {car.Name}");
                }
                Console.WriteLine("---------------------------------");
                Console.WriteLine("1) Select Car to Manage Records");
                Console.WriteLine("2) Add a New Car");
                Console.WriteLine("3) Exit");
                Console.WriteLine("=================================");
                Console.Write("Select an option (1-3): ");

                string choice = (Console.ReadLine() ?? "").Trim(); //reads the user's choice from the console and stores it in the variable 'choice' for further processing in the switch statement below

                switch (choice)
                {
                    case "1":
                        SelectAndManageCar(repo, inputReader, cars);
                        break;

                    case "2":
                        AddNewCar(repo);
                        break;

                    case "3":
                        Console.WriteLine("\nExiting program. Goodbye!");
                        keepRunning = false;
                        break;

                    default:
                        Console.WriteLine("\nInvalid option! Press any key to try again...");
                        Console.ReadKey(true);
                        break;
                }
            }
        }

        private static void AddNewCar(FuelLogRepository repo) //method to handle the process of adding a new car record to the repository, prompting the user for the car's name and saving it if valid
        {
            Console.Clear();
            Console.WriteLine("=== Add New Car ===");
            Console.Write("Enter Car Name/Model (e.g., Toyota Prius): ");
            string name = (Console.ReadLine() ?? "").Trim(); //reads the user's input for the car's name and stores it in the variable 'name' for further processing

            if (!string.IsNullOrWhiteSpace(name)) //checks if the provided car name is valid
            {
                repo.AddCar(name); //adds the new car record to the repository, which saves it to the cars.csv file
                Console.WriteLine($"\nCar '{name}' successfully added!"); 
            }
            else
            {
                Console.WriteLine("\nCar creation cancelled (invalid name).");
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey(true);
        }

        private static void SelectAndManageCar(FuelLogRepository repo, ConsoleInputReader inputReader, List<CarModel> cars) //method to select and manage a specific car's records
        {
            Console.Write("\nEnter Car ID: ");
            if (!int.TryParse(Console.ReadLine(), out int carId) || !cars.Exists(c => c.Id == carId)) //checks if the provided car ID is valid and exists in the list of cars
            {
                Console.WriteLine("Invalid Car ID! Press any key to return...");
                Console.ReadKey(true);
                return;
            }

            CarModel selectedCar = cars.Find(c => c.Id == carId)!; //finds the selected car in the list of cars based on the provided car ID and stores it in the variable 'selectedCar' for further management of its records
            bool carMenuRunning = true; //flag to control the loop for managing the selected car's records

            while (carMenuRunning) //loop for managing the selected car's records
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine($"   MANAGING: {selectedCar.Name.ToUpper()} (ID: {selectedCar.Id})");
                Console.WriteLine("=================================");
                Console.WriteLine("1) Add New Fuel Record");
                Console.WriteLine("2) Display Saved Records");
                Console.WriteLine("3) Delete a Record");
                Console.WriteLine("4) Back to Main Menu");
                Console.WriteLine("=================================");
                Console.Write("Select an option (1-4): ");

                string choice = (Console.ReadLine() ?? "").Trim(); //reads the user's choice for managing the selected car's records and stores it in the variable 'choice' for further processing in the switch statement below

                switch (choice)
                {
                    case "1":
                        AddNewRecord(repo, inputReader, selectedCar);
                        break;

                    case "2":
                        DisplayAllRecords(repo, selectedCar);
                        break;

                    case "3":
                        DeleteRecord(repo, inputReader, selectedCar);
                        break;

                    case "4":
                        carMenuRunning = false;
                        break;

                    default:
                        Console.WriteLine("\nInvalid option! Press any key to try again...");
                        Console.ReadKey(true);
                        break;
                }
            }
        }

        private static void AddNewRecord(FuelLogRepository repo, ConsoleInputReader inputReader, CarModel car) //method to add a new record for the selected car
        {
            List<FuelRecord> existingRecords = repo.GetRecordsForCarChronological(car.Id); //retrieves the existing fuel records for the selected car from the repository, which reads from the fuel_log.csv file
            FuelRecord? previousRecord = existingRecords.Count > 0 ? existingRecords[existingRecords.Count - 1] : null; //stores the most recent fuel record for the selected car, if any exist, to be used for calculations
            int newRecordNum = existingRecords.Count + 1; //determines the number of the new record being added, which is one more than the count of existing records for the selected car

            string topBorder    = "┌─────┬────────────┬─────────────┬───────────┬────────────┬───────────┬────────────┬──────────┐";
            string header       = "│ #   │ Date       │ Mileage     │ Fuel      │ Paid       │ Price     │ Traveled   │ MPG      │";
            string divider      = "├─────┼────────────┼─────────────┼───────────┼────────────┼───────────┼────────────┼──────────┤";
            string bottomBorder = "└─────┴────────────┴─────────────┴───────────┴────────────┴───────────┴────────────┴──────────┘";

            while (true) //loop to continuously prompt the user for input until they either save the new record, retry, or cancel the operation
            {
                DateOnly? date = null;
                int? mileage = null;
                decimal? fuel = null;
                decimal? paid = null;

                void DrawScreen() //local func to clear console and display current input values
                {
                    Console.Clear();
                    Console.WriteLine($"=== Add New Fuel Record for {car.Name} (ID: {car.Id}) ===\n");
                    Console.WriteLine(topBorder);
                    Console.WriteLine(header);
                    Console.WriteLine(divider);
                    Console.WriteLine(FuelRecord.ToPreviewTableRow(newRecordNum, date, mileage, fuel, paid, previousRecord));
                    Console.WriteLine(bottomBorder);
                    Console.WriteLine();
                }

                DrawScreen(); 
                date = inputReader.ReadDate("Enter date (yyyy-MM-dd): ");
                if (date == null) return;

                DrawScreen();
                mileage = inputReader.ReadInt("Enter mileage (mi): ");
                if (mileage == null) return;

                DrawScreen();
                fuel = inputReader.ReadDecimal("Enter fuel volume (lt): ");
                if (fuel == null) return;

                DrawScreen();
                paid = inputReader.ReadDecimal("Enter amount paid (gel): ");
                if (paid == null) return;

                DrawScreen();
                FuelRecord record = new FuelRecord(car.Id, date.Value, mileage.Value, fuel.Value, paid.Value); //creates a new FuelRecord object with the provided input values for the selected car

                Console.Write("Save this record? (1 = Save / 2 = Retry / Any key = Cancel): "); 
                string choice = (Console.ReadLine() ?? "").Trim(); //reads the user's choice and stores it in the variable 'choice' for further processing in the if-else statement below

                if (choice == "1")
                {
                    repo.AppendRecord(record);
                    Console.WriteLine("\nRecord successfully saved to CSV!");
                    Console.WriteLine("Press any key to return...");
                    Console.ReadKey(true);
                    break;
                }
                else if (choice == "2")
                {
                    continue;
                }
                else
                {
                    break;
                }
            }
        }

        private static void DisplayAllRecords(FuelLogRepository repo, CarModel car)
        {
            Console.Clear();
            Console.WriteLine($"=== Saved Fuel Records for {car.Name} (ID: {car.Id}) ===");

            List<FuelRecord> chronological = repo.GetRecordsForCarChronological(car.Id);
            List<FuelRecord> latestFirst = repo.GetRecordsForCarLatestFirst(car.Id);

            if (latestFirst.Count == 0)
            {
                Console.WriteLine($"\nNo records found for {car.Name}.");
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey(true);
                return;
            }

            // Map each record to the fill-up that came immediately before it in time/mileage
            var earlierRecordMap = chronological
                .Select((record, idx) => new
                {
                    Record = record,
                    Earlier = idx > 0 ? chronological[idx - 1] : null
                })
                .ToDictionary(x => x.Record, x => x.Earlier);

            Console.WriteLine($"\nFound {latestFirst.Count} record(s) (Latest to Earliest):\n");

            string topBorder = "┌─────┬────────────┬─────────────┬───────────┬────────────┬───────────┬────────────┬──────────┐";
            string header = "│ #   │ Date       │ Mileage     │ Fuel      │ Paid       │ Price     │ Traveled   │ MPG      │";
            string divider = "├─────┼────────────┼─────────────┼───────────┼────────────┼───────────┼────────────┼──────────┤";
            string bottomBorder = "└─────┴────────────┴─────────────┴───────────┴────────────┴───────────┴────────────┴──────────┘";

            Console.WriteLine(topBorder);
            Console.WriteLine(header);
            Console.WriteLine(divider);

            for (int i = 0; i < latestFirst.Count; i++)
            {
                FuelRecord current = latestFirst[i];
                FuelRecord? earlier = earlierRecordMap.GetValueOrDefault(current);

                Console.WriteLine(current.ToTableRow(i + 1, earlier));

                if (i < latestFirst.Count - 1)
                {
                    Console.WriteLine(divider);
                }
            }

            Console.WriteLine(bottomBorder);

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey(true);
        }

        private static void DeleteRecord(FuelLogRepository repo, ConsoleInputReader inputReader, CarModel car)
        {
            Console.Clear();
            Console.WriteLine($"=== Delete Record for {car.Name} ===");

            List<FuelRecord> records = repo.GetRecordsForCarLatestFirst(car.Id);

            if (records.Count == 0)
            {
                Console.WriteLine("\nNo records available to delete.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine($"\nSelect a record number to delete (1 to {records.Count}):\n");
            for (int i = 0; i < records.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {records[i].Date:yyyy-MM-dd} | {records[i].Mileage} mi | {records[i].FuelVolume:F3} lt | {records[i].AmountPaid:F2} gel");
            }

            int? selectedIndex = inputReader.ReadInt("\nEnter record number to delete: ");

            if (selectedIndex.HasValue)
            {
                int actualIndex = selectedIndex.Value - 1;

                if (actualIndex >= 0 && actualIndex < records.Count)
                {
                    Console.Write("Confirm deletion? (1 = Yes / Any key = Cancel): ");
                    if ((Console.ReadLine() ?? "").Trim() == "1")
                    {
                        bool success = repo.DeleteRecordAt(car.Id, actualIndex);
                        Console.WriteLine(success ? "\nRecord successfully deleted!" : "\nFailed to delete record.");
                    }
                    else
                    {
                        Console.WriteLine("\nDeletion cancelled.");
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid record number selected.");
                }
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey(true);
        }
    }
}