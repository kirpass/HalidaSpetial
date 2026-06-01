using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmakLivery
{
    public static class DbHelper
    {
        private static string connStr = "Host=localhost;Username=postgres;Password=260818;Database=fitness_tracker";

        private static readonly NpgsqlDataSource _ds = new NpgsqlDataSourceBuilder(connStr).Build();

        public static async Task CreateDbAsync()
        {
            var createUserTable = @"
                CREATE TABLE IF NOT EXISTS users(
                    id BIGSERIAL PRIMARY KEY,
                    full_name VARCHAR(255) NOT NULL,
                    goal VARCHAR(255) NOT NULL
                );";

            var createActivityTable = @"
                CREATE TABLE IF NOT EXISTS activities(
                    id BIGSERIAL PRIMARY KEY,
                    user_id BIGINT REFERENCES users(id) ON DELETE CASCADE,
                    type VARCHAR(100) NOT NULL,
                    calories INT NOT NULL,
                    date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                );";

            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();

            await using var cmd1 = new NpgsqlCommand(createUserTable, conn);
            await cmd1.ExecuteNonQueryAsync();

            await using var cmd2 = new NpgsqlCommand(createActivityTable, conn);
            await cmd2.ExecuteNonQueryAsync();
        }

        public static async Task<List<Activity>> GetActivitiesAsync(int page = 1, int pageSize = 10, string search = "", string sortBy = "date", bool descending = true)
        {
            var activities = new List<Activity>();
            var offset = (page - 1) * pageSize;

            var where = string.IsNullOrEmpty(search) ? "" : "WHERE u.full_name ILIKE @search OR a.type ILIKE @search";
            var order = $"ORDER BY {sortBy} {(descending ? "DESC" : "ASC")}";
            var query = $@"
                SELECT a.*, u.full_name 
                FROM activities a
                JOIN users u ON a.user_id = u.id
                {where}
                {order}
                LIMIT @pageSize OFFSET @offset;";

            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);
            cmd.Parameters.AddWithValue("@offset", offset);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@search", $"%{search}%");

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                activities.Add(new Activity()
                {
                    Id = reader.GetInt64(0),
                    UserId = reader.GetInt64(1),
                    Type = reader.GetString(2),
                    Calories = reader.GetInt32(3),
                    Date = reader.GetDateTime(4),
                    UserFullName = reader.GetString(5)
                });
            }
            return activities;
        }

        public static async Task<int> GetTotalCountAsync(string search = "")
        {
            var where = string.IsNullOrEmpty(search) ? "" : "WHERE u.full_name ILIKE @search OR a.type ILIKE @search";
            var query = $@"
                SELECT COUNT(*) 
                FROM activities a
                JOIN users u ON a.user_id = u.id
                {where}";

            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@search", $"%{search}%");

            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public static async Task<List<User>> GetUsersAsync()
        {
            var users = new List<User>();
            var query = "SELECT * FROM users ORDER BY full_name;";

            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User()
                {
                    Id = reader.GetInt64(0),
                    FullName = reader.GetString(1),
                    Goal = reader.GetString(2)
                });
            }
            return users;
        }

        public static async Task<long> AddUserAsync(User user)
        {
            var query = "INSERT INTO users (full_name, goal) VALUES (@full_name, @goal) RETURNING id;";
            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@full_name", user.FullName);
            cmd.Parameters.AddWithValue("@goal", user.Goal);
            return (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        }

        public static async Task AddActivityAsync(Activity activity)
        {
            var query = "INSERT INTO activities (user_id, type, calories, date) VALUES (@user_id, @type, @calories, @date);";
            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@user_id", activity.UserId);
            cmd.Parameters.AddWithValue("@type", activity.Type);
            cmd.Parameters.AddWithValue("@calories", activity.Calories);
            cmd.Parameters.AddWithValue("@date", activity.Date);
            await cmd.ExecuteNonQueryAsync();
        }

        public static async Task UpdateActivityAsync(Activity activity)
        {
            var query = "UPDATE activities SET user_id = @user_id, type = @type, calories = @calories, date = @date WHERE id = @id;";
            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@user_id", activity.UserId);
            cmd.Parameters.AddWithValue("@type", activity.Type);
            cmd.Parameters.AddWithValue("@calories", activity.Calories);
            cmd.Parameters.AddWithValue("@date", activity.Date);
            cmd.Parameters.AddWithValue("@id", activity.Id);
            await cmd.ExecuteNonQueryAsync();
        }

        public static async Task DeleteActivityAsync(long id)
        {
            var query = "DELETE FROM activities WHERE id = @id;";
            await using var conn = _ds.CreateConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}