using System;
using System.Globalization;

namespace CarFuel
{
    public class FuelRecord
    {
        public int CarId { get; set; } //represents the ID of the car associated with this fuel record
        public DateOnly Date { get; set; } //represents the date of the fuel record
        public int Mileage { get; set; } //represents the mileage of the car at the time of refueling
        public decimal FuelVolume { get; set; } //represents the volume of fuel added
        public decimal AmountPaid { get; set; } //represents the amount paid for the fuel

        public FuelRecord(int carId, DateOnly date, int mileage, decimal fuelVolume, decimal amountPaid) //constructor to initialize a new FuelRecord object with the provided values
        {
            CarId = carId;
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
            return $"{CarId},{Date:yyyy-MM-dd},{Mileage},{FuelVolume.ToString("F3", CultureInfo.InvariantCulture)},{AmountPaid.ToString("F2", CultureInfo.InvariantCulture)}";
        }

        public string ToTableRow(int recordNumber, FuelRecord? previousRecord) //formats the FuelRecord object into a string that represents a row in a table
        {
            decimal price = GetPricePerLiter();  //calculates the price per liter based on the amount paid and fuel volume
            int? traveled = GetTraveled(previousRecord); //calculates the distance traveled since the last record, if a previous record is provided
            decimal? mpg = GetConsMpg(previousRecord); //calculates the fuel economy in miles per gallon based on the traveled distance and fuel volume, if a previous record is provided

            string dateStr = Date.ToString("yyyy-MM-dd"); //formats the date as a string in the "yyyy-MM-dd" format
            string mileageStr = $"{Mileage.ToString("N0", CultureInfo.InvariantCulture)} mi"; //formats the mileage as a string with no decimal places and appends " mi"
            string fuelStr = $"{FuelVolume.ToString("F3", CultureInfo.InvariantCulture)} L"; //formats the fuel volume as a string with 3 decimal places and appends " L"
            string paidStr = $"{AmountPaid.ToString("F2", CultureInfo.InvariantCulture)} GEL"; //formats the amount paid as a string with 2 decimal places and appends " GEL"
            string priceStr = $"{price.ToString("F2", CultureInfo.InvariantCulture)}/L"; //formats the price per liter as a string with 2 decimal places and appends "/L"
            string traveledStr = traveled.HasValue ? $"{traveled.Value.ToString("N0", CultureInfo.InvariantCulture)} mi" : "N/A"; //if traveled distance is available, formats it as a string with no decimal places and appends " mi", otherwise displays "N/A"
            string mpgStr = mpg.HasValue ? $"{mpg.Value.ToString("F1", CultureInfo.InvariantCulture)}" : "N/A"; //if MPG is available, formats it as a string with 1 decimal place, otherwise displays "N/A"

            return $"│ {recordNumber,-3} │ {dateStr,-10} │ {mileageStr,-11} │ {fuelStr,-9} │ {paidStr,-10} │ {priceStr,-9} │ {traveledStr,-10} │ {mpgStr,-8} │";
        }

        //formats the provided values into a string that represents a row in a preview table, handling null values and calculating derived metrics like price per liter, traveled distance, and MPG based on the previous record
        public static string ToPreviewTableRow(int recordNumber, DateOnly? date, int? mileage, decimal? fuel, decimal? paid, FuelRecord? previousRecord) 
        {
            string dateStr = date.HasValue ? date.Value.ToString("yyyy-MM-dd") : "..."; //if date is null, display "..."
            string mileageStr = mileage.HasValue ? $"{mileage.Value.ToString("N0", CultureInfo.InvariantCulture)} mi" : "..."; //if mileage is null, display "..."
            string fuelStr = fuel.HasValue ? $"{fuel.Value.ToString("F3", CultureInfo.InvariantCulture)} L" : "..."; //if fuel is null, display "..."
            string paidStr = paid.HasValue ? $"{paid.Value.ToString("F2", CultureInfo.InvariantCulture)} GEL" : "..."; //if paid is null, display "..."

            string priceStr = "..."; //if price cannot be calculated, display "..."
            string traveledStr = "..."; //if traveled distance cannot be calculated, display "..."
            string mpgStr = "..."; //if MPG cannot be calculated, display "..."

            if (fuel.HasValue && paid.HasValue && fuel.Value > 0m) //if both fuel and paid are provided and fuel is greater than 0, calculate price per liter
            {
                decimal price = Math.Round(paid.Value / fuel.Value, 2, MidpointRounding.AwayFromZero); //rounds the price per liter to 2 decimal places
                priceStr = $"{price.ToString("F2", CultureInfo.InvariantCulture)}/L"; //formats the price per liter as a string with 2 decimal places and appends "/L"
            }

            if (mileage.HasValue && previousRecord != null) //if mileage is provided and there is a previous record, calculate traveled distance and MPG
            {
                int traveled = mileage.Value - previousRecord.Mileage; //calculates the distance traveled since the last record
                traveledStr = traveled > 0 ? $"{traveled.ToString("N0", CultureInfo.InvariantCulture)} mi" : "N/A"; //if traveled distance is greater than 0, formats it as a string with no decimal places, otherwise displays "N/A"

                if (fuel.HasValue && fuel.Value > 0m && traveled > 0) //if fuel is provided and greater than 0, and traveled distance is greater than 0, calculate MPG
                {
                    decimal gallons = Math.Round(fuel.Value / 3.78541m, 3, MidpointRounding.AwayFromZero); //converts liters to gallons and rounds to 3 decimal places
                    if (gallons > 0m) //if gallons is greater than 0, calculate MPG
                    {
                        decimal mpg = Math.Round((decimal)traveled / gallons, 1, MidpointRounding.AwayFromZero); //calculates MPG by dividing traveled distance by gallons and rounds to 1 decimal place
                        mpgStr = mpg.ToString("F1", CultureInfo.InvariantCulture); //formats the MPG as a string with 1 decimal place
                    }
                }
            }
            else if (mileage.HasValue && previousRecord == null) //if mileage is provided but there is no previous record, display "N/A" for traveled distance
            {
                traveledStr = "N/A";
            }

            return $"│ {recordNumber,-3} │ {dateStr,-10} │ {mileageStr,-11} │ {fuelStr,-9} │ {paidStr,-10} │ {priceStr,-9} │ {traveledStr,-10} │ {mpgStr,-8} │"; //returns a formatted string representing a row in the preview table with all the calculated and formatted values
        }

        public override string ToString()  //overrides the default ToString method to provide a string representation of the FuelRecord object, calling the overloaded ToString method with null as the previous record
        {
            return ToString(null); //calls the overloaded ToString method with null as the previous record
        }

        public string ToString(FuelRecord? previousRecord) //overloaded ToString method that provides a detailed string representation of the FuelRecord object
        {
            decimal price = GetPricePerLiter(); //calculates the price per liter based on the amount paid and fuel volume
            int? traveled = GetTraveled(previousRecord); //calculates the distance traveled since the last record, if a previous record is provided
            decimal? mpg = GetConsMpg(previousRecord); //calculates the fuel economy in miles per gallon based on the traveled distance and fuel volume, if a previous record is provided

            string traveledStr = traveled.HasValue ? $"{traveled.Value.ToString("N0", CultureInfo.InvariantCulture)} mi" : "N/A (First Entry)"; //if traveled distance is available, formats it as a string with no decimal places, otherwise displays "N/A (First Entry)"
            string mpgStr = mpg.HasValue ? $"{mpg.Value.ToString("F1", CultureInfo.InvariantCulture)} mpg" : "N/A"; //if MPG is available, formats it as a string with 1 decimal place, otherwise displays "N/A"

            //returns a formatted string that includes the date, mileage, fuel volume, amount paid, price per liter, traveled distance, and MPG, each formatted appropriately for display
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