NewLogger newLogger = new NewLogger();
ILogger loggerAdapter = new LoggerAdapter(newLogger);

DataProcessor.ProcessData(loggerAdapter);