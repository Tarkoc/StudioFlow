using StudioFlow.Data;

namespace StudioFlow.Services;

public class DatabaseService
{
    public void TestConnection()
    {
        using var db = new StudioFlowDbContext();

        db.Database.CanConnect();
    }
}