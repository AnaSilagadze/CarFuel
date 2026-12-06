using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq; 

namespace CarFuel
{
    public class FuelLogRepository
    {
        private readonly string _carsFilePath;
        private readonly string _fuelFilePath;

        public FuelLogRepository()
        {
            _carsFilePath = Path.GetFullPath("cars.csv");
            _fuelFilePath = Path.GetFullPath("fuel_log.csv");

            InitializeFiles();
        }

        private void InitializeFiles()
        {
            if (!File.Exists(_carsFilePath))
            {
                File.WriteAllText(_carsFilePath, "Id,Name" + Environment.NewLine);
            }

            if (!File.Exists(_fuelFilePath))
            {
                File.WriteAllText(_fuelFilePath, "CarId,Date,Mileage,Fuel,Paid" + Environment.NewLine);
            }
        }

        public List<CarModel> GetAllCars()
        {
            if (!File.Exists(_carsFilePath)) return new List<CarModel>();

            return File.ReadAllLines(_carsFilePath)
                .Skip(1)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.Split(','))
                .Where(parts => parts.Length == 2 && int.TryParse(parts[0], out _))
                .Select(parts => new CarModel(int.Parse(parts[0]), parts[1]))
                .ToList();
        }

        public List<FuelRecord> GetAllFullRecords()
        {
            if (!File.Exists(_fuelFilePath)) return new List<FuelRecord>();

            return File.ReadAllLines(_fuelFilePath)
                .Skip(1)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.Split(','))
                .Where(parts =>
                    parts.Length == 5 &&
                    int.TryParse(parts[0], out _) &&
                    DateOnly.TryParseExact(parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) &&
                    int.TryParse(parts[2], out _) &&
                    decimal.TryParse(parts[3], NumberStyles.Number, CultureInfo.InvariantCulture, out _) &&
                    decimal.TryParse(parts[4], NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                .Select(parts => new FuelRecord(
                    int.Parse(parts[0]),
                    DateOnly.ParseExact(parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None),
                    int.Parse(parts[2]),
                    decimal.Parse(parts[3], NumberStyles.Number, CultureInfo.InvariantCulture),
                    decimal.Parse(parts[4], NumberStyles.Number, CultureInfo.InvariantCulture)))
                .ToList();
        }

        public void AddCar(string name)
        {
            var cars = GetAllCars();
            int newId = cars.Count > 0 ? cars.Max(c => c.Id) + 1 : 1;
            var newCar = new CarModel(newId, name);
            File.AppendAllText(_carsFilePath, newCar.ToCsvLine() + Environment.NewLine);
        }

        public void AppendRecord(FuelRecord record)
        {
            File.AppendAllText(_fuelFilePath, record.ToCsvLine() + Environment.NewLine);
        }

        // Earliest to latest (used when finding the previous/earlier record for Traveled & MPG)
        public List<FuelRecord> GetRecordsForCarChronological(int carId)
        {
            return GetAllFullRecords()
                .Where(r => r.CarId == carId)
                .OrderBy(r => r.Date)
                .ThenBy(r => r.Mileage)
                .ToList();
        }

        // Latest to earliest (used for displaying records top-to-bottom)
        public List<FuelRecord> GetRecordsForCarLatestFirst(int carId)
        {
            return GetAllFullRecords()
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Mileage)
                .ToList();
        }

        public bool DeleteRecordAt(int carId, int index)
        {
            if (!File.Exists(_fuelFilePath)) return false;

            List<string> rawLines = File.ReadAllLines(_fuelFilePath).ToList();

            if (rawLines.Count <= 1) return false;

            var carEntries = rawLines
                .Select((line, rawIdx) => new { Line = line.Trim(), RawIndex = rawIdx })
                .Where(x => x.RawIndex > 0 && !string.IsNullOrWhiteSpace(x.Line))
                .Select(x => new
                {
                    x.RawIndex,
                    Parts = x.Line.Split(',')
                })
                .Where(x =>
                    x.Parts.Length == 5 &&
                    int.TryParse(x.Parts[0], out int cId) && cId == carId &&
                    DateOnly.TryParseExact(x.Parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) &&
                    int.TryParse(x.Parts[2], out _) &&
                    decimal.TryParse(x.Parts[3], NumberStyles.Number, CultureInfo.InvariantCulture, out _) &&
                    decimal.TryParse(x.Parts[4], NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                .Select(x => new
                {
                    x.RawIndex,
                    Record = new FuelRecord(
                        int.Parse(x.Parts[0]),
                        DateOnly.ParseExact(x.Parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None),
                        int.Parse(x.Parts[2]),
                        decimal.Parse(x.Parts[3], NumberStyles.Number, CultureInfo.InvariantCulture),
                        decimal.Parse(x.Parts[4], NumberStyles.Number, CultureInfo.InvariantCulture))
                })
                .OrderByDescending(x => x.Record.Date)
                .ThenByDescending(x => x.Record.Mileage)
                .ToList();

            if (index < 0 || index >= carEntries.Count) return false;

            int rawLineIndexToDelete = carEntries[index].RawIndex;

            rawLines.RemoveAt(rawLineIndexToDelete);
            File.WriteAllLines(_fuelFilePath, rawLines);

            int afterCount = File.ReadAllLines(_fuelFilePath).Length;

            return true;
        }
    }
}