using Task2;

namespace Task2Tests;

[Collection("Server tests")]
public sealed class ServerTests
{
    [Fact]
    public void AddToCount_AddsSpecifiedValue()
    {
        int initialValue = Server.GetCount();

        try
        {
            Server.AddToCount(10);

            Assert.Equal(initialValue + 10, Server.GetCount());
        }
        finally
        {
            RestoreValue(initialValue);
        }
    }

    [Fact]
    public void AddToCount_AllowsNegativeValues()
    {
        int initialValue = Server.GetCount();

        try
        {
            Server.AddToCount(-5);

            Assert.Equal(initialValue - 5, Server.GetCount());
        }
        finally
        {
            RestoreValue(initialValue);
        }
    }

    [Fact]
    public async Task AddToCount_WhenCalledConcurrently_DoesNotLoseUpdates()
    {
        const int writerCount = 16;
        const int additionsPerWriter = 10_000;

        int initialValue = Server.GetCount();

        try
        {
            Task[] writers = Enumerable
                .Range(0, writerCount)
                .Select(_ => Task.Run(() =>
                {
                    for (int i = 0; i < additionsPerWriter; i++)
                    {
                        Server.AddToCount(1);
                    }
                }))
                .ToArray();

            await Task.WhenAll(writers);

            int expectedIncrease = writerCount * additionsPerWriter;

            Assert.Equal(
                initialValue + expectedIncrease,
                Server.GetCount());
        }
        finally
        {
            RestoreValue(initialValue);
        }
    }

    [Fact]
    public async Task GetCount_CanBeCalledConcurrentlyWithWriters()
    {
        const int writerCount = 8;
        const int readerCount = 8;
        const int additionsPerWriter = 5_000;

        int initialValue = Server.GetCount();
        int expectedIncrease = writerCount * additionsPerWriter;

        using var cancellation = new CancellationTokenSource();

        try
        {
            Task[] readers = Enumerable
                .Range(0, readerCount)
                .Select(_ => Task.Run(() =>
                {
                    while (!cancellation.Token.IsCancellationRequested)
                    {
                        int currentValue = Server.GetCount();

                        Assert.InRange(
                            currentValue,
                            initialValue,
                            initialValue + expectedIncrease);
                    }
                }))
                .ToArray();

            Task[] writers = Enumerable
                .Range(0, writerCount)
                .Select(_ => Task.Run(() =>
                {
                    for (int i = 0; i < additionsPerWriter; i++)
                    {
                        Server.AddToCount(1);
                    }
                }))
                .ToArray();

            await Task.WhenAll(writers);

            cancellation.Cancel();
            await Task.WhenAll(readers);

            Assert.Equal(
                initialValue + expectedIncrease,
                Server.GetCount());
        }
        finally
        {
            cancellation.Cancel();
            RestoreValue(initialValue);
        }
    }

    private static void RestoreValue(int initialValue)
    {
        int difference = initialValue - Server.GetCount();
        Server.AddToCount(difference);
    }
}