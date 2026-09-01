using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Car 
{
    public class FuelLogRepository
    {
        private readonly string _filePath; //holds path to file where fuel records are stored

        public FuelLogRepository(string filePath) 
        {
            _filePath = filePath; //stores the file path
            InitializeFile(); //runs the method to initialize file if it doesn't exist
        }

        private void InitializeFile()
        {
            if (!File.Exists(_filePath)) //checks if csv file exists
            {
                File.WriteAllText(_filePath, "Date,Mileage,Fuel,Paid" + Environment.NewLine); //if not creates the file and writes the header line
            }
        }

        public void AppendRecord(FuelRecord record)
        {
            File.AppendAllText(_filePath, record.ToCsvLine() + Environment.NewLine); //appends a new record to the file
        }

        public List<FuelRecord> GetAllRecords() //method to read all records from the file and return them as a list of FuelRecord objects
        {
            var records = new List<FuelRecord>(); //initializes an empty list to hold the records

            if (!File.Exists(_filePath)) //if file doesn't exist, returns the empty list
            {
                return records;
            }

            string[] lines = File.ReadAllLines(_filePath); //opens the file and reads all lines into an array of strings

            for (int i = 1; i < lines.Length; i++) //loops through the lines starting from index 1 to skip the header line (0)
            {
                string line = lines[i].Trim(); //removes whitespaces
                if (string.IsNullOrWhiteSpace(line)) continue; //if the line is empty, skips to the next iteration

                string[] parts = line.Split(','); //splits the line into parts using comma
                if (parts.Length == 4) //checks that the line has exactly 4 columns
                {
                    if (DateOnly.TryParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) &&
                        int.TryParse(parts[1], out var mileage) &&
                        decimal.TryParse(parts[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var fuel) &&
                        decimal.TryParse(parts[3], NumberStyles.Number, CultureInfo.InvariantCulture, out var paid)) //parses each part back into the original data type
                    {
                        records.Add(new FuelRecord(date, mileage, fuel, paid)); //if parsing is successful, creates a new FuelRecord object and adds it to the list
                    }
                }
            }

            return records; //returns the list of records
        }
       
        public bool DeleteRecordAt(int index) //deletes a record (0-based list index)
        {
            List<FuelRecord> records = GetAllRecords(); //retrieves all records from the CSV file

            if (index < 0 || index >= records.Count) //checks if the provided index is out of bounds of the list
            {
                return false;
            }

            records.RemoveAt(index); //removes the record at the specified index from the list
            OverwriteAllRecords(records); //calls a method to rewrite the CSV file with the updated list of records
            return true; //returns true to indicate that the deletion was successful
        }

        private void OverwriteAllRecords(List<FuelRecord> records) //rewrites the CSV file completely with the updated list
        {
            var lines = new List<string> //initializes a new list of strings to hold the lines to be written to the file
            {
                "Date,Mileage,Fuel,Paid" //header
            };

            foreach (var record in records) //loops through each FuelRecord object in the list and converts it to a CSV line
            {
                lines.Add(record.ToCsvLine()); //adds the CSV line to the list of lines
            }

            File.WriteAllLines(_filePath, lines); //writes all lines to the CSV file, overwriting any existing content
        }
    }
}