using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using System.Security.Claims;

namespace SchoolManagementAPI.Security
{

    public sealed class SessionContextInterceptor(IHttpContextAccessor accessor) : DbConnectionInterceptor
    {
        private const string Sql = "EXEC sys.sp_set_session_context @key = N'UserId', @value = @value, @read_only = 0;";

        public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
        {
            using var command = CreateCommand(connection);
            command.ExecuteNonQuery();
        }

        public override async Task ConnectionOpenedAsync(
            DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            await using var command = CreateCommand(connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        private DbCommand CreateCommand(DbConnection connection)
        {
            var raw = accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            object value = int.TryParse(raw, out var userId) ? userId : DBNull.Value;

            var command = connection.CreateCommand();
            command.CommandText = Sql;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@value";
            parameter.Value = value;
            command.Parameters.Add(parameter);

            return command;
        }
    }
}
