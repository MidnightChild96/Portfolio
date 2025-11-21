namespace PopsicleFactoryAPI.Persistence.Constants;

public static class PersistenceConstants
{
    public static class Database
    {
        public const string DefaultSqliteFileName = "popsicle.db";
        public const string ConnectionStringName = "PopsicleSqlite";
    }

    public static class Tables
    {
        public const string Popsicles = "Popsicles";
    }
}