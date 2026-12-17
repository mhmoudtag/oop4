using System;
using System.Collections.Generic;
using System.Text;
using System.Net.NetworkInformation;

namespace OOP04
{
    #region Interfaces

    internal interface ITrackable
    {
        string GetTrackingStatus();
    }

    internal interface IInsurable
    {
        decimal CalculateInsurance();
    }

    #endregion

    #region DeliveryAddress

    internal struct DeliveryAddress
    {
        private string _city;
        private string _street;
        private int _buildingnumber;

        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        public string Street
        {
            get { return _street; }
            set { _street = value; }
        }

        public int BuildingNumber
        {
            get { return _buildingnumber; }
            set { _buildingnumber = value; }
        }

        public DeliveryAddress(string city, string street, int buildingnumber)
        {
            _city = city;
            _street = street;
            _buildingnumber = buildingnumber;
        }

        public string GetFullAddress() => $"the complete address: {City} - {Street} - {BuildingNumber}";
    }

    #endregion

    #region Driver

    internal class Driver
    {
        public int _driverid { get; set; }
        public string _fullname { get; set; }
        public int _phonenumber { get; set; }
    }

    #endregion

    #region Shipment

    internal abstract class Shipment
    {
        private string _trackingcode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryfee;
        private DeliveryAddress _destination;

        public decimal _estimatedcost;

        public string TrackingCode
        {
            get { return _trackingcode; }
            set
            {
                bool IsNullOrNot;
                do
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Invalid TrackingCode");
                        IsNullOrNot = false;
                    }
                    _trackingcode = value;
                    IsNullOrNot = true;

                } while (!IsNullOrNot);
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                bool IsNullOrNot;
                do
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Invalid Description");
                        IsNullOrNot = false;
                    }
                    _description = value;
                    IsNullOrNot = true;

                } while (!IsNullOrNot);
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                bool IsGreaterOrNot;
                do
                {
                    if (value < 0)
                    {
                        Console.WriteLine("Invalid Weight");
                        IsGreaterOrNot = false;
                    }
                    _weight = value;
                    IsGreaterOrNot = true;

                } while (!IsGreaterOrNot);
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryfee; }
            private set
            {
                bool IsGreaterOrNot;
                do
                {
                    if (value < 0)
                    {
                        Console.WriteLine("Invalid DeliveryFee");
                        IsGreaterOrNot = false;
                    }
                    _deliveryfee = value;
                    IsGreaterOrNot = true;

                } while (!IsGreaterOrNot);
            }
        }

        // Abstract Property
        public abstract decimal EstimatedCost { get; set; }

        // Abstract Method
        public abstract void PrintShipment();
    }

    #endregion

    #region StandardShipment

    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public override decimal EstimatedCost
        {
            get { return _estimatedcost; }
            set { _estimatedcost = value; }
        }

        public decimal CalculateInsurance()
        {
            Console.Write("Standard Shipment Insurance : ");
            return EstimatedCost * 0.05M;
        }

        public string GetTrackingStatus()
        {
            return "Shipment SH001 is Ready.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Standard Shipment\r\n \r\nTracking Code : {TrackingCode}\r\nDescription   : {Description}\r\nEstimated Cost: {EstimatedCost} EGP\r\n");
        }
    }

    #endregion

    #region ExpressShipment

    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extrafee;

        public decimal ExtraFee
        {
            get { return _extrafee; }
            set
            {
                bool IsGreaterOrNot;
                do
                {
                    if (value < 0)
                    {
                        Console.WriteLine("Invalid ExtraFee");
                        IsGreaterOrNot = false;
                    }
                    _extrafee = value;
                    IsGreaterOrNot = true;

                } while (!IsGreaterOrNot);
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            set { ExtraFee = value; }
        }

        public decimal CalculateInsurance()
        {
            Console.Write("Express Shipment Insurance : ");
            return EstimatedCost * 0.08M;
        }

        public string GetTrackingStatus()
        {
            return "Shipment SH002 is Out for Delivery.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Express Shipment\r\n \r\nTracking Code : {TrackingCode}\r\nExtra Fee     : {ExtraFee} EGP\r\nEstimated Cost: {EstimatedCost} EGP\r\n");
        }
    }

    #endregion

    #region InternationalShipment

    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationcountry;
        private decimal _customsfee;

        public string DestinationCountry
        {
            get { return _destinationcountry; }
            set
            {
                bool IsNullOrNot;
                do
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Invalid DestinationCountry");
                        IsNullOrNot = false;
                    }
                    _destinationcountry = value;
                    IsNullOrNot = true;

                } while (!IsNullOrNot);
            }
        }

        public decimal CustomsFee
        {
            get { return _customsfee; }
            set
            {
                bool IsGreaterOrNot;
                do
                {
                    if (value < 0)
                    {
                        Console.WriteLine("Invalid Weight");
                        IsGreaterOrNot = false;
                    }
                    _customsfee = value;
                    IsGreaterOrNot = true;

                } while (!IsGreaterOrNot);
            }
        }

        public override decimal EstimatedCost
        {
            get => DeliveryFee + (Weight * 5) + CustomsFee;
            set => CustomsFee = value;
        }

        public decimal CalculateInsurance()
        {
            Console.Write($"International Shipment Insurance : ");
            return EstimatedCost * 0.12M;
        }

        public string GetTrackingStatus()
        {
            return "Shipment SH003 has been Delivered.";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"International Shipment\r\n \r\nTracking Code        : {TrackingCode}\r\nDestination Country  : {DestinationCountry}\r\nEstimated Cost       : {EstimatedCost} EGP\r\n");
        }
    }

    #endregion

    #region DeliveryReport

    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance}");
        }
    }

    #endregion

    #region DeliveryCenter

    internal class DeliveryCenter : ITrackable
    {
        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        private Shipment[] shipments = new Shipment[20];

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }

        private List<ITrackable> items = new List<ITrackable>();

        public void Add_Shipment(ITrackable shipment)
        {
            items.Add(shipment);
        }

        public string GetTrackingStatus()
        {
            string status = "";

            foreach (ITrackable t in items)
            {
                status += t.GetTrackingStatus() + "\n";
            }

            return status;
        }

        public decimal PrintInsurance()
        {
            decimal total = 0;

            foreach (IInsurable i in items)
            {
                total += i.CalculateInsurance();
            }

            return total;
        }
    }

    #endregion

    #region Program

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            #region Q1 Abstraction

            #region a) What is Abstraction in Object-Oriented Programming?

            /*
             * The abstract is a class that contains methods without a body 
             * that can be implemented in the class from which it is inherited, 
             * and an abstract class allows inheritance 
             * and does not create objects from it.
             */

            #endregion

            #region b) Why is abstraction considered one of the four pillars of OOP?

            // hiding the implementation details and showing only the essential of the objects

            #endregion

            #endregion

            #region Q2 Abstract Classes vs. Interfaces

            #region a) What is the difference between an Abstract Class and an Interface?

            /*
             * Abstract Class => has fields and  constructors, inherited only once
             * Interface      => does not have fields and  constructors, multiple interface
             */

            #endregion

            #region b) When would you choose an Interface instead of an Abstract Class?

            // If there is more than one inherited condition

            #endregion

            #region c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            // 1) No 
            // 2) Yes

            #endregion

            #endregion

            #endregion

            #region Part 02 — Practical

            /*
            ☐  a. Create one StandardShipment.
            ☐  b. Create one ExpressShipment.
            ☐  c. Create one InternationalShipment.
            ☐  d. Add all shipments to the DeliveryCenter.
            ☐  e. Print all shipment details.
            ☐  f. Print the tracking status of every shipment.
            ☐  g. Print the insurance cost of every shipment.
            ☐  h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
            ☐  i. Store the shipment objects in an IInsurable[] array and print their insurance values.
            */

            StandardShipment ss = new StandardShipment();
            ss.TrackingCode = "SH001";
            ss.Description = "Laptop";
            ss.EstimatedCost = 95;

            //===========================================

            ExpressShipment es = new ExpressShipment();
            es.TrackingCode = "SH002";
            es.ExtraFee = 30;
            es.EstimatedCost = 100;

            //===========================================

            InternationalShipment ism = new InternationalShipment();
            ism.TrackingCode = "SH003";
            ism.DestinationCountry = "Germany";
            ism.EstimatedCost = 260;

            //===========================================

            DeliveryCenter dc = new DeliveryCenter();
            dc.Add_Shipment(ss);
            dc.Add_Shipment(es);
            dc.Add_Shipment(ism);

            //===========================================

            Console.Clear();

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");

            ss.PrintShipment();

            Console.WriteLine("------------------------------------------\r\n");

            es.PrintShipment();

            Console.WriteLine("------------------------------------------\r\n");

            ism.PrintShipment();

            Console.WriteLine("==========================================\r\n");

            //===========================================

            Console.WriteLine("Tracking Status\r\n");

            ITrackable[] trackableShipments =
            {
                ss,
                es,
                ism
            };

            foreach (ITrackable t in trackableShipments)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }

            Console.WriteLine("==========================================\r\n");

            Console.WriteLine("Insurance\r\n");

            IInsurable[] insurableShipments =
            {
                ss,
                es,
                ism
            };

            foreach (IInsurable i in insurableShipments)
            {
                Console.WriteLine(i.CalculateInsurance() + " EGP");
            }

            Console.WriteLine("==========================================\r\n");

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }

    #endregion
}
