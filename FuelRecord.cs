using System;
using System.Globalization;

namespace Car
{
    public class FuelRecord
    {
        public DateOnly Date { get; set; } //represents the date of the fuel record
        public int Mileage { get; set; } //represents the mileage of the car at the time of refueling
        public decimal FuelVolume { get; set; } //represents the volume of fuel added
        public decimal AmountPaid { get; set; } //represents the amount paid for the fuel

        public FuelRecord(DateOnly date, int mileage, decimal fuelVolume, decimal amountPaid) //constructor to initialize a new FuelRecord object with the provided values
        {
            Date = date;
            Mileage = mileage;
            FuelVolume = Math.Truncate(fuelVolume * 1000m) / 1000m;
            AmountPaid = Math.Truncate(amountPaid * 100m) / 100m;
        }
        // 1. Price per liter (Paid / Fuel rounded to 2 decimals)
        public decimal GetPricePerLiter()
        {
            if (FuelVolume == 0m) return 0m;
            return Math.Round(AmountPaid / FuelVolume, 2, MidpointRounding.AwayFromZero);
        }

        // 2. Traveled distance relative to the previous record
        public int? GetTraveled(FuelRecord? previousRecord)
        {
            if (previousRecord == null) return null;
            return Mileage - previousRecord.Mileage;
        }

        // 3. Fuel economy in MPG
        public decimal? GetConsMpg(FuelRecord? previousRecord)
        {
            int? distance = GetTraveled(previousRecord);
            if (!distance.HasValue || distance.Value <= 0) return null;

            // Convert liters to gallons (Fuel / 3.78541 rounded to 3 decimals)
            decimal gallons = Math.Round(FuelVolume / 3.78541m, 3, MidpointRounding.AwayFromZero);
            if (gallons == 0m) return null;

            // MPG = Distance / Gallons (rounded to 1 decimal)
            return Math.Round((decimal)distance.Value / gallons, 1, MidpointRounding.AwayFromZero);
        }
        public string ToCsvLine() //method to convert the FuelRecord object into a CSV formatted string for storage in a file
        {
            return $"{Date:yyyy-MM-dd},{Mileage},{FuelVolume.ToString("F3", CultureInfo.InvariantCulture)},{AmountPaid.ToString("F2", CultureInfo.InvariantCulture)}";
        }

        public override string ToString() 
        {
            return ToString(null); //calls the overloaded ToString method with null as the previous record
        }

        public string ToString(FuelRecord? previousRecord)
        {
            decimal price = GetPricePerLiter();
            int? traveled = GetTraveled(previousRecord);
            decimal? mpg = GetConsMpg(previousRecord);

            string traveledStr = traveled.HasValue ? $"{traveled.Value.ToString("N0", CultureInfo.InvariantCulture)} mi" : "N/A (First Entry)";
            string mpgStr = mpg.HasValue ? $"{mpg.Value.ToString("F1", CultureInfo.InvariantCulture)} mpg" : "N/A";

            return $" date: {Date:yyyy-MM-dd};\n" +
                   $" mileage: {Mileage.ToString("N0", CultureInfo.InvariantCulture)} mi;\n" +
                   $" fuel: {FuelVolume.ToString("F3", CultureInfo.InvariantCulture)} lt;\n" +
                   $" paid: {AmountPaid.ToString("F2", CultureInfo.InvariantCulture)} gel;\n" +
                   $" price: {price.ToString("F2", CultureInfo.InvariantCulture)} gel/lt;\n" +
                   $" traveled: {traveledStr};\n" +
                   $" cons. mpg: {mpgStr};\n";
        }
    }
}