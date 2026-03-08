using Npgsql;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Abstractions.Persistence.Repositories;
using Reporter.Application.Domain.Actions;
using Reporter.Application.Domain.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Action = Reporter.Application.Domain.Actions.Action;

namespace Reporter.Infrastructure.Npgsql.Repositories;

public class NpgsqlActionRepository : IActionRepository
{
    private readonly NpgsqlConnection _connection;

    public NpgsqlActionRepository(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public async Task<Action> AddAsync(Action action, CancellationToken cancellationToken)
    {
        try
        {
            await _connection.OpenAsync(cancellationToken);
            await using NpgsqlCommand command = _connection.CreateCommand();

            command.CommandText = """
                                    INSERT INTO actions (action_id, type, item_id, date)
                                    VALUES (@action_id, @type, @item_id, @date)
                                    RETURNING id;
                                  """;

            command.Parameters.AddWithValue("@action_id", action.ActionId);
            command.Parameters.AddWithValue("@type", action.Type);
            command.Parameters.AddWithValue("@item_id", action.ItemId);
            command.Parameters.AddWithValue("@date", action.Date);

            long id = (long)(await command.ExecuteScalarAsync(cancellationToken) ??
                             throw new InvalidOperationException("Failed to insert report"));

            return action with { ActionId = new ActionId(id) };
        }
        finally
        {
            await _connection.CloseAsync();
        }
    }

    public async Task<IEnumerable<Action>> QueryAsync(ActionQuery query, CancellationToken cancellationToken)
    {
        try
        {
            await _connection.OpenAsync(cancellationToken);

            var whereConditions = new List<string>();
            var parameters = new List<NpgsqlParameter>();
            var commandTextBuilder = new StringBuilder("""
                                                       SELECT action_id, type, item_id, date
                                                       FROM actions
                                                       """);

            if (query.ItemIds.Length > 0)
            {
                string placeholders = string.Join(", ", query.ItemIds.Select((_, i) => $"@item_id{i}"));
                whereConditions.Add($"item_id IN ({placeholders})");
                parameters.AddRange(query.ItemIds.Select((itemId, i) => new NpgsqlParameter($"@id{i}", itemId.Value)));
            }

            if (query.StartDate is not null)
            {
                whereConditions.Add("date >= @start_date");
                parameters.Add(new NpgsqlParameter("@start_date", query.StartDate.Value));
            }

            if (query.EndDate is not null)
            {
                whereConditions.Add("date <= @end_date");
                parameters.Add(new NpgsqlParameter("@end_date", query.EndDate.Value));
            }

            if (whereConditions.Count > 0)
            {
                commandTextBuilder.Append(" WHERE ");
                commandTextBuilder.Append(string.Join(" AND ", whereConditions));
            }

            await using NpgsqlCommand command = _connection.CreateCommand();
            command.CommandText = commandTextBuilder.ToString();
            command.Parameters.AddRange(parameters.ToArray());

            var actions = new List<Action>();
            await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                actions.Add(MapActionFromReader(reader));
            }

            return actions;
        }
        finally
        {
            await _connection.CloseAsync();
        }
    }

    private Action MapActionFromReader(NpgsqlDataReader reader)
    {
        if (Enum.TryParse(reader.GetString(reader.GetOrdinal("type")), out ActionType actionType) is false)
        {
            throw new InvalidOperationException($"Invalid action type: {reader.GetString(reader.GetOrdinal("type"))}");
        }

        return new Action(
            new ActionId(reader.GetInt64(reader.GetOrdinal("action_id"))),
            new ItemId(reader.GetInt64(reader.GetOrdinal("item_id"))),
            actionType,
            reader.GetDateTime(reader.GetOrdinal("date")));
    }
}