
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Syncfusion.Blazor;
using Syncfusion.Blazor.Data;
namespace URLAdaptor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly string ConnectionString;
        public OrderController(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("PostgreSQL")
                ?? throw new InvalidOperationException("The PostgreSQL connection string is not configured.");
        }
        [HttpPost]
        public object Post([FromBody] DataManagerRequest request)
        {
            _ = request;
            List<Order> dataSource = GetOrderData();
            return new
            {
                result = dataSource,
                count = dataSource.Count
            };
        }
        private List<Order> GetOrderData()
        {
            const string query =
                "SELECT orderid, customername, employeeid, shipcity, freight FROM public.orders ORDER BY orderid";
            using NpgsqlConnection connection = new(ConnectionString);
            connection.Open();
            using NpgsqlCommand command = new(query, connection);
            using NpgsqlDataAdapter dataAdapter = new(command);
            DataTable dataTable = new();
            dataAdapter.Fill(dataTable);
            return (from DataRow row in dataTable.Rows
                    select new Order
                    {
                        OrderID = Convert.ToInt32(row["orderid"]),
                        CustomerName = row["customername"].ToString(),
                        EmployeeID = Convert.ToInt32(row["employeeid"]),
                        ShipCity = row.IsNull("shipcity") ? null : row["shipcity"].ToString(),
                        Freight = row.IsNull("freight") ? null : Convert.ToDecimal(row["freight"])
                    }).ToList();
        }
        [HttpPost("Insert")]
        public IActionResult Insert([FromBody] CRUDModel<Order> value)
        {
            if (value.Value is not Order order
                || string.IsNullOrWhiteSpace(order.CustomerName)
                || !order.EmployeeID.HasValue)
            {
                return BadRequest("CustomerName and EmployeeID are required.");
            }
            const string query =
                @"INSERT INTO public.orders
                  (customername, freight, shipcity, employeeid)
                  VALUES
                  (@customername, @freight, @shipcity, @employeeid)";
            using NpgsqlConnection connection = new(ConnectionString);
            connection.Open();
            using NpgsqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("customername", order.CustomerName);
            command.Parameters.AddWithValue("freight",
                order.Freight.HasValue ? order.Freight.Value : (object)DBNull.Value);
            command.Parameters.AddWithValue("shipcity",
                order.ShipCity ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("employeeid", order.EmployeeID.Value);
            command.ExecuteNonQuery();
            return Ok(order);
        }
        [HttpPost("Update")]
        public IActionResult Update([FromBody] CRUDModel<Order> value)
        {
            if (value.Value is not Order order
                || !order.OrderID.HasValue
                || string.IsNullOrWhiteSpace(order.CustomerName)
                || !order.EmployeeID.HasValue)
            {
                return BadRequest("OrderID, CustomerName and EmployeeID are required.");
            }
            const string query =
                @"UPDATE public.orders
                  SET customername=@customername,
                      freight=@freight,
                      employeeid=@employeeid,
                      shipcity=@shipcity
                  WHERE orderid=@orderid";
            using NpgsqlConnection connection = new(ConnectionString);
            connection.Open();
            using NpgsqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("customername", order.CustomerName);
            command.Parameters.AddWithValue("freight",
                order.Freight.HasValue ? order.Freight.Value : (object)DBNull.Value);
            command.Parameters.AddWithValue("employeeid", order.EmployeeID.Value);
            command.Parameters.AddWithValue("shipcity",
                order.ShipCity ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("orderid", order.OrderID.Value);
            return command.ExecuteNonQuery() == 0
                ? NotFound()
                : Ok(order);
        }
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] CRUDModel<Order> value)
        {
            if (!int.TryParse(value.Key?.ToString(), out int orderId))
            {
                return BadRequest("A numeric order key is required.");
            }
            const string query =
                "DELETE FROM public.orders WHERE orderid=@orderid";
            using NpgsqlConnection connection = new(ConnectionString);
            connection.Open();
            using NpgsqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("orderid", orderId);
            return command.ExecuteNonQuery() == 0
                ? NotFound()
                : NoContent();
        }
        public class Order
        {
            [Key]
            public int? OrderID { get; set; }
            public string? CustomerName { get; set; }
            public int? EmployeeID { get; set; }
            public decimal? Freight { get; set; }
            public string? ShipCity { get; set; }
        }
        public class CRUDModel<T> where T : class
        {
            [JsonPropertyName("action")]
            public string? Action { get; set; }
            [JsonPropertyName("keyColumn")]
            public string? KeyColumn { get; set; }
            [JsonPropertyName("key")]
            public object? Key { get; set; }
            [JsonPropertyName("value")]
            public T? Value { get; set; }
            [JsonPropertyName("added")]
            public List<T>? Added { get; set; }
            [JsonPropertyName("changed")]
            public List<T>? Changed { get; set; }
            [JsonPropertyName("deleted")]
            public List<T>? Deleted { get; set; }
            [JsonPropertyName("params")]
            public IDictionary<string, object>? Params { get; set; }
        }
    }
}