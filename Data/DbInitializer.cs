namespace Lab5.Data
{
    public class DbInitializer
    {
        public static void Initialize(PredictionDataContext context)
        {
            context.Database.EnsureCreated();
        }
    }
}