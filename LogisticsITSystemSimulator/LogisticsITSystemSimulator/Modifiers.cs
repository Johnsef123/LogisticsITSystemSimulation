using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntitiesNamespace;

namespace ModifieableVariables
{
    //from here we can change the variables of the company to run a different simulation
    class Variables
    {
        //the simulation's duration hours * days * months
        public static int duration = 24*30*6;
        //personnel
        public const int driversCount = 55;
        public const int WarehouseStaffCount = 20;
        public const int AdminStaffCount = 5;

        //salaries
        public const int driverSalary = 1300;
        public const int warehouseStaffSalary = 1000;
        public const int AdminSalary = 1500;

        //truck cost per 100km
        public const int truckCostPer100KM = 50;
        

        //Cities in the simulation
        public static string[] citiesArray = {"Ioannina", "Kastoria", "Thessaloniki", "Kavala", "Larisa",
                                                "Kozani", "Veria", "Serres", "Xanthi", "Volos",
                                                "Florina", "Kilkis", "Drama", "Alexandroupoli", "Thiva",
                                                "Athens", "Agrinio", "Halkida", "Lamia", "Trikala"
                       };

        //Truck per city
        public static int thessSmallTruck = 9, thessMediumTruck = 8, thessLargeTruck = 4;
        public static int athenSmallTruck = 5, athenMediumTruck = 4, athenLargeTruck = 2;
        public static int kozaniSmallTruck = 5, kozaniMediumTruck = 4, kozaniLargeTruck = 2;
        public static int volosSmallTruck = 3, volosMediumTruck = 2, volosLargeTruck = 1;
        public static int larisaSmallTruck = 3, larisaMediumTruck = 2, larisaLargeTruck = 1;

        //how many trucks the company owns
        public static int truckCount = thessSmallTruck + thessMediumTruck + thessLargeTruck +
                                        athenSmallTruck + athenMediumTruck + athenLargeTruck +
                                        kozaniSmallTruck + kozaniMediumTruck + kozaniLargeTruck +
                                        volosSmallTruck + volosMediumTruck + volosLargeTruck +
                                        larisaSmallTruck + larisaMediumTruck + larisaLargeTruck;

        //tha capacity of each type of truck the company owns
        public static int smallTruckCapacity = 10, mediumTruckCapacity = 23, largeTruckCapacity = 45;

    }
}
