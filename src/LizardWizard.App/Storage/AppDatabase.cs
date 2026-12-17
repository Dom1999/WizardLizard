using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.App.Storage
{
    internal class AppDatabase
    {
        private const int SCHEMA_VERSION = 1;

        private readonly string _path;

        private readonly Lazy<Task<SQLiteAsyncConnection>> _connection;

        public AppDatabase(string path)
        {
            _path = path;
            _connection = new Lazy<Task<SQLiteAsyncConnection>>(OpenAsync);
        }

        public Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            return _connection.Value;
        }

        private async Task<SQLiteAsyncConnection> OpenAsync()
        {
            var connection = new SQLiteAsyncConnection(_path);
            int version = await connection.ExecuteScalarAsync<int>("PRAGMA user_version");

            if (version > SCHEMA_VERSION)
            {
                throw new InvalidOperationException($"The database has version {version}, but this app only knows version {SCHEMA_VERSION}.");
            }

            if (version < 1)
            {
                await connection.CreateTableAsync<ReptileRow>();
                await connection.ExecuteAsync("PRAGMA user_version = 1");
            }

            return connection;
        }
    }
}
