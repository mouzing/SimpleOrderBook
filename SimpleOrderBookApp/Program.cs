// See https://aka.ms/new-console-template for more information

using SimpleOrderBookApp.Classes;

Console.WriteLine("Starting simulation");

var simulation = new Simulation(tickDuration:10);

simulation.Start();

Console.WriteLine("Simulation started");
Console.ReadLine();