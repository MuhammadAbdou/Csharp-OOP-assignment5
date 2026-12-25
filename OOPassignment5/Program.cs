using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Csharp
{
    /*
    =====================  PART 01 : THEORETICAL ANSWERS  =====================

    Q1 Object Copying
    a) The variable receives a copy of the REFERENCE (the address of the object), so both variables
       point to the same object in memory.
    b) No. Assigning does not create a new object. There is still ONE object, with two references.
       A change made through one variable is seen through the other one.
    c) Copying an object creates a NEW, independent object in memory with the same data.
       Copying a reference only creates another name (variable) for the SAME object.

    Q2 Shallow Copy vs Deep Copy
    a) A shallow copy creates a new object and copies the values of all fields one by one
       (in C#: MemberwiseClone()).
    b) A deep copy creates a new object AND new copies of the objects it refers to.
    c) In a shallow copy only the reference is copied, so the original and the copy share the same
       referenced object.
    d) In a deep copy, the reference-type members are copied into NEW objects, so the copy has its own
       independent objects.
    e) Example: a shipment that has a DeliveryAddress. If we copy the shipment to send it to a different
       address, a deep copy makes sure that changing the address of the copy does not change the
       address of the original shipment.

    Q3 Static Members
    a) A static field belongs to the TYPE, not to an object: there is only one copy shared by all objects.
       An instance field belongs to one object, and each object has its own copy.
    b) A static method belongs to the type and is called with the class name. It cannot directly access
       instance members (it has no "this"); it can use them only through an object reference.
    c) A static constructor initializes static data. It has no access modifier and no parameters, it runs
       automatically only once, before the first object is created or the first static member is used,
       and it can not be called manually.
    d) A static class contains only static members, it is sealed (cannot be inherited), and you can NOT
       create an object from it.

    Q4 Extension Methods
    a) An extension method adds a new method to an existing type without changing its source code
       or inheriting from it.
    b) The keyword "this" before the first parameter (the type being extended).
    c) In a static class (non-generic and not nested), as a static method.
    d) No. It can only use the accessible (public/internal) members of the type, not the private ones.

    Q5 Partial Classes and Partial Methods
    a) A partial class is a class split into several parts (usually files) using the "partial" keyword.
       The compiler combines all parts into one class.
    b) To organize big classes, to separate responsibilities (e.g. main members and tracking), to let
       several developers work on the same class, and to keep generated code apart from hand-written code.
    c) A partial method is declared in one part of a partial class (partial void Name();) and may be
       implemented in another part.
    d) If there is no implementation, the compiler removes the declaration and all the calls to it.
       There is no error and no cost at run time.
    ===========================================================================
    */

    // ---------------------------- Interfaces ----------------------------
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    // ---------------------------- DeliveryAddress ----------------------------
    // Now a CLASS (reference type), so that shallow copy and deep copy can be demonstrated.
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // ---------------------------- Driver (Aggregation) ----------------------------
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    // ---------------------------- StandardShipment ----------------------------
    public class StandardShipment : Shipment, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            SetInitialTrackingStatus("In Transit");
        }

        public override decimal EstimatedCost
        {
            get { return BaseCost; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        // 5% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    // ---------------------------- ExpressShipment ----------------------------
    public class ExpressShipment : Shipment, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
            SetInitialTrackingStatus("Out For Delivery");
        }

        // DeliveryFee + (Weight * 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return BaseCost + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        // 8% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    // ---------------------------- InternationalShipment ----------------------------
    public class InternationalShipment : Shipment, IInsurable
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            SetInitialTrackingStatus("Delivered");
        }

        // DeliveryFee + (Weight * 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return BaseCost + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        // 12% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode} -> {DestinationCountry}, Customs Fee = {CustomsFee} EGP");
        }
    }

    // ---------------------------- PriorityInternationalShipment (sealed method) ----------------------------
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                   destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY Customs Report: {TrackingCode} -> {DestinationCountry}, Customs Fee = {CustomsFee} EGP");
        }
    }

    // ---------------------------- CompletedShipment (sealed class) ----------------------------
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            SetInitialTrackingStatus("Delivered");
        }

        public override decimal EstimatedCost
        {
            get { return BaseCost; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // ---------------------------- DeliveryHelper (Assignment 03) ----------------------------
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    // ---------------------------- DeliveryReport (Assignment 04) ----------------------------
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            // "StandardShipment" -> "Standard Shipment"
            string name = Regex.Replace(shipment.GetType().Name, "(?<!^)([A-Z])", " $1");
            string cost = shipment.CalculateInsurance().ToString("F2", CultureInfo.InvariantCulture);
            Console.WriteLine($"{name} Insurance : {cost} EGP");
        }
    }

    // ---------------------------- DeliveryUtilities (static class) ----------------------------
    // A static class: only static members, no objects can be created from it.
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System",
                                            char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }
    }

    // ---------------------------- ShipmentExtensions (extension methods) ----------------------------
    public static class ShipmentExtensions
    {
        // Example: SH001 | Standard | 3 KG | In Transit
        public static string GetSummary(this Shipment shipment)
        {
            // "StandardShipment" -> "Standard"
            string type = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }

    // ---------------------------- DeliveryCenter ----------------------------
    public class DeliveryCenter
    {
        private Shipment?[] _shipments = new Shipment?[20]; // up to 20 shipments

        public string CenterName { get; set; }

        // Aggregation: the Driver exists independently
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // Integer indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                {
                    return null;
                }
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        // Tracking code indexer
        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle($"Delivery Center : {CenterName}");
            Console.WriteLine();
            Console.WriteLine(Driver != null ? $"Driver : {Driver.FullName}" : "Driver : Not assigned");
            Console.WriteLine();

            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null)
                {
                    DeliveryUtilities.PrintSeparator('-');
                    Console.WriteLine();
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }
            DeliveryUtilities.PrintSeparator();
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment? shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }

    // ---------------------------- Main ----------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===== Title + static constructor =====
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            // The first use of Shipment runs its static constructor automatically
            // (it prints "Shipment System Initialized" before this line is printed).
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // ===== Creating shipments (static counter) =====
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Street", 7), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main Street", 22),
                "Germany", 100);
            Console.WriteLine("International Shipment Created");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine();
            // Static method: called with the class name, no Shipment object needed
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // ===== Object copying: reference assignment =====
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1; // copies only the REFERENCE
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}"); // True

            shipment2.Description = "Changed through shipment2";
            Console.WriteLine($"shipment1.Description after changing shipment2 : {shipment1.Description}");
            shipment1.Description = "Laptop"; // restore the original value
            Console.WriteLine();

            // CopyShipment(): a real copy, a different object
            Shipment realCopy = standard.CopyShipment();
            Console.WriteLine($"Same Object (CopyShipment) : {ReferenceEquals(standard, realCopy)}"); // False
            realCopy.Description = "Changed in the copy";
            Console.WriteLine($"Original Description : {standard.Description}"); // Laptop
            Console.WriteLine($"Copy Description     : {realCopy.Description}");
            Console.WriteLine();

            // ===== Shallow copy =====
            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
            Console.WriteLine();

            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(standard, shallow)}"); // False
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallow.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}"); // Giza (shared!)
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}"); // True
            standard.Destination.City = "Cairo"; // restore the original value
            Console.WriteLine();

            // ===== Deep copy =====
            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
            Console.WriteLine();

            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(standard, deep)}"); // False
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deep.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}"); // Cairo
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");     // Giza
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}"); // False
            Console.WriteLine();

            // ===== Extension methods =====
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Shipment[] allShipments = { standard, express, international };
            foreach (Shipment item in allShipments)
            {
                Console.WriteLine(item.GetSummary());
            }
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");      // False
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}"); // True
            Console.WriteLine();

            // ===== Tracking status (partial method is called inside UpdateTrackingStatus) =====
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            // ===== Static utilities =====
            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // ===== Partial method =====
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();
            // OnTrackingStatusChanged is DECLARED in Shipment.Tracking.cs and IMPLEMENTED in Shipment.cs.
            // Both files contain parts of the same Shipment class.
            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}"); // True now
            Console.WriteLine();

            // ===== Assignment 04 features (still working) =====
            DeliveryUtilities.PrintSystemTitle("Assignment 04 Features");
            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine();

            Console.WriteLine("Tracking Status (DeliveryReport)");
            DeliveryReport.PrintShipment(standard);
            DeliveryReport.PrintShipment(express);
            DeliveryReport.PrintShipment(international);
            Console.WriteLine();

            Console.WriteLine("Tracking Status (DeliveryCenter.PrintTrackingStatuses)");
            center.PrintTrackingStatuses();
            Console.WriteLine();

            Console.WriteLine("Insurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            Console.WriteLine();

            Console.WriteLine("ITrackable[] Array");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable trackable in trackables)
            {
                DeliveryReport.PrintShipment(trackable);
            }
            Console.WriteLine();

            Console.WriteLine("IInsurable[] Array");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable insurable in insurables)
            {
                DeliveryReport.PrintInsurance(insurable);
            }
            Console.WriteLine();

            // ===== Assignment 03 features (still working) =====
            DeliveryUtilities.PrintSystemTitle("Assignment 03 Features");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();

            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 4, 70, new DeliveryAddress("Alexandria", "Corniche Street", 3));
            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Documents", 1, 150, new DeliveryAddress("Paris", "Rue de Rivoli", 10),
                "France", 40);
            international.GenerateCustomsReport();
            priority.GenerateCustomsReport();
            Console.WriteLine();

            // 3 original shipments + SH004 + SH005 (copies made with MemberwiseClone are not counted)
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}