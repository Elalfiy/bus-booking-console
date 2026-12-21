
using System;

public enum PassengerType
{
    Regular, VIP


}
public enum SeatStatus
{

    Available, Reserved, Occupied

}

public class Passenger
{
    public string Name;
    public string Member;
    public int Age;
    public PassengerType Type;

    public Passenger(string name, string member, int age, PassengerType type)
    {
        Name = name;
        Member = member;
        Age = age;
        Type = type;
    }
}

public class SeatsManager
{
    private readonly int[] seats;
    private readonly bool[] occupied;

    public SeatsManager(int busType)
    {
        seats = new int[getSeatCount(busType)];
        occupied = new bool[seats.Length];

        foreach (var seat in getOccupiedSeats(busType))
        {
            if (seat > 0 && seat <= seats.Length)
            {
                occupied[seat - 1] = true;
            }
        }
    }

    private int getSeatCount(int busType)
    {
        switch (busType)
        {
            case 1: return 30; // Toyota
            case 2: return 15; // Chevrolet
            default: return 20; // Honda
        }
    }

    private int[] getOccupiedSeats(int busType)
    {
        switch (busType)
        {
            case 1: return new int[] { 5 }; // Toyota occupied
            case 2: return new int[] { 10 }; // Chevrolet occupied
            default: return new int[] { 5 }; // Honda occupied
        }
    }

    public void DisplayAvailableSeats()
    {
        Console.WriteLine("Available seats:");
        for (int i = 0; i < seats.Length; i++)
        {
            if (!occupied[i])
            {
                Console.WriteLine(i + 1);
            }
        }
        Console.WriteLine();
    }

    public bool ReserveSeat(int seat)
    {
        if (seat > 0 && seat <= seats.Length)
        {
            if (!occupied[seat - 1])
            {
                occupied[seat - 1] = true;
                return true;
            }
            else
            {
                Console.WriteLine($"Seat {seat} is occupied.");
            }
        }
        else
        {
            Console.WriteLine($"Seat {seat} does not exist.");
        }
        return false;
    }
}

public class ReservationSystem
{
    public SeatsManager Seats;

    public ReservationSystem(int busType)
    {
        Seats = new SeatsManager(busType);
    }
    public void ReserveSeats(int[] seats)
    {
        Console.WriteLine("Reserving seats...");
        for (int i = 0; i < seats.Length; i++)
        {
            int seat = seats[i];

            if (Seats.ReserveSeat(seat))
            {
                Console.WriteLine($"Seat {seat} reserved successfully.");
            }
        }
        Console.WriteLine();
    }

}

public class Program
{
    public static void Main()
    {
        try
        {
            Console.WriteLine("Enter bus type:");
            Console.WriteLine("1- Toyota / 2- Chevrolet / 3- Honda");
            int busType = int.Parse(Console.ReadLine());



            ReservationSystem reservation = new ReservationSystem(busType);
            reservation.Seats.DisplayAvailableSeats();



            Console.WriteLine("How many seats?");
            int numSeats = int.Parse(Console.ReadLine());


            int[] seats = new int[numSeats];

            Console.WriteLine("Enter seat numbers to book:");
            for (int i = 0; i < numSeats; i++)
            {
                int seat = int.Parse(Console.ReadLine());
                seats[i] = seat;
            }


            reservation.ReserveSeats(seats);
            Console.WriteLine("Booking successful!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid number.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}