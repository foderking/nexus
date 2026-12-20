namespace Nexus.Core.Tests;

[CollectionDefinition(Name)]
public class PostgresCollection: ICollectionFixture<PostgresDatabaseFixture>
{
    public const string Name = "DatabaseCollection";
    
}