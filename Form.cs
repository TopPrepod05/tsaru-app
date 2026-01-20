namespace Tsaru {
    class Form {
        public static void GetForm() {
            System.Console.Write("Enter login: ");
            string login = Console.ReadLine()!;
            System.Console.Write("Enter email: ");
            string email = Console.ReadLine()!;
            System.Console.WriteLine($"Your name: {login}\nE-mail: {email}");
        }
    }
}