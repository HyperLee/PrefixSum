namespace PrefixSum.Examples;

/// <summary>
/// 差分陣列 (Difference Array)。
/// <para>差分為前綴和的「逆運算」：對 diff 取前綴和可還原原陣列。
/// 適合「多次區間加值、最後一次查詢」場景，將每次更新從 O(n) 降至 O(1)。</para>
/// <para>定義：<c>diff[0] = nums[0]; diff[i] = nums[i] - nums[i-1]</c>。
/// 區間 [l, r] 加 val：<c>diff[l] += val; diff[r + 1] -= val</c>。</para>
/// </summary>
public sealed class DifferenceArray : IPrefixSumExample
{
    public string Title => "差分陣列 (Difference Array)";

    public string Description => "前綴和的逆運算：以 O(1) 完成區間加值，最後一次 O(n) 還原。";

    /// <summary>由原陣列建立差分陣列，長度為 n+1，最後一格保留作為哨兵以容納 r+1 寫入。</summary>
    public static long[] Build(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        long[] diff = new long[nums.Length + 1];
        if (nums.Length > 0)
        {
            diff[0] = nums[0];
            for (int i = 1; i < nums.Length; i++)
            {
                diff[i] = nums[i] - nums[i - 1];
            }
        }

        return diff;
    }

    /// <summary>對閉區間 [l, r] 加上 <paramref name="val"/>。</summary>
    public static void RangeUpdate(long[] diff, int l, int r, long val)
    {
        ArgumentNullException.ThrowIfNull(diff);
        if (l < 0 || r >= diff.Length - 1 || l > r)
        {
            throw new ArgumentOutOfRangeException(nameof(l), $"非法區間 [{l},{r}]，原陣列長度 {diff.Length - 1}。");
        }

        diff[l] += val;
        diff[r + 1] -= val;
    }

    /// <summary>對差分陣列取前綴和，還原成最終陣列。</summary>
    public static long[] Restore(long[] diff)
    {
        ArgumentNullException.ThrowIfNull(diff);

        int n = diff.Length - 1;
        long[] result = new long[n];
        if (n == 0)
        {
            return result;
        }

        result[0] = diff[0];
        for (int i = 1; i < n; i++)
        {
            result[i] = result[i - 1] + diff[i];
        }

        return result;
    }

    public void Run()
    {
        int[] nums = [1, 2, 3, 4, 5, 6, 7, 8];
        Console.WriteLine($"原始陣列： [{string.Join(", ", nums)}]");

        long[] diff = Build(nums);
        Console.WriteLine($"差分陣列： [{string.Join(", ", diff)}]  (長度 n+1，末尾為哨兵)");
        Console.WriteLine();

        (int l, int r, long val)[] updates =
        [
            (1, 3, 5),   // [1,3] 各加 5
            (0, 5, -2),  // [0,5] 各減 2
            (4, 7, 10),  // [4,7] 各加 10
        ];

        Console.WriteLine("套用區間更新（每次 O(1)）：");
        foreach ((int l, int r, long val) in updates)
        {
            RangeUpdate(diff, l, r, val);
            Console.WriteLine($"  RangeUpdate([{l},{r}], {val:+0;-0}) → diff = [{string.Join(", ", diff)}]");
        }

        long[] restored = Restore(diff);
        Console.WriteLine();
        Console.WriteLine($"還原結果： [{string.Join(", ", restored)}]");
        Console.WriteLine();
        Console.WriteLine("複雜度：每次區間更新 O(1)；最終還原 O(n)。");
        Console.WriteLine("適用：多次區間加值後僅需一次最終結果（如航班預訂統計 LC1109）。");
    }
}
