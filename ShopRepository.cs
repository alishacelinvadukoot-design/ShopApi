using System.Data;
using Microsoft.Data.SqlClient;
using ShopApi.Models;

namespace ShopApi.Data;

public class ShopRepository(IConfiguration config)
{
    private readonly string _connectionString = config.GetConnectionString("ShopDb")
        ?? throw new InvalidOperationException("Connection string 'ShopDb' is missing.");

    // Disconnected model: the adapter opens, fills the DataSet and closes by itself.
    public IReadOnlyList<Product> GetAll()
    {
        using var connection = new SqlConnection(_connectionString);
        using var adapter = new SqlDataAdapter(
            "SELECT Id, Name, Price, Stock FROM Products ORDER BY Id", connection);

        var data = new DataSet();
        adapter.Fill(data, "Products");

        return data.Tables["Products"]!.Rows.Cast<DataRow>()
            .Select(r => new Product(
                r.Field<int>("Id"), r.Field<string>("Name")!,
                r.Field<decimal>("Price"), r.Field<int>("Stock")))
            .ToList();
    }

    // Connected model from here on.
    public async Task<Product?> GetByIdAsync(int id)
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand(
            "SELECT Id, Name, Price, Stock FROM Products WHERE Id = @Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync()
            ? new Product(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2), reader.GetInt32(3))
            : null;
    }

    public async Task<int> CreateAsync(ProductInput input)
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand(
            "INSERT INTO Products (Name, Price, Stock) OUTPUT INSERTED.Id VALUES (@Name, @Price, @Stock)",
            connection);
        AddProductParameters(command, input);
        return (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(int id, ProductInput input)
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand(
            "UPDATE Products SET Name = @Name, Price = @Price, Stock = @Stock WHERE Id = @Id", connection);
        AddProductParameters(command, input);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand("DELETE FROM Products WHERE Id = @Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        return await command.ExecuteNonQueryAsync() > 0;
    }

    // Changes three tables. Returns null (and saves nothing) if stock is insufficient.
    public async Task<int?> PlaceOrderAsync(OrderInput order)
    {
        await using var connection = await OpenAsync();
        // Disposing an uncommitted transaction rolls it back, including on exceptions.
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        // Check and reduce stock in one statement so two buyers cannot take the same item.
        await using var stock = new SqlCommand(
            """
            UPDATE Products SET Stock = Stock - @Quantity
            OUTPUT INSERTED.Price
            WHERE Id = @ProductId AND Stock >= @Quantity
            """, connection, transaction);
        stock.Parameters.Add("@ProductId", SqlDbType.Int).Value = order.ProductId;
        stock.Parameters.Add("@Quantity", SqlDbType.Int).Value = order.Quantity;
        if (await stock.ExecuteScalarAsync() is not decimal price)
            return null;

        await using var header = new SqlCommand(
            "INSERT INTO Orders OUTPUT INSERTED.Id DEFAULT VALUES", connection, transaction);
        var orderId = (int)(await header.ExecuteScalarAsync())!;

        await using var item = new SqlCommand(
            """
            INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice)
            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)
            """, connection, transaction);
        item.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
        item.Parameters.Add("@ProductId", SqlDbType.Int).Value = order.ProductId;
        item.Parameters.Add("@Quantity", SqlDbType.Int).Value = order.Quantity;
        AddMoney(item, "@UnitPrice", price);
        await item.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
        return orderId;
    }

    private async Task<SqlConnection> OpenAsync()
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    private static void AddProductParameters(SqlCommand command, ProductInput input)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = input.Name;
        AddMoney(command, "@Price", input.Price);
        command.Parameters.Add("@Stock", SqlDbType.Int).Value = input.Stock;
    }

    private static void AddMoney(SqlCommand command, string name, decimal value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 10;
        parameter.Scale = 2;
        parameter.Value = value;
    }
}
