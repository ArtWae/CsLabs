namespace realtime_monitor;

public class Monitor {
    public const int GRAPHWIDTH = 20;
    private const int CAPACITY = GRAPHWIDTH * 300;
    private int[,] measurements = new int[3, CAPACITY];
    private int nextIndex;
    private int count;

    public void AddMeasurement(double cpu, double memory, double temperature) {
        measurements[0, nextIndex] = Round(cpu);
        measurements[1, nextIndex] = Round(memory);
        measurements[2, nextIndex] = Round(temperature);
        nextIndex = (nextIndex + 1) % CAPACITY;
        count = Math.Min(count + 1, CAPACITY);
    }

    public bool HasMeasurements() {
        return count > 0;
    }

    public int GetCurrent(int metric) {
        return measurements[metric, (nextIndex + CAPACITY - 1) % CAPACITY];
    }

    public int[] GetColumns(int metric, int secondsPerColumn) {
        int sampleCount = Math.Min(count, GRAPHWIDTH * secondsPerColumn);
        int[] columns = new int[(sampleCount + secondsPerColumn - 1) / secondsPerColumn];
        int index = (nextIndex + CAPACITY - sampleCount) % CAPACITY;
        int firstColumnSize = sampleCount - (columns.Length - 1) * secondsPerColumn;

        for (int column = 0; column < columns.Length; column++) {
            int size = column == 0 ? firstColumnSize : secondsPerColumn;
            long sum = 0;
            for (int i = 0; i < size; i++) {
                sum += measurements[metric, index];
                index = (index + 1) % CAPACITY;
            }

            columns[column] = Round((double)sum / size);
        }

        return columns;
    }

    public static string RenderGraph(int[] values) {
        const string levels = "▁▂▃▄▅▆▇█";
        int length = Math.Min(values.Length, GRAPHWIDTH);
        int first = values.Length - length;
        char[] graph = new char[length];

        for (int i = 0; i < length; i++) {
            int value = Math.Clamp(values[first + i], 0, 100);
            int level = Round(value * (levels.Length - 1) / 100.0);
            graph[i] = levels[level];
        }

        return new string(graph).PadLeft(GRAPHWIDTH, '.');
    }

    private static int Round(double value) {
        return (int)Math.Round(value);
    }
}
