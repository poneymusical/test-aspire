namespace Shared;

public static class Constants
{
    public static class Endpoints
    {
        public const string Health = "/health";
        public const string Aliveness = "/alive";
    }

    public static class Services
    {
        public const string Postgres = "postgres-service";
        public const string Api = "api-service";
        public const string Frontend = "frontend-service";
        public const string ApiMigrationService = "api-migration-service";
    }

    public static class Databases
    {
        public const string Api = "api-database";
    }
}
