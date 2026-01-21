using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using EntitiesNamespace;
using ModifieableVariables;
namespace SimulationNamespace
{
    public class Simulation
    {
        
        int currentTime;
        public List<City> cities = new();
        public List<Warehouse> warehouses = new();
        public List<Truck> fleet = new();
        public List<Customer> customers = new();
        
        public Metrics metrics = new();
        public List<Order> pendingOrders = new();
        public List<Order> assignedOrders = new();

        Random random = new Random();


        //Initialize method
        public void Initialize()
        {
            
            //Add cities in the cities List
            foreach (string city in Variables.citiesArray) {
                cities.Add(new City(city));
            }
            //add warehouses
            foreach (City city in cities)
            {
                
                if (city.hasWarehouse == true)
                {
                    switch(city.Name){
                        case "Thessaloniki":
                            warehouses.Add(new Warehouse(1,city,1000,8000));break;
                        case "Athens":
                            warehouses.Add(new Warehouse(2, city, 2000, 15000)); break;
                        case "Larisa":
                            warehouses.Add(new Warehouse(3, city, 500, 5000)); break;
                        case "Volos":
                            warehouses.Add(new Warehouse(4, city, 1000, 3000)); break;
                        case "Kozani":
                            warehouses.Add(new Warehouse(5, city, 2000, 8000)); break;
                    }
                }
            }

            //add customers
            int customerID = 1;
            foreach (City city in cities.Where(c => !c.hasWarehouse))
            {
                int quantity = random.Next(1,8);
                for(int i = 0;i<= quantity; i++)
                { 
                    customers.Add(new Producer { id = customerID++, city = city, customerType= CustomerType.Producer ,storagetype = random.Next(2) == 0 ? StorageType.ShortTerm : StorageType.LongTerm }); 
                }
                quantity = random.Next(1,8);
                for(int i = 0;i<=quantity; i++)
                {
                    customers.Add(new Consumer { id = customerID++, city = city, customerType=CustomerType.Consumer, storagetype = random.Next(2) == 0 ? StorageType.ShortTerm : StorageType.LongTerm });
                }
                
            }


            //create trucks and assign them to a base
            int id = 1;
            int smallTruckCount=0, mediumTruckCount=0, LargeTruckCount=0;

            foreach(Warehouse w in warehouses)
            {
                switch (w.location.Name)
                {
                    case "Thessaloniki":
                        smallTruckCount = Variables.thessSmallTruck; mediumTruckCount = Variables.thessMediumTruck; LargeTruckCount= Variables.thessLargeTruck; break;
                    case "Athens":
                        smallTruckCount= Variables.athenSmallTruck; mediumTruckCount= Variables.athenMediumTruck; LargeTruckCount=Variables.athenLargeTruck;break;
                    case "Larisa":
                        smallTruckCount = Variables.larisaSmallTruck; mediumTruckCount = Variables.larisaMediumTruck; LargeTruckCount = Variables.larisaLargeTruck; break;
                    case "Volos":
                        smallTruckCount = Variables.volosSmallTruck; mediumTruckCount = Variables.volosMediumTruck; LargeTruckCount = Variables.volosLargeTruck; break;
                    case "Kozani":
                        smallTruckCount = Variables.kozaniSmallTruck; mediumTruckCount = Variables.kozaniMediumTruck; LargeTruckCount = Variables.kozaniLargeTruck; break;
                }

                for(int i = 0; i < smallTruckCount; i++)
                {
                    fleet.Add(new Truck{id = id++,trucktype = TruckType.Small, Capacity = Variables.smallTruckCapacity, Available = true, location = w.location});
                }
                for(int  j = 0;  j < mediumTruckCount; j++)
                {
                    fleet.Add(new Truck { id = id++, trucktype = TruckType.Medium, Capacity = Variables.mediumTruckCapacity, Available = true, location = w.location });
                }
                for(int k = 0; k < LargeTruckCount; k++)
                {
                    fleet.Add(new Truck(){id = id++, trucktype = TruckType.Large, Capacity = Variables.largeTruckCapacity, Available=true, location = w.location});
                }
            }

            //trucks are set on the target cities with warehouses but we still need to set their main base
            foreach(Truck truck in fleet)
            {
                truck.setBase();
            }
        }

        //Initialize the roadGraph
        public static RoadGraph roadGraph = new RoadGraph();
        StreamReader reader = new StreamReader("C:\\Users\\admin\\Desktop\\Assignment_Software_Development\\LogisticsITSystemSimulator\\LogisticsITSystemSimulator\\Files\\Distances.csv");
        public void roadGraphInit()
        {
            //read the data from the csv file
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();

                var data = line.Split(',');

                string from = data[0].Trim();
                string to = data[1].Trim();
                int distance = int.Parse(data[2].Trim());
                City origin = null;
                City destination = null;

                foreach (City c in cities)
                {
                    if (c.Name == from)
                    {
                        origin = c;
                    }
                    if (c.Name == to)
                    {
                        destination = c;
                    }
                }

                roadGraph.AddDistance(origin, destination, distance);

            }

            /*//test if every city-pair has a distance
            foreach (var c1 in cities)
                foreach (var c2 in cities)
                    if (c1 != c2)
                        Console.WriteLine(c1.Name+" "+c2.Name+" "+roadGraph.getDistance(c1, c2)); 
            
            //test the hasCapacity and hasEnoughProduct methods
            Order order = new Order { Volume=40};
            foreach (Warehouse w in warehouses)
            {
                Console.WriteLine(w.hasCapacity(order) + " "+ w.hasEnoughProduct(order));
            }*/

        }


        public void Run(int Duration)
        {
            Random random = new Random();
            int hoursPerMonth = 720;
            int hoursPerWeekRemaining = 168;
            int month = 1;
            int ordersPerWeekRemaining = -1;
            double probabilityOfNewOrder = ordersPerWeekRemaining / hoursPerWeekRemaining;
            

            for (currentTime = 1; currentTime <= Duration; currentTime++)
            {
                foreach (var c in customers)
                {
                    if (random.NextDouble() < ((double)c.ordersRemainingThisWeek / hoursPerWeekRemaining))
                    {
                        pendingOrders.Add(c.GenerateOrder(currentTime, warehouses));
                        c.ordersRemainingThisWeek--;
                    }
                }
                hoursPerWeekRemaining--;
                if(hoursPerWeekRemaining == 0)
                {
                    hoursPerWeekRemaining = 168;
                    foreach(var c in customers)
                    {
                        c.ordersRemainingThisWeek = 2;
                    }
                }

                AssignOrdersToTrucks();
                //reset availability after they arrive at the destination
                foreach(Truck t in fleet.Where(t=>t.Available==false))
                {
                    t.inTransitFor--;
                    if(t.inTransitFor == 0)
                    {
                        t.Available = true;
                    }
                }
                //print monthly summary each month or every 720 hours
                if(currentTime%hoursPerMonth == 0)
                {
                    metrics.PrintMontlySummary(month);
                    month++;
                }
            }
        }

        /*assign the orders to the trucks by checking which truck is available, has the smallest, capable of carrying the order load,
        capacity and has works in the same warehouse*/
        public void AssignOrdersToTrucks()
        {
           
            foreach (Truck t in fleet.Where(t => t.Available))
            {
                
                foreach(Order o in pendingOrders)
                {
                    Warehouse relatedWarehouse=null;
                    if (o.Volume <= Variables.smallTruckCapacity && t.trucktype == TruckType.Small && (o.destination.Name==t.Base || o.origin.Name==t.Base))
                    {
                        //find the related warehouse
                        if (o.orderType == OrderType.Delivery)
                        {
                            foreach(Warehouse w in warehouses.Where(w => w.location.Name == o.origin.Name))
                            {
                                relatedWarehouse = w;
                            }
                        }
                        else if(o.orderType == OrderType.Collection)
                        {
                            foreach(Warehouse w in warehouses.Where(w => w.location.Name == o.destination.Name))
                            {
                                relatedWarehouse = w;
                            }
                        }
                        //check availability of the warehouse
                        if (o.orderType == OrderType.Delivery && relatedWarehouse.hasEnoughProduct(o))
                        {
                            t.Available = false;
                            t.inTransitFor = (roadGraph.getDistance(o.origin, o.destination) / 100) * 2 + 1;
                            o.Assigned = true;

                            relatedWarehouse.Release(o);
                            metrics.registerCompletedTrip(o.Volume, (t.inTransitFor / 2) * 10*o.Volume,t.inTransitFor* Variables.truckCostPer100KM);

                            assignedOrders.Add(o);
                            pendingOrders.Remove(o);
                            break;
                        }
                        else if (o.orderType == OrderType.Collection && relatedWarehouse.hasCapacity(o))
                        {
                            t.Available = false;
                            t.inTransitFor = (roadGraph.getDistance(o.origin, o.destination) / 100) * 2 + 1;
                            o.Assigned = true;

                            relatedWarehouse.Store(o);
                            metrics.registerCompletedTrip(o.Volume, (t.inTransitFor / 2) * 10 * o.Volume, t.inTransitFor * Variables.truckCostPer100KM);

                            assignedOrders.Add(o);
                            pendingOrders.Remove(o);
                            break;
                        }

                        else continue;
                        
                    }
                    else if(o.Volume<= Variables.mediumTruckCapacity && t.trucktype==TruckType.Medium && ((o.destination.Name == t.Base) || (o.origin.Name == t.Base)))
                    {
                        //find the related warehouse
                        if (o.orderType == OrderType.Delivery)
                        {
                            foreach (Warehouse w in warehouses.Where(w => w.location.Name == o.origin.Name))
                            {
                                relatedWarehouse = w;
                            }
                        }
                        else if (o.orderType == OrderType.Collection)
                        {
                            foreach (Warehouse w in warehouses.Where(w => w.location.Name == o.destination.Name))
                            {
                                relatedWarehouse = w;
                            }
                        }

                        if (o.orderType == OrderType.Delivery && relatedWarehouse.hasEnoughProduct(o))
                        {
                            t.Available = false;
                            t.inTransitFor = (roadGraph.getDistance(o.origin, o.destination) / 100) * 2 + 1;
                            o.Assigned = true;

                            relatedWarehouse.Release(o);
                            metrics.registerCompletedTrip(o.Volume, (t.inTransitFor / 2) * 10 * o.Volume, t.inTransitFor * Variables.truckCostPer100KM);

                            assignedOrders.Add(o);
                            pendingOrders.Remove(o);
                            break;
                        }
                        else if (o.orderType == OrderType.Collection && relatedWarehouse.hasCapacity(o))
                        {
                            t.Available = false;
                            t.inTransitFor = (roadGraph.getDistance(o.origin, o.destination) / 100) * 2 + 1;
                            o.Assigned = true;

                            relatedWarehouse.Store(o);
                            metrics.registerCompletedTrip(o.Volume, (t.inTransitFor / 2) * 10 * o.Volume, t.inTransitFor * Variables.truckCostPer100KM);

                            assignedOrders.Add(o);
                            pendingOrders.Remove(o);
                            break;
                        }

                        else continue;

                    }
                    else if(o.Volume<= Variables.largeTruckCapacity && t.trucktype==TruckType.Large && ((o.destination.Name == t.Base) || (o.origin.Name == t.Base)))
                    {
                        //find the related warehouse
                        if (o.orderType == OrderType.Delivery)
                        {
                            foreach (Warehouse w in warehouses.Where(w => w.location.Name == o.origin.Name))
                            {
                                relatedWarehouse = w;
                            }
                        }
                        else if (o.orderType == OrderType.Collection)
                        {
                            foreach (Warehouse w in warehouses.Where(w => w.location.Name == o.destination.Name))
                            {
                                relatedWarehouse = w;
                            }
                        }

                        if (o.orderType == OrderType.Delivery && relatedWarehouse.hasEnoughProduct(o))
                        {
                            t.Available = false;
                            t.inTransitFor = (roadGraph.getDistance(o.origin, o.destination) / 100) * 2 + 1;
                            o.Assigned = true;

                            relatedWarehouse.Release(o);
                            metrics.registerCompletedTrip(o.Volume, (t.inTransitFor / 2) * 10 * o.Volume, t.inTransitFor * Variables.truckCostPer100KM);

                            assignedOrders.Add(o);
                            pendingOrders.Remove(o);
                            break;
                        }
                        else if (o.orderType == OrderType.Collection && relatedWarehouse.hasCapacity(o))
                        {
                            t.Available = false;
                            t.inTransitFor = (roadGraph.getDistance(o.origin, o.destination) / 100) * 2 + 1;
                            o.Assigned = true;

                            relatedWarehouse.Store(o);
                            metrics.registerCompletedTrip(o.Volume, (t.inTransitFor/2) * 10 * o.Volume, t.inTransitFor * Variables.truckCostPer100KM);

                            assignedOrders.Add(o);
                            pendingOrders.Remove(o);
                            break;
                        }

                        else continue;

                    }
                }
            }
        }

    }

}
