namespace RestaurantManagementSystem.Patterns;

public class RestaurantSettings
{
    private static RestaurantSettings instance;
    private static readonly object lockObject = new object();

    private RestaurantSettings()
    {
        
    }

    public static RestaurantSettings GetInstance()
    {
        lock (lockObject)
        {
            if (instance == null)
            {
                instance = new RestaurantSettings();
            }
        }
        return instance;
    }
}