using System;
using System.Reflection.Metadata.Ecma335;
using ModifieableVariables;
using SimulationNamespace;

//contais all the models we will use in the simulation
namespace EntitiesNamespace
{

    public enum StorageType { ShortTerm, LongTerm };
    public enum TruckType { Small, Medium, Large };
    public enum WarehousesEnum { Athens, Thessaloniki, Volos, Kozani, Larisa };
    public enum CustomerType { Consumer, Producer};
    public enum OrderType { Collection, Delivery}

    public class City
    {
        public string Name { get; set; }
        public bool hasWarehouse { get; set; }
        public City(string name)
        {
            //assign the correct hasWarehouse value and also test it by printing it
            Name = name;
            if (Enum.IsDefined(typeof(WarehousesEnum), Name))
            {
                hasWarehouse = true;
                //Console.WriteLine(Name + " has warehouse");
            }
            else
            {
                hasWarehouse = false;
                //Console.WriteLine(Name + " doesnt have warehouse");
            }
        }
    }

    public class Warehouse
    {
        public int id { get; set; }
        public City location { get; set; }
        public int ShortCap { get; set; }
        public int LongCap { get; set; }
        public int ShortUsed { get; set; } = 0;
        public int LongUsed { get; set; } = 0;

        public Warehouse(int id, City location, int shortCap, int longCap)
        {
            this.id = id;
            this.location = location;
            ShortCap = shortCap;
            LongCap = longCap;
        }
        //methods for checking and altering the contents of a warehouse
        public bool hasCapacity(Order o) => o.storagetype == StorageType.ShortTerm ? ShortUsed + o.Volume <= ShortCap : LongUsed + o.Volume <= LongCap;
        public void Store(Order o)
        {
            if (o.storagetype == StorageType.ShortTerm)
            {
                ShortUsed += o.Volume;
            }
            else
            {
                LongUsed += o.Volume;
            }
        }

        public bool hasEnoughProduct(Order o)=> o.storagetype == StorageType.ShortTerm ? ShortUsed>= o.Volume : LongUsed >= o.Volume;
        public void Release(Order o)
        {
            if (o.storagetype == StorageType.ShortTerm)
            {
                ShortUsed -= o.Volume;
            }
            else
            {
                LongUsed -= o.Volume;
            }
        }
    }

    public class Truck
    {
        public int id { get; set; }
        public TruckType trucktype { get; set; }
        public int Capacity { get; set; }
        public City location { get; set; }
        public bool Available { get; set; }
        public int inTransitFor { get; set; }
        public String Base;
        public void setBase() { Base ??= location.Name; }
    }


    public abstract class Customer
    {
        public int id { get; set; }
        public City city { get; set; }
        public CustomerType customerType { get; set; }
        public StorageType storagetype { get; set; }
        public int ordersRemainingThisWeek { get; set; } = 2;
        public abstract Order GenerateOrder(int time,List<Warehouse> warehouses);
    }

    public class Producer : Customer
    {
        public override Order GenerateOrder(int time, List<Warehouse> warehouses)
        {
          //finding the closest warehouse
            int closestDistance = 999999;
            Warehouse closestWarehouse = null;
            Random rand = new Random();

            foreach (Warehouse w in warehouses)
            {
                if (closestDistance >= Simulation.roadGraph.getDistance(w.location, city))
                {
                    closestDistance = Simulation.roadGraph.getDistance(w.location, city);
                    closestWarehouse = w;
                }
            }

            return new Order
            {
                origin = city,
                destination = closestWarehouse.location,
                storagetype = storagetype,
                orderType = OrderType.Collection,
                Volume = rand.Next(5, 45),
                timeOfCreation = time
            };
        }
    }

    public class Consumer : Customer
    {
        public override Order GenerateOrder(int time, List<Warehouse> warehouses)
        {
        
            int closestDistance = 999999;
            Warehouse closestWarehouse = null;
            Random rand = new Random();

            foreach (Warehouse w in warehouses)
            {
                if (closestDistance >= Simulation.roadGraph.getDistance(w.location, city))
                {
                    closestDistance = Simulation.roadGraph.getDistance(w.location, city);
                    closestWarehouse = w;
                }
            }

            return new Order
            {
                origin = closestWarehouse.location,
                destination = city,
                storagetype = storagetype,
                orderType = OrderType.Delivery,
                Volume = rand.Next(5, 45),
                timeOfCreation = time
                
            };
        }
    }

    public class Order
    {
        public City origin { get; set; }
        public City destination { get; set; }
        public StorageType storagetype { get; set; }
        public OrderType orderType { get; set; }
        public int Volume { get; set; }
        public int timeOfCreation { get; set; }
        public bool Assigned = false;
    }

    public class RoadGraph
    {
        
        private static string Normalize(string name)
        {
            return name.Trim().ToUpperInvariant();
        }



        private Dictionary<(string, string), int> distances = new();
        public void AddDistance(City a, City b, int km)
        {
            distances[(Normalize(a.Name),Normalize(b.Name))] = km;
            distances[(Normalize(b.Name),Normalize(a.Name))] = km;
        }
        public int getDistance(City a, City b)
        {
            if (a.Name == b.Name) return 0;
            if (distances.TryGetValue((Normalize(a.Name), Normalize(b.Name)), out int km)) return km;
            else
            {
                Console.WriteLine(a.Name + b.Name + " No distance");
                return 99999;
            }

           return distances[(a.Name, b.Name)];
        }

        /*//a test method to check if all the distances are correct
        public void printDistancesTest()
        {
            foreach(var v in distances)
            {
                Console.WriteLine(v.Key+" "+v.Value);
            }
        }*/
    }

    public class Metrics
    {
        public int MonthlyTrips { get; set; } = 0;
        public int MonthlyVolume { get; set; } = 0;
        public int MonthlyRevenue { get; set; } = 0;
        public int MonthlyCost { get; set; } = 0;
        public int TotalTrips { get; set; } = 0;
        public int TotalVolume { get; set; } = 0;
        public int TotalRevenue { get; set; } = 0;
        public int TotalCost { get; set; } = 0;

        //register a completed trip and add the values in the metrics variables
        public void registerCompletedTrip(int volume, int revenue, int cost)
        {
            MonthlyTrips++;
            MonthlyVolume += volume;
            MonthlyRevenue += revenue;
            MonthlyCost += cost;

            TotalTrips++;
            TotalVolume += volume;
            TotalRevenue += revenue;
            TotalCost += cost;
        }

        public int calculatePaychecks()
        {
            int total = 0;
            total += Variables.driversCount * Variables.driverSalary;
            total += Variables.AdminStaffCount * Variables.AdminSalary;
            total += Variables.WarehouseStaffCount * Variables.warehouseStaffSalary;
            return total;
        }
        public void PrintMontlySummary(int month)
        {
            MonthlyCost += calculatePaychecks();
            TotalCost += calculatePaychecks();
            Console.WriteLine($"--Month {month}, --Trips: {MonthlyTrips}, --Monthly Volume Transported: {MonthlyVolume}, --Monthly Revenue: {MonthlyRevenue}$, --Monthly Cost: {MonthlyCost}$, --Profit: {MonthlyRevenue - MonthlyCost}$\n");
            MonthlyTrips = 0;
            MonthlyVolume = 0;
            MonthlyRevenue = 0;
            MonthlyCost = 0;
        }

        public void PrintFinalSummary()
        {
            Console.WriteLine("\n------------------------------  Final Summary  ------------------------------");
            Console.WriteLine($"--Total Trips: {TotalTrips}, --Total Volume Transported: {TotalVolume}, --Total Revenue: {TotalRevenue}$, --Total Cost: {TotalCost}$, --Total Profit: {TotalRevenue - TotalCost}$");
        }
    
    }
}
