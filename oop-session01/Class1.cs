using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{

    public struct DeliveryAddress //struct del.address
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

        public string GetFullAddress() //return fulladdress
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
    public class Shipment //ckass for shipment
        {
            private string _trackingCode;
            private string _description;
            private double _weight;
            private decimal _deliveryFee;

            //first consttrucot defualt values
            public Shipment(string trackingCode): this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            {

            }
        

            //second constructor all data
            public Shipment(string trackingCode, string description, double weight,
                            decimal deliveryFee, DeliveryAddress destination)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("Tracking code cannot be empty, or whitespace.",nameof(trackingCode));

                _trackingCode = trackingCode;

                // Start with valid defaults, then apply valida values (if its valid)
                _description = "Unknown";
                _weight = 0;
                _deliveryFee = 50;
                Destination = destination;

                Description = description;   // validation keeps previous value if invalid
                Weight = weight;
                DeliveryFee = deliveryFee;   // private setter, allowed inside the class
            }

            //Properties ya rab

            // Read-only from outside
            public string TrackingCode => _trackingCode;

            public string Description
            {
                get => _description;
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                    // invalid value < keep previous valid value
                }
            }

            public double Weight
            {
                get => _weight;
                set
                {
                    if (value > 0)
                        _weight = value;
                    // invalid value < keep previous valid value
                }
            }

            public decimal DeliveryFee
            {
                get => _deliveryFee;
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                    // invalid value < keep previous valid value
                }
            }

            public DeliveryAddress Destination { get; set; }

            // Calculate estimate cost
            public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);

            //methods useless bs mashy

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
    
    }


    public class DeliveryCenter
    {
        private static int Capacity = 10;
        private Shipment[] _shipments = new Shipment[Capacity];

        // Integer indexer
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= Capacity)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= Capacity)
                    return; // setter does nothing
                _shipments[index] = value;
            }
        }

        // String indexer fliterkey
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < Capacity; i++)
                {
                    if (_shipments[i] != null &&
                        string.Equals(_shipments[i].TrackingCode, trackingCode,
                                      StringComparison.OrdinalIgnoreCase))
                        return _shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false; // checks if its full
        }
    }

}
