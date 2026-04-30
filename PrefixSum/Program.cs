using System.Text;
using PrefixSum.Examples;

namespace PrefixSum;

/// <summary>
/// 前綴和教學專案的進入點。
/// 啟動後顯示主選單，使用者可依編號挑選不同前綴和主題的範例執行。
/// </summary>
internal static class Program
{
    private static void Main()
    {
        // Windows Console 預設多為 Big5 / 系統碼頁，將輸出設為 UTF-8 以正確顯示繁中與框線。
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch (IOException)
        {
            // 部分受限環境（如重導輸出）不支援切換編碼，直接忽略。
        }

        IPrefixSumExample[] examples =
        [
            new PrefixSum1D(),
            new PrefixSum2D(),
            new DifferenceArray(),
            new SubarraySumEqualsK(),
            new XorPrefix(),
            new PrefixMod(),
            new BenchmarkDemo(),
        ];

        while (true)
        {
            ShowMenu(examples);
            Console.Write("請輸入選項 (0/q 離開)：");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) || input.Equals("q", StringComparison.OrdinalIgnoreCase) || input == "0")
            {
                Console.WriteLine("再見！");
                return;
            }

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > examples.Length)
            {
                Console.WriteLine($"⚠ 無效選項：'{input}'。請輸入 1 ~ {examples.Length}，或 0/q 離開。");
                Console.WriteLine();
                continue;
            }

            IPrefixSumExample selected = examples[choice - 1];
            RunSafely(selected);

            Console.WriteLine();
            Console.Write("按 Enter 鍵回到主選單...");
            Console.ReadLine();
        }
    }

    private static void ShowMenu(IPrefixSumExample[] examples)
    {
        Console.WriteLine();
        Console.WriteLine("================================================================");
        Console.WriteLine("           前綴和 (Prefix Sum) 演算法教學 — 範例選單");
        Console.WriteLine("================================================================");
        for (int i = 0; i < examples.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {examples[i].Title}");
            Console.WriteLine($"      └─ {examples[i].Description}");
        }
        Console.WriteLine("  0. 離開");
        Console.WriteLine("================================================================");
    }

    private static void RunSafely(IPrefixSumExample example)
    {
        Console.WriteLine();
        Console.WriteLine($"───── ▶ {example.Title} ─────");
        Console.WriteLine(example.Description);
        Console.WriteLine();

        try
        {
            example.Run();
        }
        catch (Exception ex)
        {
            // 統一捕獲以避免單一範例的例外炸掉整個程式選單。
            Console.WriteLine($"⚠ 範例執行過程發生例外：{ex.GetType().Name}: {ex.Message}");
        }
    }
}
