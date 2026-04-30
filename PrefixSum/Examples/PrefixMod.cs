namespace PrefixSum.Examples;

/// <summary>
/// 模運算前綴和 (Prefix Mod)：可被 K 整除的子陣列數量（LeetCode 974）。
/// <para>同餘原理：若 <c>prefix[j] ≡ prefix[i] (mod k)</c>，則 <c>(prefix[j] - prefix[i])</c> 可被 k 整除，
/// 即區間 <c>nums[i..j-1]</c> 之和為 k 的倍數。掃過程中以 HashMap 計數每個餘數的出現次數。</para>
/// <para>注意：C# 的 <c>%</c> 對負數會回傳負餘數，需以 <c>((x % k) + k) % k</c> 正規化。</para>
/// </summary>
public sealed class PrefixMod : IPrefixSumExample
{
    public string Title => "模運算前綴和 (Prefix Mod)";

    public string Description => "利用同餘性質計算可被 K 整除的子陣列數量（LC974）。";

    /// <summary>計算和可被 <paramref name="k"/> 整除的連續子陣列數量。</summary>
    public static int CountSubarraysDivisibleByK(int[] nums, int k)
    {
        ArgumentNullException.ThrowIfNull(nums);
        if (k == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(k), "k 不可為 0。");
        }

        int absK = Math.Abs(k);
        // counts[r] = 累積和 mod k 為 r 的出現次數；初始 0:1 處理「從頭到此即可整除」情況。
        int[] counts = new int[absK];
        counts[0] = 1;
        long currSum = 0;
        int answer = 0;

        foreach (int x in nums)
        {
            currSum += x;
            int mod = (int)(((currSum % absK) + absK) % absK);
            answer += counts[mod];
            counts[mod]++;
        }

        return answer;
    }

    public void Run()
    {
        DemoOne([4, 5, 0, -2, -3, 1], 5); // LC974 範例答案 7
        Console.WriteLine();
        DemoOne([5], 9); // 答案 0
        Console.WriteLine();
        DemoOne([-1, 2, 9], 2); // 包含負數測試

        Console.WriteLine();
        Console.WriteLine("關鍵：負數取模需 ((x % k) + k) % k 正規化到 [0, k)。");
        Console.WriteLine("複雜度：時間 O(n)、空間 O(k)。");
    }

    private static void DemoOne(int[] nums, int k)
    {
        Console.WriteLine($"輸入 nums = [{string.Join(", ", nums)}], k = {k}");

        int absK = Math.Abs(k);
        int[] counts = new int[absK];
        counts[0] = 1;
        long currSum = 0;
        int answer = 0;

        Console.WriteLine("│ i │ x   │ currSum │ mod │ 加 │ 累計 │");
        Console.WriteLine("│---│-----│---------│-----│----│------│");
        for (int i = 0; i < nums.Length; i++)
        {
            currSum += nums[i];
            int mod = (int)(((currSum % absK) + absK) % absK);
            int add = counts[mod];
            answer += add;
            counts[mod]++;
            Console.WriteLine($"│ {i} │ {nums[i],3} │ {currSum,7} │ {mod,3} │ {add,2} │ {answer,4} │");
        }

        Console.WriteLine($"答案：{answer} 組子陣列可被 {k} 整除。");
    }
}
