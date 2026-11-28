using System;
using System.Collections.Generic;
using ConsoleApp1.Exceptions;
using ConsoleApp1.Services;

  namespace ConsoleApp1  
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			var logger = new FileLogger("events-log.txt");
			var eventManager = new EventManager(logger);

			bool isRunning = true;

			while (isRunning)
			{
				Console.WriteLine("\n--- Universitet Tədbirlərinin İdarə Edilməsi ---");
				Console.WriteLine("1. Yeni tədbir əlavə et");
				Console.WriteLine("2. Bütün tədbirləri göstər");
				Console.WriteLine("3. ID-yə görə tədbir tap");
				Console.WriteLine("0. Çıxış");
				Console.Write("Seçiminiz: ");

				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1":
						HandleAddEvent(eventManager, logger);
						break;
					case "2":
						HandleListEvents(eventManager);
						break;
					case "3":
						HandleFindEvent(eventManager, logger);
						break;
					case "0":
						isRunning = false;
						break;
					default:
						Console.WriteLine("Yanlış seçim! Yenidən cəhd edin.");
						break;
				}
			}
		}

		static void HandleAddEvent(EventManager manager, FileLogger logger)
		{
			try
			{
				Console.Write("Tədbirin adı: ");
				string name = Console.ReadLine();

				Console.Write("Tədbirin tarixi (Məs: 2026-12-15 14:00): ");
				if (!DateTime.TryParse(Console.ReadLine(), out DateTime eventDate))
				{
					throw new InvalidEventException("Tarix formatı düzgün daxil edilməyib.");
				}

				Console.Write("Maksimum iştirakçı sayı: ");
				if (!int.TryParse(Console.ReadLine(), out int maxParticipants))
				{
					throw new InvalidEventException("İştirakçı sayı tam rəqəm olmalıdır.");
				}

				manager.AddEvent(name, eventDate, maxParticipants);
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("Tədbir uğurla əlavə edildi!");
			}
			catch (InvalidEventException ex)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine($"Validasiya xətası: {ex.Message}");
				logger.Log("Add Event", "Error", ex.Message);
			}
			catch (Exception ex)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine($"Gözlənilməz xəta: {ex.Message}");
				logger.Log("Add Event", "Error", ex.Message);
			}
			finally
			{
				Console.ResetColor();
				Console.WriteLine("Əlavə etmə əməliyyatı tamamlandı.");
			}
		}

		static void HandleListEvents(EventManager manager)
		{
			var events = manager.GetAllEvents();
			if (events.Count == 0)
			{
				Console.WriteLine("Hal-hazırda qeydiyyatda tədbir yoxdur.");
				return;
			}

			Console.WriteLine("\n--- Tədbirlər Siyahısı ---");
			foreach (var ev in events)
			{
				Console.WriteLine(ev);
			}
		}

		static void HandleFindEvent(EventManager manager, FileLogger logger)
		{
			try
			{
				Console.Write("Axtarılan tədbirin ID-si: ");
				string input = Console.ReadLine();

				// ID əvəzinə hərf daxil edildikdə FormatException atacaq
				int id = int.Parse(input);

				var ev = manager.GetEventById(id);
				Console.ForegroundColor = ConsoleColor.Cyan;
				Console.WriteLine($"Tapılan tədbir: {ev}");
			}
			catch (FormatException)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Xəta: ID yalnız rəqəmlərdən ibarət olmalıdır!");
				logger.Log("Find Event", "Error", "Invalid ID format");
			}
			catch (KeyNotFoundException ex)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine($"Xəta: {ex.Message}");
				logger.Log("Find Event", "Error", ex.Message);
			}
			finally
			{
				Console.ResetColor();
				Console.WriteLine("Axtarış əməliyyatı tamamlandı.");
			}
		}
	}
}