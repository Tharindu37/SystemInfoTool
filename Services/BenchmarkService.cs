using System;
using System.Diagnostics;

namespace SystemInfoTool.Services;

public class BenchmarkService
{
    public int RunCpuBenchmark()
    {
        Stopwatch sw = Stopwatch.StartNew();

        double result = 0;

        for (int i = 1; i < 100000000; i++)
        {
            result += Math.Sqrt(i);
        }

        sw.Stop();

        double seconds = sw.Elapsed.TotalSeconds;

        int score = (int)(10000 / seconds);

        return score;
    }

    public int RunMemoryBenchmark()
    {
        Stopwatch sw = Stopwatch.StartNew();

        byte[] data = new byte[500_000_000];

        for (int i = 0; i < data.Length; i += 1024)
        {
            data[i] = (byte)(i % 255);
        }

        sw.Stop();

        return (int)(10000 / sw.Elapsed.TotalSeconds);
    }

    public int RunDiskBenchmark()
    {
        string tempFile =
            Path.Combine(
                Path.GetTempPath(),
                "benchmark.tmp");

        byte[] data =
            new byte[100 * 1024 * 1024];

        new Random().NextBytes(data);

        Stopwatch sw = Stopwatch.StartNew();

        File.WriteAllBytes(tempFile, data);

        sw.Stop();

        File.Delete(tempFile);

        return (int)(10000 / sw.Elapsed.TotalSeconds);
    }
}