using System;

namespace Csharp
{
    // ---------------------------------------------------------------------------------
    // Shipment.cs : main shipment members, constructors, cost, printing and copying.
    // The tracking members are in Shipment.Tracking.cs (same partial class).
    // ---------------------------------------------------------------------------------
    public abstract partial class Shipment
    {
        // ---------- Static field: shared by ALL shipment objects ----------
        // Counts the shipments created through a constructor.
        // (Copies made with MemberwiseClone do not run a constructor, so they are not counted.)
        private static int TotalShipmentsCreated;

        // ---------- Static constructor ----------
        // No access modifier, no parameters. It runs automatically, only once, before the class is
        // used for the first time (first object created or first static member accessed).
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        // Composition: the shipment owns its address object
        public DeliveryAddress Destination { get; set; }

        // ABSTRACT members: every shipment type must implement them
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        // Constructor 1: default values (chains to constructor 2)
        protected Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Constructor 2: all values
        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress("Unknown", "Unknown", 0);

            TotalShipmentsCreated++; // every created shipment increments the shared counter
        }

        // ---------- Static method ----------
        // Called with the class name: Shipment.GetTotalShipmentsCreated()
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Method overloading 1: updates the weight
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // Method overloading 2: updates the weight after adding the extra packing weight
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight >= 0)
            {
                Weight = newWeight + packingWeight;
            }
        }

        // Shared calculation that the child classes can reuse: DeliveryFee + (Weight * 5)
        protected decimal BaseCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // The common fields, reused by the PrintShipment() implementations
        protected void PrintBasicInfo()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        }

        // ---------- Object copying ----------

        // A real, independent copy of the current shipment
        // (it is a deep copy, so changing the copy never affects the original).
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        // SHALLOW copy: a new Shipment object, but the DeliveryAddress object is SHARED.
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // DEEP copy: a new Shipment object AND a new DeliveryAddress object.
        // MemberwiseClone keeps the real type (Standard/Express/...) and copies all the fields,
        // then the reference-type member (the address) is replaced with its own new object.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(
                Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        // ---------- Partial method IMPLEMENTATION ----------
        // It is declared in Shipment.Tracking.cs and implemented here: same class, different files.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}