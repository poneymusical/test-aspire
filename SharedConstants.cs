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
        public const string ApiMigration = "api-migration-service";
        public const string Keycloak = "keycloak-service";
        public const string Scalar = "scalar-service";
    }

    public static class Databases
    {
        public const string Api = "api-database";
    }
    
    public static class Ports
    {
        public const int Keycloak = 8080;
        public const int Scalar = 62045;
    }

    public static class Authentication
    {
        public const string Realm = "TestAspire";
        public const string ApiScope = "api";
        public const string WebClient = "web";
        public const string ScalarClient = "scalar";
    }
}
