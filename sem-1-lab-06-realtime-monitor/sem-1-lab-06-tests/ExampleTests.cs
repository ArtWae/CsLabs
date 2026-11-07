using NUnit.Framework;
using realtime_monitor;

namespace realtime_monitor_tests;

public class MonitorTests {
    [Test]
    public void RenderGraph_HasTwentyColumns() {
        Assert.That(Monitor.RenderGraph(new[] { 0, 50, 100 }).Length, Is.EqualTo(20));
    }

    [Test]
    public void GetColumns_UsesLatestTwentyMeasurementsAtOneSecondScale() {
        Monitor monitor = new Monitor();
        for (int i = 0; i <= 20; i++) {
            monitor.AddMeasurement(i, 0, 0);
        }

        int[] columns = monitor.GetColumns(0, 1);
        Assert.That(columns.Length, Is.EqualTo(20));
        Assert.That(columns[0], Is.EqualTo(1));
        Assert.That(columns[19], Is.EqualTo(20));
    }

    [TestCase(10, 100)]
    [TestCase(60, 33)]
    [TestCase(300, 23)]
    public void GetColumns_AveragesNewestIntervalAcrossBufferWrap(int scale, int expected) {
        Monitor monitor = new Monitor();
        for (int i = 0; i < 6000; i++) {
            int cpu = i >= 5991 ? 100 : 20;
            monitor.AddMeasurement(cpu, 0, 0);
        }

        monitor.AddMeasurement(100, 0, 0);

        int[] columns = monitor.GetColumns(0, scale);
        Assert.That(columns.Length, Is.EqualTo(20));
        Assert.That(columns[0], Is.EqualTo(20));
        Assert.That(columns[19], Is.EqualTo(expected));
        Assert.That(monitor.GetCurrent(0), Is.EqualTo(100));
    }
}
