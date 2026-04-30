using System.Diagnostics;

namespace PrefixSum.Examples;

/// <summary>
/// 效能比較：樸素 O(n·q) vs 前綴和 O(n + q)。
/// 對 N=100,000 隨機陣列發出 Q=10,000 次區間和查詢，量測兩種解法耗時。
/// </summary>
public sealed class BenchmarkDemo : IPrefixSumExample
{
    public string Title => "效能比較：樸素 vs 前綴和";

    public string Description => "以 Stopwatch 量測 N=100,000、Q=10,000 下兩種解法耗時差異。";

    public void Run()
    {
        const int n = 100_000;
        const int q = 10_000;
        const int seed = 42;

        Random rng = new(seed);
        int[] nums = new int[n];
        for (int i = 0; i < n; i++)
        {
            nums[i] = rng.Next(-1000, 1001);
        }

        (int l, int r)[] queries = new (int, int)[q];
        for (int i = 0; i < q; i++)
        {
            int a = rng.Next(0, n);
            int b = rng.Next(0, n);
            queries[i] = a <= b ? (a, b) : (b, a);
        }

        Console.WriteLine($"資料規模： N = {n:N0}，查詢數 Q = {q:N0}，亂數種子 = {seed}");
        Console.WriteLine();

        // 樸素法：每次查詢線性掃過區間
        Stopwatch sw1 = Stopwatch.StartNew();
        long checksumNaive = 0;
        foreach ((int l, int r) in queries)
        {
            long s = 0;
            for (int i = l; i <= r; i++)
            {
                s += nums[i];
            }

            checksumNaive ^= s; // 防止 JIT 優化掉計算
        }
        sw1.Stop();

        // 前綴和：建表後每次查詢 O(1)
        Stopwatch sw2 = Stopwatch.StartNew();
        long[] prefix = PrefixSum1D.BuildPrefix(nums);
        long buildMs = sw2.ElapsedMilliseconds;
        long checksumFast = 0;
        foreach ((int l, int r) in queries)
        {
            checksumFast ^= prefix[r + 1] - prefix[l];
        }
        sw2.Stop();

        Console.WriteLine("│ 解法                    │ 耗時 (ms) │");
        Console.WriteLine("│-------------------------│-----------│");
        Console.WriteLine($"│ 樸素 O(n·q)             │ {sw1.ElapsedMilliseconds,9} │");
        Console.WriteLine($"│ 前綴和 O(n + q)         │ {sw2.ElapsedMilliseconds,9} │  (建表 {buildMs} ms)");
        Console.WriteLine();

        // 校驗兩者結果一致（XOR checksum）
        Console.WriteLine($"結果一致性檢查 (XOR checksum)： {(checksumNaive == checksumFast ? "PASS ✓" : "FAIL ✗")}");

        if (sw1.ElapsedMilliseconds > 0 && sw2.ElapsedMilliseconds > 0)
        {
            double ratio = (double)sw1.ElapsedMilliseconds / sw2.ElapsedMilliseconds;
            Console.WriteLine($"加速比約：{ratio:F1}x");
        }

        Console.WriteLine();
        Console.WriteLine("結論：頻繁查詢場景下，前綴和以 O(n) 預處理換取每次 O(1) 查詢，效益顯著。");
    }
}
