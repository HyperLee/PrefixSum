namespace PrefixSum.Examples;

/// <summary>
/// 一維前綴和 (1D Prefix Sum)。
/// <para>建立 <c>prefix[i] = nums[0] + nums[1] + ... + nums[i-1]</c>，
/// 任意區間和 <c>sum(l, r) = prefix[r + 1] - prefix[l]</c>，查詢時間 O(1)。</para>
/// 複雜度：建表 O(n)，查詢 O(1)，空間 O(n)。
/// </summary>
/// <example>
/// <code>
/// int[] nums = [3, 1, 4, 1, 5, 9, 2, 6];
/// long[] prefix = PrefixSum1D.BuildPrefix(nums);
/// long s = PrefixSum1D.RangeSum(prefix, 2, 5); // = 4 + 1 + 5 + 9 = 19
/// </code>
/// </example>
public sealed class PrefixSum1D : IPrefixSumExample
{
    public string Title => "1D 一維前綴和（基礎）";

    public string Description => "建立前綴和陣列，任意區間和查詢從 O(n) 降至 O(1)。";

    /// <summary>建立一維前綴和陣列。長度為 <c>nums.Length + 1</c>，<c>prefix[0] = 0</c>。</summary>
    /// <param name="nums">輸入整數陣列，不可為 <c>null</c>。</param>
    /// <returns>長度 n+1 的前綴和陣列（<c>long</c> 以防溢位）。</returns>
    /// <exception cref="ArgumentNullException">當 <paramref name="nums"/> 為 <c>null</c>。</exception>
    public static long[] BuildPrefix(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        long[] prefix = new long[nums.Length + 1];
        for (int i = 0; i < nums.Length; i++)
        {
            prefix[i + 1] = prefix[i] + nums[i];
        }

        return prefix;
    }

    /// <summary>以前綴和陣列查詢閉區間 <c>[l, r]</c> 的總和。</summary>
    /// <param name="prefix">由 <see cref="BuildPrefix"/> 產生的前綴和陣列。</param>
    /// <param name="l">區間左端點（含），對應原陣列索引。</param>
    /// <param name="r">區間右端點（含），對應原陣列索引。</param>
    /// <returns>區間和 <c>nums[l] + ... + nums[r]</c>。</returns>
    /// <exception cref="ArgumentOutOfRangeException">當索引越界或 <c>l &gt; r</c>。</exception>
    public static long RangeSum(long[] prefix, int l, int r)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        if (l < 0 || r >= prefix.Length - 1 || l > r)
        {
            throw new ArgumentOutOfRangeException(nameof(l), $"非法區間 [{l},{r}]，原陣列長度 {prefix.Length - 1}。");
        }

        return prefix[r + 1] - prefix[l];
    }

    /// <summary>樸素法：每次查詢 O(n) 直接累加，作為對照組。</summary>
    public static long NaiveRangeSum(int[] nums, int l, int r)
    {
        long sum = 0;
        for (int i = l; i <= r; i++)
        {
            sum += nums[i];
        }

        return sum;
    }

    public void Run()
    {
        int[] nums = [3, 1, 4, 1, 5, 9, 2, 6, 5, 3];
        long[] prefix = BuildPrefix(nums);

        Console.WriteLine($"原始陣列 nums = [{string.Join(", ", nums)}]");
        Console.WriteLine($"前綴和   prefix = [{string.Join(", ", prefix)}]");
        Console.WriteLine("公式： sum(l, r) = prefix[r + 1] - prefix[l]");
        Console.WriteLine();

        (int l, int r)[] queries = [(0, 2), (2, 5), (4, 9), (7, 7)];
        Console.WriteLine("│ 區間 [l, r] │ 樸素 O(n) │ 前綴和 O(1)        │ 結果 │");
        Console.WriteLine("│-------------│-----------│--------------------│------│");
        foreach ((int l, int r) in queries)
        {
            long naive = NaiveRangeSum(nums, l, r);
            long fast = RangeSum(prefix, l, r);
            Console.WriteLine($"│ [{l}, {r}]      │ {naive,9} │ prefix[{r + 1}] - prefix[{l}] │ {fast,4} │");
        }

        Console.WriteLine();
        Console.WriteLine("複雜度：建表 O(n)、單次查詢 O(1)、空間 O(n)。");
        Console.WriteLine("提示：使用 long 累加避免大量正整數溢位。");
    }
}
