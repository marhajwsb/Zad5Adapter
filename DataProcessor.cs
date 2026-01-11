public class DataProcessor
{
    public static void ProcessData(ILogger logger)
    {
        logger.Log("Rozpoczęto przetwarzanie danych");
        logger.Log("Przetwarzanie w toku...");
        logger.Log("Zakończono przetwarzanie danych");
    }
}