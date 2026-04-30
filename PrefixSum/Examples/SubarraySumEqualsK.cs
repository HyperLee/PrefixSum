namespace PrefixSum.Examples;

/// <summary>
/// 前綴和 + HashMap：求和為 K 的子陣列數量（LeetCode 560）。
/// <para>核心觀念：若 <c>prefix[j] - prefix[i] = k</c>，則 <c>nums[i..j-1]</c> 為合法子陣列。
/// 一邊掃陣列維持累積和 <c>currSum</c>，查 <c>currSum - k</c> 是否曾出現，將 O(n²) 降至 O(n)。</para>
/// </summary>
public sealed class SubarraySumEqualsK : IPrefixSumExample
{
    public string Title => "前綴和 + HashMap（子陣列和等於 K）";

    public string Description => "以前綴和差查 HashMap 計數，O(n) 解 LeetCode 560。";

    /// <summary>計算和等於 <paramref name="k"/> 的連續子陣列數量。</summary>
    /// <param name="nums">整數陣列（可含負數）。</param>
    /// <param name="k">目標和。</param>
    /// <returns>符合條件的子陣列數量。</returns>
    public static int CountSubarraysWithSum(int[] nums, int k)
    {
        ArgumentNullException.ThrowIfNull(nums);

        // counts[s] = 出現過 s 為前綴和的次數；初始放入 0:1 處理「從首格起算」的情況。
        Dictionary<long, int> counts = new() { [0] = 1 };
        long currSum = 0;
        int answer = 0;

        foreach (int x in nums)
        {
            currSum += x;
            if (counts.TryGetValue(currSum - k, out int c))
            {
                answer += c;
            }

            counts[currSum] = counts.GetValueOrDefault(currSum) + 1;
        }

        return answer;
    }

    public void Run()
    {
        DemoOne([1, 1, 1], 2);
        Console.WriteLine();
        DemoOne([1, -1, 5, -2, 3], 3);
        Console.WriteLine();
        DemoOne([3, 4, 7, 2, -3, 1, 4, 2], 7);

        Console.WriteLine();
        Console.WriteLine("複雜度：時間 O(n)、空間 O(n)。");
        Console.WriteLine("關鍵：counts[0]=1 處理整段前綴本身就等於 k 的情況。");
    }

    private static void DemoOne(int[] nums, int k)
    {
        Console.WriteLine($"輸入 nums = [{string.Join(", ", nums)}], k = {k}");

        Dictionary<long, int> counts = new() { [0] = 1 };
        long currSum = 0;
        int answer = 0;

        Console.WriteLine("│ i │ x   │ currSum │ 查 currSum - k │ 加 │ 累計 │");
        Console.WriteLine("│---│-----│---------│----------------│----│------│");
        for (int i = 0; i < nums.Length; i++)
        {
            currSum += nums[i];
            int add = counts.GetValueOrDefault(currSum - k);
            answer += add;
            counts[currSum] = counts.GetValueOrDefault(currSum) + 1;
            Console.WriteLine($"│ {i} │ {nums[i],3} │ {currSum,7} │ {(currSum - k),14} │ {add,2} │ {answer,4} │");
        }

        Console.WriteLine($"答案：{answer} 組子陣列。");
    }
}
