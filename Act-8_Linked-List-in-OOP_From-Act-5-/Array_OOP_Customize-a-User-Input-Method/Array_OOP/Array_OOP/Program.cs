using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// ============================================================================
// AUTHOR: Christopher Richard S. Lua
// ACTIVITY 8: Convert to OOP with Linked List Operations
// ============================================================================
namespace Array_OOP
{
    class Program
        {
            static void Main(string[] args)
            {
                // Initialize empty linked list
                CountryLinkedList linkedList = new CountryLinkedList();

                // ================================================
                // MENU PART - Linked List Operations (DIRECT ACCESS)
                // ================================================
                bool continueOperations = true;

                while (continueOperations)
                {
                    Console.Clear();
                    Console.WriteLine("=========================================");
                    Console.WriteLine("        LINKED LIST OPERATIONS MENU      ");
                    Console.WriteLine("=========================================");
                    Console.WriteLine("1. Insert new country");
                    Console.WriteLine("2. Remove a country");
                    Console.WriteLine("3. Display all countries");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("=========================================");
                    Console.Write("Enter choice: ");

                    string menuChoice = Console.ReadLine();

                    switch (menuChoice)
                    {
                        case "1":
                            // INSERT COUNTRY
                            Console.Clear();
                            Console.WriteLine("--- INSERT NEW COUNTRY ---\n");

                            Console.Write("Enter Country Name: ");
                            string newName = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(newName))
                            {
                                Console.WriteLine("\n❌ Country name cannot be empty!");
                                Console.WriteLine("\nPress any key to continue...");
                                Console.ReadKey();
                                break;
                            }

                            Console.Write("Enter City Name: ");
                            string newCity = Console.ReadLine();

                            Console.Write("Enter Currency: ");
                            string newCurrency = Console.ReadLine();

                            Console.Write("Enter Population: ");
                            string newPopulation = Console.ReadLine();

                            if (!long.TryParse(newPopulation, out _))
                            {
                                Console.WriteLine("\n❌ Population must be a number!");
                                Console.WriteLine("\nPress any key to continue...");
                                Console.ReadKey();
                                break;
                            }

                            try
                            {
                                Size newCountry = new Size(newName, newCity, newCurrency, newPopulation);
                                linkedList.Insert(newCountry);
                                Console.WriteLine("\n✅ Country inserted successfully!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"\n❌ Error: {ex.Message}");
                            }

                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;

                        case "2":
                            // REMOVE COUNTRY
                            Console.Clear();
                            Console.WriteLine("--- REMOVE COUNTRY ---\n");

                        if (linkedList.Count == 0)  // Use Count instead of IsEmpty()
                        {
                            Console.WriteLine("📭 Linked List is empty! Nothing to remove.");
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;
                        }

                        Console.Write("Enter Country Name to remove: ");
                        string countryToRemove = Console.ReadLine();

                        bool removed = linkedList.Remove(countryToRemove);

                        if (removed)
                            Console.WriteLine($"\n✅ {countryToRemove} removed successfully!");
                        else
                            Console.WriteLine($"\n❌ Country '{countryToRemove}' not found!");

                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        break;

                    case "3":
                            // DISPLAY ALL COUNTRIES
                            Console.Clear();
                            Console.WriteLine("--- ALL COUNTRIES IN LINKED LIST ---\n");
                            linkedList.Display();

                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;

                        case "4":
                            // EXIT
                            continueOperations = false;
                            Console.Clear();
                            Console.WriteLine("Exiting application...");
                            Console.WriteLine("\nThank you for using the Country Information System!");
                            Console.WriteLine("\nPress any key to exit.");
                            Console.ReadKey();
                            break;

                        default:
                            Console.WriteLine("\n❌ INVALID CHOICE! Please enter 1, 2, 3, or 4.");
                            Console.WriteLine("Press any key to try again...");
                            Console.ReadKey();
                            break;
                    }
                }
            }
    }
}

