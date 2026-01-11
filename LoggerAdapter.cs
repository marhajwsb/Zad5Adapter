public class LoggerAdapter : ILogger
{
    private readonly NewLogger _newLogger;

    public LoggerAdapter(NewLogger newLogger)
    {
        _newLogger = newLogger;
    }

    public void Log(string message)
    {
        _newLogger.WriteLog(message);
    }
}
