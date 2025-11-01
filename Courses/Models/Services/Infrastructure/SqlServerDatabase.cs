using Microsoft.Data.SqlClient;
using System.Data;

namespace Courses.Models.Services.Infrastructure
{
    public class SqlServerDatabase : IDatabaseAccessor
    {
        private readonly ILogger<SqlServerDatabase> _logger;
        public SqlServerDatabase(ILogger<SqlServerDatabase> logger) 
        {
            _logger = logger;
        }
        public async Task<DataSet> QueryAsync(FormattableString formattableQuery)
        {
            
            var queryArguments = formattableQuery.GetArguments();
            var sqlParameters = new List<SqlParameter>();
            for (var i=0; i<queryArguments.Length; i++ )
            {
                var parameter = new SqlParameter(i.ToString(), queryArguments[i]);
                sqlParameters.Add(parameter);
                queryArguments[i] = "@" + i;
            }
            string query = formattableQuery.ToString();

            using (var conn = new SqlConnection("Server=(localdb)\\MSSQLLocalDB;Database=OnlinesCourses;Trusted_Connection=True;"))
            {
                 await conn.OpenAsync();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(sqlParameters.ToArray());
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var dataSet = new DataSet();
                        dataSet.EnforceConstraints = false;
                        do
                        {
                            var dataTable = new DataTable();
                            dataSet.Tables.Add(dataTable);
                            dataTable.Load(reader);
                        } while (!reader.IsClosed);
                        return dataSet;
                    }
                        
                }
                 
            }
        }
    }
}
