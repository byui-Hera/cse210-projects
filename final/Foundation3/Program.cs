using System;
using System.Collections.Generic;


namespace EventPlanningApp
{
    public class Address
    {
        private string _street;
        private string _city;
        private string _stateOrprovince;
        private string _postalCode;


        public Address(string street, string city, string stateOrProvince, string postalCode)
        {
            _street = street;
            _city = city;
            _stateOrprovince = stateOrProvince;
            _postalCode = postalCode;
        }


        public string GetFullAddress()
        {
            return $"{_street}, {_city}, {_stateOrprovince}, {_postalCode}";
        }
    }


    public abstract class Event
    {
        private string _title;
        private string _description;
        private string _date;
        private string _time;
        private Address _address;

        protected Event(string title, string description, string date, string time, Address address)
        {
            _title = title;
            _description = description;
            _date = date;
            _time = time;
            _address = address;
        }


        public string Title => _title;
        public string Date => _date;

        public virtual string GetEventType()
        {
            return "Event";
        }


        public string GetStandardDetails()
        {
            return $"Title: {_title}\n" +
                   $"Description: {_description}\n" +
                   $"Date: {_date}\n" +
                   $"Time: {_time}" +
                   $"Address{_address.GetFullAddress()}";
        }


        public virtual string GetFullDetails()
        {
            return $"Event Type: {GetEventType()}\n{GetStandardDetails()}";
        }


        public string GetShortDescription()
        {
            return $"{GetEventType()} - \"{_title}\" on {_date}";
        }
    }


    public class Lecture : Event
    {
        private string _speaker;
        private int _capacity;

        public Lecture(string title, string description, string date, string time, Address address, string speaker, int capacity) : base(title, description, date, time, address)
        {
            _speaker = speaker;
            _capacity = capacity;
        }


        public override string GetEventType() => "Lecture";

        public override string GetFullDetails()
        {
            return $"{base.GetFullDetails()}\n" +
            $"Speaker: {_speaker}\n" +
            $"Capacity: {_capacity}";
        }
    }

    public class Reception : Event
    {
        private string _rsvpEmail;
        public Reception(string title, string description, string date, string time, Address address, string rvspEmail) : base(title, description, date, time, address)
        {
            _rsvpEmail = rvspEmail;
        }

        public override string GetEventType() => "Reception";
        public override string GetFullDetails()
        {
            return $"{base.GetFullDetails()}\n" +
                   $"RSVP Email: {_rsvpEmail}";
        }
    }



    public class OutdoorGathering : Event
    {
        private string _weatherForecast;

        public OutdoorGathering(string title, string description, string date, string time, Address address, string weatherForecast) : base(title, description, date, time, address)
        {
            _weatherForecast = weatherForecast;
        }


        public override string GetEventType() => "Outdoor Gathering";
        public override string GetFullDetails()
        {
            return $"{base.GetFullDetails()}\n" +
                   $"Weather Forecast: {_weatherForecast}";
        }
    }

    class Program
    {
        static void Main()
        {
            List<Event> events = new List<Event>
            {
                new Lecture(
                    "Distributed Systems at Scale",
                    "An engineering deep dive into consensus protocols and fault tolerance.",
                    "14 Jan 2027",
                    "6:00 pm MST",
                    new Address("525 S Center St", "Rexburg", "ID", "83460"),
                    "Dr. Elena Rostova",
                    150
                ),
                new Reception(
                    "Annual Design Gala",
                    "Evening networking and portfolio showcase with light refreshments.",
                    "22 Feb 2027",
                    "7:30 pm MST",
                    new Address("100 W Main St", "Bozeman", "MT", "59715"),
                    "rsvp@designgala.example.com"
                ),
                new OutdoorGathering(
                    "Sunrise Trail & Coffee Meetup",
                    "Casual group walk followed by hot coffee and pastries.",
                    "10 Apr 2027",
                    "7:00 am MST",
                    new Address("450 River Pkwy", "Idaho Falls", "ID", "83402"),
                    "Partly Cloudy, 46F, light breeze"
                )
            };


            foreach (Event ev in events)
            {
                Console.WriteLine("=== SHORT DESCRIPTION ===");
                Console.WriteLine(ev.GetShortDescription());
                Console.WriteLine("\n=== STANDARD DETAILS ===");
                Console.WriteLine(ev.GetStandardDetails());
                Console.WriteLine("\n=== FULL DETAILS ===");
                Console.WriteLine(ev.GetFullDetails());
                Console.WriteLine(new string('-', 25));
            }
        }
    }
}