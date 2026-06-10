using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

class Program
{
    static string connectionString;
    static string masterConnectionString;

    static void Main()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        connectionString = config.GetConnectionString("DefaultConnection");
        masterConnectionString = config.GetConnectionString("MasterConnection");

        //CreateDatabase();
        //CreateTable();

        List<Phone> phonesToInsert = new List<Phone>
        {
            new Phone { Manufacturer = "Nokia", Model = "3310", Year = 2000, Price = 2500 },

            new Phone { Manufacturer = "Huawei", Model = "P50 Pro", Year = 2022, Price = 28000 },

            new Phone { Manufacturer = "Apple", Model = "iPhone 16", Year = 2024, Price = 41000 }
        };

        //InsertIntoTable(phonesToInsert);

        //List<Phone> allPhones = ReadFromTable();

        //foreach (Phone phone in allPhones)
        //{
        //    Console.WriteLine($"{phone.Id} {phone.Manufacturer} {phone.Model} {phone.Year} {phone.Price}");
        //}

        //DeleteFromTable(2);

        UpdateTable(new Phone
        {
            Id = 1,
            Manufacturer = "Apple",
            Model = "iPhone 11",
            Year = 2020,
            Price = 27000
        });



    }

    static void CreateDatabase()
    {
        using (SqlConnection connection = new SqlConnection(masterConnectionString))
        {
            connection.Open();

            string sql = """
            CREATE DATABASE Shop
            """;

            SqlCommand command = new SqlCommand(sql, connection);

            command.ExecuteNonQuery();

            Console.WriteLine("Database created");
        }
    }

    static void CreateTable()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string sql = """
        CREATE TABLE Phones
        (
            Id INT PRIMARY KEY IDENTITY(1,1),
            Manufacturer NVARCHAR(50),
            Model NVARCHAR(50),
            Year INT,
            Price MONEY
        )
        """;

            SqlCommand command = new SqlCommand(sql, connection);

            command.ExecuteNonQuery();

            Console.WriteLine("Table created");
        }
    }

    static void InsertIntoTable(List<Phone> phones)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string sql = """
        INSERT INTO Phones (Manufacturer, Model, Year, Price)
        VALUES (@Manufacturer, @Model, @Year, @Price);
        """;

            foreach (Phone phone in phones)
            {
                SqlCommand command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@Manufacturer", phone.Manufacturer);
                command.Parameters.AddWithValue("@Model", phone.Model);
                command.Parameters.AddWithValue("@Year", phone.Year);
                command.Parameters.AddWithValue("@Price", phone.Price);

                command.ExecuteNonQuery();
            }

            Console.WriteLine("Phones inserted");
        }
    }

    static List<Phone> ReadFromTable()
    {
        List<Phone> phones = new List<Phone>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT Id, Manufacturer, Model, Year, Price FROM Phones";

            SqlCommand command = new SqlCommand(sql, connection);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    phones.Add(new Phone
                    {
                        Id = reader.GetInt32(0),
                        Manufacturer = reader.GetString(1),
                        Model = reader.GetString(2),
                        Year = reader.GetInt32(3),
                        Price = reader.GetDecimal(4)
                    });
                }
            }
        }

        return phones;
    }

    static void DeleteFromTable(int id)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string sql = "DELETE FROM Phones WHERE Id = @Id";

            SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();

            Console.WriteLine("Phone deleted");
        }
    }

    static void UpdateTable(Phone phone)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string sql = """
        UPDATE Phones
        SET Manufacturer = @Manufacturer,
            Model = @Model,
            Year = @Year,
            Price = @Price
        WHERE Id = @Id
        """;

            SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Manufacturer", phone.Manufacturer);

            command.Parameters.AddWithValue("@Model", phone.Model);

            command.Parameters.AddWithValue("@Year", phone.Year);

            command.Parameters.AddWithValue("@Price", phone.Price);

            command.Parameters.AddWithValue("@Id", phone.Id);

            command.ExecuteNonQuery();

            Console.WriteLine("Phone updated");
        }
    }


}


class Phone
{
    public int Id { get; set; }
    public string Manufacturer { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }
}