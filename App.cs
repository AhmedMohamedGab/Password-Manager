using System.Collections.Generic;
using System.Text;

namespace PasswordManager
{
    internal static class App
    {
        private static Dictionary<string, string> _passwords = new();
        public static void Run()
        {
            FetchPasswords();

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("---------------------------");
            Console.WriteLine("Welcome to Password Manager");
            Console.WriteLine("---------------------------");
            Console.ForegroundColor = ConsoleColor.White;

            if (!_passwords.ContainsKey("master key"))
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("\nSet up your Master Key password.");
                Console.ForegroundColor = ConsoleColor.White;
                string password = ReadPassword("master key");
                _passwords["master key"] = password;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Your master key password is set successfuly!");
                Console.ForegroundColor = ConsoleColor.White;
                SavePasswords();
                Menu();
            }
            else
            {
                Console.Write("\nEnter your master key password: ");
                for (int attempts = 3; attempts > 0; attempts--)
                {
                    string inputPassword = ReadCharsHashed();
                    if (inputPassword == _passwords["master key"])
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Access granted!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Menu();
                        return;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        if (attempts > 1)
                            Console.Write($"Incorrect password. You have {attempts - 1} attempts left. Try again: ");
                        else
                        {
                            Console.WriteLine("Incorrect password. No attempts left.");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("\nApplication Exited.");
                        }
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
            }
        }
        private static void Menu()
        {
            bool continueRunning = true;

            while (continueRunning)
            {
                Console.WriteLine("\nPlease select an option:");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("1. List All Passwords");
                Console.WriteLine("2. Add/Change Password");
                Console.WriteLine("3. Get Password");
                Console.WriteLine("4. Delete Password");
                Console.WriteLine("5. Delete All Passwords");
                Console.WriteLine("6. Change master key password");
                Console.WriteLine("7. Exit App");
                Console.ForegroundColor = ConsoleColor.White;

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ListAllPasswords();
                        break;
                    case "2":
                        AddOrChangePassword();
                        break;
                    case "3":
                        GetPassword();
                        break;
                    case "4":
                        DeletePassword();
                        break;
                    case "5":
                        DeleteAllPasswords();
                        break;
                    case "6":
                        ChangeMasterKey();
                        break;
                    case "7":
                        continueRunning = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option.");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                }
            }
            Console.WriteLine("\nThanks for using Password Manager!");
        }
        private static void ListAllPasswords()
        {
            if (_passwords.Count > 1)
            {
                Console.WriteLine("Your passwords:");
                foreach (var website in _passwords)
                {
                    if (website.Key != "master key")
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write($"{website.Key} : ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(website.Value);
                        Console.WriteLine();
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Your saved passwords list is empty.");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        private static void AddOrChangePassword()
        {
            Console.Write("Enter the website name (or type 'exit' to Exit): ");
            string website = Console.ReadLine().ToLower();

            if (website == "exit")
                return;
            else
            {
                string password = ReadPassword(website);

                if (_passwords.ContainsKey(website))
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine($"{website} already exists in your passwords list.");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"Would you like to update {website} password? (y/n): ");
                    string choice = Console.ReadLine().ToLower();
                    if (choice == "y")
                    {
                        _passwords[website] = password;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{website} password is updated successfully!");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("No changes made.");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
                else
                {
                    _passwords[website] = password;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{website} password is saved successfully!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                SavePasswords();
            }
        }
        private static void GetPassword()
        {
            Console.Write("Enter the website name to retrieve the password (or type 'exit' to Exit): ");
            string website = Console.ReadLine().ToLower();
            if (website == "exit")
                return;
            else
            {
                if (_passwords.ContainsKey(website) && website != "master key")
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{website} password is: {_passwords[website]}");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{website} does not exist in your passwords list.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }
        private static void DeletePassword()
        {
            Console.Write("Enter the website name to delete from passwords list (or type 'exit' to Exit): ");
            string website = Console.ReadLine().ToLower();
            if (website == "exit")
                return;
            else
            {
                if (_passwords.ContainsKey(website) && website != "master key")
                {
                    _passwords.Remove(website);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{website} is deleted from passwords list successfully!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{website} does not exist in your passwords list.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            SavePasswords();
        }
        private static void DeleteAllPasswords()
        {
            if (_passwords.Count > 1)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("Are you sure to delete all passwords? (y/n): ");
                Console.ForegroundColor = ConsoleColor.White;
                string choice = Console.ReadLine().ToLower();
                if (choice == "y")
                {
                    string masterKeyPassword = _passwords["master key"];
                    _passwords.Clear();
                    _passwords["master key"] = masterKeyPassword;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("All passwords deleted successfully!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("No changes made.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Your saved passwords list is already empty.");
                Console.ForegroundColor = ConsoleColor.White;
            }
            SavePasswords();
        }
        private static void ChangeMasterKey()
        {
            string password = ReadPassword("master key");
            _passwords["master key"] = password;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Your master key password is updated successfully!");
            Console.ForegroundColor = ConsoleColor.White;
            SavePasswords();
        }
        private static string ReadPassword(string website)
        {
            Console.Write($"Enter your {website} password: ");
            string password = ReadCharsHashed();
            Console.Write($"Confirm your {website} password: ");
            string confirmPassword = ReadCharsHashed();

            while (password != confirmPassword || password.Length < 8)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                if (password != confirmPassword)
                    Console.WriteLine("Passwords do not match. Please try again.");
                if (password.Length < 8)
                    Console.WriteLine("Password must be at least 8 characters long. Please try again.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"Enter your {website} password: ");
                password = ReadCharsHashed();
                Console.Write($"Confirm your {website} password: ");
                confirmPassword = ReadCharsHashed();
            }
            return password;
        }
        private static string ReadCharsHashed()
        {
            string password = "";
            ConsoleKeyInfo key;
            Console.ForegroundColor = ConsoleColor.DarkGray;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, (password.Length - 1));
                    Console.Write("\b \b");
                }

            } while (key.Key != ConsoleKey.Enter);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            return password;
        }
        private static void FetchPasswords()
        {
            if (File.Exists("passwords.txt"))
            {
                string passwordLines = File.ReadAllText("passwords.txt");
                foreach (string line in passwordLines.Split(Environment.NewLine))
                {
                    if (!string.IsNullOrEmpty(line))
                    {
                        int colonIndex = line.IndexOf(":");
                        string website = line.Substring(0, colonIndex);
                        string password = line.Substring(colonIndex + 1);
                        _passwords[website] = Encryption.Decrypt(password);
                    }
                }
            }
        }
        private static void SavePasswords()
        {
            var passwords = new StringBuilder();
            foreach (var website in _passwords)
            {
                passwords.AppendLine($"{website.Key}:{Encryption.Encrypt(website.Value)}");
            }
            File.WriteAllText("passwords.txt", passwords.ToString());
        }
    }
}