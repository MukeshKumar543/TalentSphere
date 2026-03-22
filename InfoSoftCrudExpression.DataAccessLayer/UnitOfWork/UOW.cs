using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSoftCrudExpression.DataAccessLayer.UnitOfWork
{
    //public class UOW : IUOW, IDisposable
    //{
    //    private bool _disposed = false;

    //    private readonly HrmsContext context;
    //    private readonly IConfiguration configuration;
    //    private readonly IHttpContextAccessor _http;
    //    private readonly string _conStr;

    //    public UOW(HrmsContext _context, IConfiguration _configuration, IHttpContextAccessor httpCon)
    //    {
    //        context = _context;
    //        configuration = _configuration;
    //        _http = httpCon;
    //        string domain = _http.HttpContext.Request.Host.ToString();
    //        _conStr = configuration.GetConnectionString(domain)!;

    //    }

    //    public IDbConnection _db => new SqlConnection(_conStr);


    //    #region

    //    public IGenericRepository<TEntity> GetGenericRepository<TEntity>() where TEntity : class
    //    {
    //        var repository = new GenericRepository<TEntity>(context);
    //        return repository;
    //    }
    //    public void Save()
    //    {
    //        context.SaveChanges();
    //    }

    //    protected virtual void Dispose(bool disposing)
    //    {
    //        if (!this._disposed)
    //        {
    //            if (disposing)
    //            {
    //                context.Dispose();
    //            }
    //        }
    //        this._disposed = true;
    //    }
    //    public void Dispose()
    //    {
    //        Dispose(true);
    //        GC.SuppressFinalize(this);
    //    }
    //    #endregion

    //    /// <summary>
    //    /// these method are using asyn await
    //    /// </summary>
    //    #region
    //    public async Task SaveAsync()
    //    {
    //        await context.SaveChangesAsync();
    //    }
    //    private async Task DisposeAsync(bool disposing)
    //    {
    //        if (!this._disposed)
    //        {
    //            if (disposing)
    //            {
    //                await context.DisposeAsync();
    //            }
    //        }
    //    }

    //    public async Task DisposeAsync()
    //    {
    //        await DisposeAsync(true);
    //        GC.SuppressFinalize(this);
    //    }

    //    #endregion


    //    public async Task<DataTable> ExecuteProcedure(string procName, List<SqlParameter> parameters)
    //    {
    //        DataTable dataTable = new DataTable();
    //        try
    //        {
    //            using (var sqlConnection = new SqlConnection(_conStr))
    //            {
    //                await sqlConnection.OpenAsync();
    //                var command = sqlConnection.CreateCommand();
    //                command.CommandType = CommandType.StoredProcedure;
    //                command.CommandText = procName;

    //                if (parameters != null && parameters.Count > 0)
    //                {
    //                    command.Parameters.AddRange(parameters.ToArray());
    //                }

    //                SqlDataAdapter adapter = new SqlDataAdapter(command);
    //                adapter.Fill(dataTable);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogException(ex, procName);
    //            throw;
    //        }

    //        return dataTable;

    //    }

    //    public async Task<DataSet> ExecuteProcedureDs(string procName, List<SqlParameter> parameters)
    //    {
    //        DataSet dataSet = new DataSet();
    //        try
    //        {
    //            using (var sqlConnection = new SqlConnection(_conStr))
    //            {
    //                await sqlConnection.OpenAsync();
    //                var command = sqlConnection.CreateCommand();
    //                command.CommandType = CommandType.StoredProcedure;
    //                command.CommandText = procName;

    //                if (parameters != null && parameters.Count > 0)
    //                {
    //                    command.Parameters.AddRange(parameters.ToArray());
    //                }

    //                SqlDataAdapter adapter = new SqlDataAdapter(command);
    //                adapter.Fill(dataSet);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogException(ex, procName);
    //            throw;
    //        }

    //        return dataSet;

    //    }
    //    public async Task<DataTable> ExecuteQueryAsync(string query, List<SqlParameter> parameters)
    //    {
    //        DataTable dataTable = new DataTable();
    //        try
    //        {
    //            using (var sqlConnection = new SqlConnection(_conStr))
    //            {
    //                await sqlConnection.OpenAsync();

    //                using (var command = sqlConnection.CreateCommand())
    //                {
    //                    command.CommandType = CommandType.Text; // For SQL queries, not stored procedures
    //                    command.CommandText = query;

    //                    if (parameters != null && parameters.Count > 0)
    //                    {
    //                        command.Parameters.AddRange(parameters.ToArray());
    //                    }

    //                    using (var adapter = new SqlDataAdapter(command))
    //                    {
    //                        await Task.Run(() => adapter.Fill(dataTable)); // Run fill asynchronously
    //                    }
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogException(ex, query);
    //            throw;
    //        }

    //        return dataTable;
    //    }

    //    public async Task LogException(Exception ex, string methodName)
    //    {
    //        try
    //        {
    //            var httpContext = _http.HttpContext;
    //            var parametersList = new List<SqlParameter>
    //        {
    //            new SqlParameter("@PageUrl", SqlDbType.NVarChar) { Value = httpContext?.Request.Path.ToString() ?? "" },
    //            new SqlParameter("@ControllerName", SqlDbType.NVarChar) { Value = httpContext?.Request.Method.ToString() ?? "" },
    //            new SqlParameter("@ErrorMessage", SqlDbType.NVarChar) { Value = ex.Message },
    //            new SqlParameter("@ActionName", SqlDbType.NVarChar) { Value = httpContext?.Request.Method.ToString()  ?? "" },
    //            new SqlParameter("@CreatedDate", SqlDbType.DateTime) { Value = DateTime.UtcNow },
    //            new SqlParameter("@CreatedBy", SqlDbType.NVarChar) { Value = "Sp" },
    //            new SqlParameter("@Status", SqlDbType.NVarChar) { Value = "Pending" }
    //        };

    //            await ExecuteProcedure("AddErrorLog", parametersList);
    //            await SaveAsync();
    //        }
    //        catch (Exception logEx)
    //        {
    //            Console.WriteLine($"Failed to log error: {logEx.Message}");
    //        }
    //    }



    //    // Satyawan
    //    public async Task<DataTable> ExecuteProcedureEmail(string procName, List<SqlParameter> parameters, string connectionString)
    //    {
    //        DataTable dataTable = new DataTable();
    //        try
    //        {
    //            using (var sqlConnection = new SqlConnection(connectionString))
    //            {
    //                await sqlConnection.OpenAsync();
    //                var command = sqlConnection.CreateCommand();
    //                command.CommandType = CommandType.StoredProcedure;
    //                command.CommandText = procName;

    //                if (parameters != null && parameters.Count > 0)
    //                {
    //                    command.Parameters.AddRange(parameters.ToArray());
    //                }

    //                SqlDataAdapter adapter = new SqlDataAdapter(command);
    //                adapter.Fill(dataTable);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogException(ex, procName);
    //            throw;
    //        }

    //        return dataTable;
    //    }

    //}
}
