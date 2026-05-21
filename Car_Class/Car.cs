class Car
{

    private int idNumber;
    private string make;
    private string model;
    private string color;
    private double value;

    public int getIdNumber() { return idNumber; }   //returns the Car ID number
    public void setIdNumber(int id) { idNumber = id; }    //modifies the ID number to id
    public string getMake() { return make; }    //returns the make of the Car
    public void setMake(string new_make) { make = new_make; }   //changes the Car make to new_make
    public string getColor() { return color; }   //returns the color of the Car
    public void setColor(string new_color) { color = new_color; }    //changes the Car color to new_color
    public string getModel() { return model; }   //returns the make of the Car.
    public void setModel(string new_model) { model = new_model; }   //changes the Car model to new_model
    public double getValue() { return value; }     //returns the value of the Car
    public void setValue(double new_value) { value = new_value; }   //changes value of the Car to new_value

    public Car() { }

    public Car( int car_number, string car_make, string car_model, string car_color, double car_value )
    {
        this.idNumber = car_number;
        this.make = car_make;
        this.model = car_model;
        this.color = car_color;
        this.value = car_value;
    }
}