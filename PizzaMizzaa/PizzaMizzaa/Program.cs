using Microsoft.Data.SqlClient;

namespace PizzaMizzaa
{
    public class Program
    {

        static string connectionString = "Server=HOME-PC\\SQLEXPRESS;Database=PizzaMizza;Trusted_Connection=true;TrustServerCertificate=true";
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("PizzaMizza-ya xosh gelmisiz!");
                Console.WriteLine("1. Pizzalara bax.");
                Console.WriteLine("2. Pizza elave et.");
                Console.WriteLine("3. Pizza sil.");
                Console.Write("Öz seçiminizi elave edin: ");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        ShowAllPizza();
                        break;
                    case "2":
                        PizzaAdd();
                        break;
                    case "3":
                        DeletePizza();
                        break;
                    default:
                        Console.WriteLine("Duzgun secim daxil etmediniz, yeniden cehd edin.");
                        break;
                }
            }
        }

        static void ShowAllPizza()
        {
            using SqlConnection connection = new(connectionString);
            connection.Open();
            SqlCommand command = new("Select * from Pizza", connection);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"Pizzanin Id-si: {reader["Id"]}, " + $"Pizzanin adi: {reader["Name"]}, " + $"Pizzanin qiymeti: {reader["Price"]}, " + $"Ingredientleri: {reader["Ingredient"]}");
            }
        }

        static void PizzaAdd()
        {
            Console.WriteLine("Pizzanin adini daxil edin;");
            string name = Console.ReadLine();

            Console.WriteLine("Pizzanin qiymetini daxil edin;");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Pizzanin inqrediyentlerinin sayi necedir;");
            int count = int.Parse(Console.ReadLine());

            string str = "insert into Pizza Values(@n, @p, @i)";


            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(str, conn))
            {
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@i", count);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine("Pizza ugurlu bir sekilde elave olundu.");
        }

        static void DeletePizza()
        {
            Console.WriteLine("Silmek istediyiniz pizzanin nomresini daxil edin:");
            int id = int.Parse(Console.ReadLine());

            string query = "Delete from Pizza where id= @id";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine("Pizzanin silinmesi ugurlu sekilde oldu.");
        }
    }
}

