namespace ParkingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ParkingSystem pSys = new ParkingSystem(1, 1, 0);
            
            
            bool[] results = [pSys.addCar(1), pSys.addCar(2), pSys.addCar(3), pSys.addCar(1)];
            
            Console.Write("[{0}]",string.Join(", ", results));
            
        }
    }
}
