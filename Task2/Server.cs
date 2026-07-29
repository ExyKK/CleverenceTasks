namespace Task2;

public static class Server
{
    private static readonly ReaderWriterLockSlim CountLock = new();
    private static int _count;

    public static int GetCount()
    {
        CountLock.EnterReadLock();

        try
        {
            return _count;
        }
        finally
        {
            CountLock.ExitReadLock();
        }
    }

    public static void AddToCount(int value)
    {
        CountLock.EnterWriteLock();

        try
        {
            _count = checked(_count + value);
        }
        finally
        {
            CountLock.ExitWriteLock();
        }
    }
}