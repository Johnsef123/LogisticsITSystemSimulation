using SimulationNamespace;
using EntitiesNamespace;
using System.Runtime.CompilerServices;
using System.Xml;
using ModifieableVariables;

class MainClass
{
    public static void Main(string[] args)
    {
        Console.WriteLine($"{Variables.duration/(24*30)} month simulation run of our company");
        Console.WriteLine($"The company consists of {Variables.driversCount} drivers, {Variables.WarehouseStaffCount} warehouse workers, " +
            $"{Variables.AdminStaffCount} admins  and {Variables.truckCount} trucks\n");

        Simulation simulation = new Simulation();
        Metrics metrics = new Metrics();

        //initialize cities, warehouses, customers and trucks
        simulation.Initialize();

        //initialize the roadGraph
        simulation.roadGraphInit();

        //start the simulation
        simulation.Run(Variables.duration);

        

        Console.WriteLine($"\nTotal customers: {simulation.customers.Count}");
        Console.WriteLine($"Total pending Orders: {simulation.pendingOrders.Count}");

        
        simulation.metrics.PrintFinalSummary();

    }
}
