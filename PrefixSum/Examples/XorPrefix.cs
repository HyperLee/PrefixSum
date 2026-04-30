namespace PrefixSum.Examples;

/// <summary>
/// 前綴異或和 (XOR Prefix)。
/// <para>由於 XOR 滿足 <c>a^a = 0</c> 與結合律，「前綴和」概念可直接套用：
/// <c>xp[i] = nums[0] ^ ... ^ nums[i-1]</c>，
/// 區間 XOR <c>nums[l] ^ ... ^ nums[r] = xp[r+1] ^ xp[l]</c>。</para>
/// </summary>
public sealed class XorPrefix : IPrefixSumExample
{
    public string Title => "前綴異或和 (XOR Prefix)";

    public string Description => "XOR 滿足自反性與結合律，可借用前綴和概念以 O(1) 查區間 XOR。";

    /// <summary>建立前綴 XOR 陣列，長度 n+1，<c>xp[0] = 0</c>。</summary>
    public static int[] BuildXorPrefix(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        int[] xp = new int[nums.Length + 1];
        for (int i = 0; i < nums.Length; i++)
        {
            xp[i + 1] = xp[i] ^ nums[i];
        }

        return xp;
    }

    /// <summary>查詢閉區間 [l, r] 的 XOR。</summary>
    public static int RangeXor(int[] xp, int l, int r)
    {
        ArgumentNullException.ThrowIfNull(xp);
        if (l < 0 || r >= xp.Length - 1 || l > r)
        {
            throw new ArgumentOutOfRangeException(nameof(l));
        }

        return xp[r + 1] ^ xp[l];
    }

    /// <summary>計算 XOR 等於 <paramref name="k"/> 的連續子陣列數量（HashMap 解法）。</summary>
    public static int CountSubarraysWithXor(int[] nums, int k)
    {
        ArgumentNullException.ThrowIfNull(nums);

        Dictionary<int, int> counts = new() { [0] = 1 };
        int currXor = 0;
        int answer = 0;

        foreach (int x in nums)
        {
            currXor ^= x;
            // 若 currXor ^ prev = k，則 prev = currXor ^ k
            if (counts.TryGetValue(currXor ^ k, out int c))
            {
                answer += c;
            }

            counts[currXor] = counts.GetValueOrDefault(currXor) + 1;
        }

        return answer;
    }

    public void Run()
    {
        int[] nums = [4, 2, 2, 6, 4];
        int[] xp = BuildXorPrefix(nums);

        Console.WriteLine($"輸入：nums = [{string.Join(", ", nums)}]");
        Console.WriteLine($"前綴 XOR：xp = [{string.Join(", ", xp)}]");
        Console.WriteLine();

        (int l, int r)[] queries = [(0, 1), (1, 3), (2, 4), (0, 4)];
        Console.WriteLine("│ 區間   │ 公式 xp[r+1] ^ xp[l] │ 結果 │");
        Console.WriteLine("│--------│----------------------│------│");
        foreach ((int l, int r) in queries)
        {
            int x = RangeXor(xp, l, r);
            Console.WriteLine($"│ [{l},{r}]  │ {xp[r + 1]} ^ {xp[l]}                │ {x,4} │");
        }

        Console.WriteLine();
        int k = 6;
        int count = CountSubarraysWithXor(nums, k);
        Console.WriteLine($"進階：XOR = {k} 的子陣列數量 = {count}（HashMap 解法）。");

        Console.WriteLine();
        Console.WriteLine("關鍵性質：a ^ a = 0；a ^ 0 = a；XOR 具結合律。");
        Console.WriteLine("複雜度：建表 O(n)、區間 XOR 查詢 O(1)。");
    }
}
