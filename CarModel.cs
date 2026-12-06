namespace CarFuel
{
    public class CarModel //class representing a car with an ID and a name
    {
        public int Id { get; set; } //property to hold the unique identifier for the car
        public string Name { get; set; } //property to hold the name of the car

        public CarModel(int id, string name) //constructor to initialize a new instance of the CarModel class with the specified ID and name
        {
            Id = id; //sets the Id property to the provided id value
            Name = name; //sets the Name property to the provided name value
        }

        public string ToCsvLine() //method to convert the car model to a CSV line format for storage in a file
        {
            return $"{Id},{Name}"; //returns a string in CSV format containing the car's ID and name, separated by a comma
        }
    }
}