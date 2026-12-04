using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Npgsql;
using NpgsqlTypes;
using Syncfusion.Blazor;
using Syncfusion.Blazor.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MyWebService.Controllers
{
    [ApiController]
    public class PivotController : ControllerBase
    {
        string ConnectionString = "Enter your connection string";

        /// <summary>
        /// Handles the DataManager request and returns data to the client.
        /// </summary>
        /// <param name="DataManagerRequest">Contains the details of the data operation requested.</param>
        /// <returns>Returns the data records along with the total count.</returns>    
        [HttpPost]
        [Route("api/[controller]")]
        public object Post([FromBody] DataManagerRequest DataManagerRequest)
        {
            // Retrieve data from the data source (e.g., database).
            IEnumerable<Orders> DataSource = GetOrderData();

            // int totalRecordsCount = DataSource.Count();
            int totalRecordsCount = DataSource.Cast<Orders>().Count();

            // Return data based on the request.
            return new { result = DataSource, count = totalRecordsCount };
        }

        /// <summary>
        /// Retrieves the order data from the database.
        /// </summary>
        /// <returns>Returns a list of Orders fetched from the database.</returns>
        [HttpGet]
        [Route("api/[controller]")]
        public List<Orders> GetOrderData()
        {
            const string Query = @"SELECT * FROM public.""Orders"" ORDER BY ""OrderID""";
            //Create Npgsql Connection
            NpgsqlConnection sqlConnection = new(ConnectionString);
            sqlConnection.Open();
            //Using NpgsqlCommand and Query create connection with database
            NpgsqlCommand SqlCommand = new(Query, sqlConnection);
            //Using NpgsqlDataAdapter execute the NpgsqlCommand  
            NpgsqlDataAdapter DataAdapter = new(SqlCommand);
            DataTable DataTable = new();
            //Process the query string and fill the data into the dataset
            DataAdapter.Fill(DataTable);
            sqlConnection.Close();
            //Cast the data fetched from NpgsqlDataAdapter to List<T>
            var DataSource = (from DataRow Data in DataTable.Rows
                            select new Orders
                            {
                                OrderID    = Data["OrderID"] == DBNull.Value ? (int?)null : Convert.ToInt32(Data["OrderID"]),
                                CustomerID = Data["CustomerID"] == DBNull.Value ? null : Data["CustomerID"].ToString(),
                                EmployeeID = Data["EmployeeID"] == DBNull.Value ? (int?)null : Convert.ToInt32(Data["EmployeeID"]),
                                ShipCity   = Data["ShipCity"] == DBNull.Value ? null : Data["ShipCity"].ToString(),
                                Freight    = Data["Freight"] == DBNull.Value ? 0m : Convert.ToDecimal(Data["Freight"])
                            }).ToList();
            return DataSource;
        }

        /// <summary>
        /// Inserts a new data item into the data collection.
        /// </summary>
        /// <param name="value">Contains the new record details that need to be inserted.</param>
        /// <returns>Returns the newly created OrderID and the inserted record data.</returns>
        [HttpPost]
        [Route("api/[controller]/Insert")]
        public IActionResult Insert([FromBody] CRUDModel<Orders> value)
        {
            const string Query = @"
                INSERT INTO public.""Orders"" (""CustomerID"", ""Freight"", ""ShipCity"", ""EmployeeID"")
                VALUES (@CustomerID, @Freight, @ShipCity, @EmployeeID)
                RETURNING ""OrderID"";
            ";
            NpgsqlConnection Connection = new NpgsqlConnection(ConnectionString);
            Connection.Open();
            //Execute the Npgsql Command
            NpgsqlCommand Command = new NpgsqlCommand(Query, Connection);
            //Execute this code to reflect the changes into the database
            Command.Parameters.AddWithValue("@CustomerID", (object?)value.value?.CustomerID ?? DBNull.Value);
            Command.Parameters.AddWithValue("@Freight",    (object?)value.value?.Freight    ?? DBNull.Value);
            Command.Parameters.AddWithValue("@ShipCity",   (object?)value.value?.ShipCity   ?? DBNull.Value);
            Command.Parameters.AddWithValue("@EmployeeID", (object?)value.value?.EmployeeID ?? DBNull.Value);

            var newId = Convert.ToInt32(Command.ExecuteScalar());
            if (value.value != null) value.value.OrderID = newId;

            return Ok(new { key = newId, value = value.value });

            //Add custom logic here if needed and remove above method.
        }

        /// <summary>
        /// Updates an existing data item in the data collection.
        /// </summary>
        /// <param name="value">Contains the updated record details that need to be saved.</param>
        /// <returns>Returns the number of rows affected by the update operation.</returns>
        [HttpPost]
        [Route("api/[controller]/Update")]
        public IActionResult Update([FromBody] CRUDModel<Orders> value)
        {
            if (value?.value == null || value.value.OrderID == null)
                return BadRequest("OrderID and payload are required.");

            const string Query = @"
                UPDATE public.""Orders""
                SET ""CustomerID"" = @CustomerID,
                    ""Freight""    = @Freight,
                    ""EmployeeID"" = @EmployeeID,
                    ""ShipCity""   = @ShipCity
                WHERE ""OrderID""  = @OrderID;
            ";

            NpgsqlConnection Connection = new NpgsqlConnection(ConnectionString);
            Connection.Open();
            //Execute the Npgsql Command
            NpgsqlCommand Command = new NpgsqlCommand(Query, Connection);

            Command.Parameters.Add(new NpgsqlParameter("@CustomerID", NpgsqlDbType.Text) { Value = (object?)value.value.CustomerID ?? DBNull.Value });
            Command.Parameters.Add(new NpgsqlParameter("@Freight", NpgsqlDbType.Numeric) { Value = (object?)value.value.Freight ?? DBNull.Value });
            Command.Parameters.Add(new NpgsqlParameter("@EmployeeID", NpgsqlDbType.Integer) { Value = (object?)value.value.EmployeeID ?? DBNull.Value });
            Command.Parameters.Add(new NpgsqlParameter("@ShipCity", NpgsqlDbType.Text) { Value = (object?)value.value.ShipCity ?? DBNull.Value });
            Command.Parameters.Add(new NpgsqlParameter("@OrderID", NpgsqlDbType.Integer) { Value = value.value.OrderID });

            var rows = Command.ExecuteNonQuery();
            return Ok(new { updated = rows });

            //Add custom logic here if needed and remove above method.
        }

        /// <summary>
        /// Removes a specific data item from the data collection.
        /// </summary>
        /// <param name="value">Contains the specific record details that need to be deleted.</param>
        /// <returns>Returns the number of rows affected by the delete operation.</returns>
        [HttpPost]
        [Route("api/[controller]/Remove")]
        public IActionResult Remove([FromBody] CRUDModel<Orders> value)
        {
            if (value?.key == null)
                return BadRequest("Missing key.");

            if (!int.TryParse(value.key.ToString(), out var id))
                return BadRequest("Invalid OrderID.");

            const string Query = @"DELETE FROM public.""Orders"" WHERE ""OrderID"" = @OrderID;";

            NpgsqlConnection Connection = new NpgsqlConnection(ConnectionString);
            Connection.Open();
            //Execute the Npgsql Command
            NpgsqlCommand Command = new NpgsqlCommand(Query, Connection);
            
            Command.Parameters.Add(new NpgsqlParameter("@OrderID", NpgsqlDbType.Integer) { Value = id });

            var rows = Command.ExecuteNonQuery();
            return Ok(new { deleted = rows, key = id });

            //Add custom logic here if needed and remove above method.
        }
        public class CRUDModel<T> where T : class
        {
            public string? action { get; set; }
            public string? keyColumn { get; set; }
            public object? key { get; set; }
            public T? value { get; set; }
            public List<T>? added { get; set; }
            public List<T>? changed { get; set; }
            public List<T>? deleted { get; set; }
            public IDictionary<string, object>? @params { get; set; }
        }

        public class Orders
        {
            [Key]
            public int? OrderID { get; set; }
            public string? CustomerID { get; set; }
            public int? EmployeeID { get; set; }
            public decimal Freight { get; set; }
            public string? ShipCity { get; set; }
        }
    }
}