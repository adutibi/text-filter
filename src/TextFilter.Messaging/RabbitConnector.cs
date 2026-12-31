namespace TextFilter.Messaging;

public static class RabbitConnector
{
    public static RabbitBus Connect(string uri, int attempts = 20)
    {
        Exception? last = null;
        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            try
            {
                return new RabbitBus(uri);
            }
            catch (Exception exception)
            {
                last = exception;
                Thread.Sleep(TimeSpan.FromSeconds(Math.Min(attempt, 5)));
            }
        }

        throw new InvalidOperationException("Unable to connect to RabbitMQ.", last);
    }
}
