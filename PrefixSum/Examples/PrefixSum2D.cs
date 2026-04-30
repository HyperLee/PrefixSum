namespace PrefixSum.Examples;

/// <summary>
/// 二維前綴和 (2D Prefix Sum)。
/// <para>定義 <c>prefix[i + 1, j + 1] = matrix[i, j] + prefix[i, j + 1] + prefix[i + 1, j] - prefix[i, j]</c>。</para>
/// <para>區域和（左上 (r1,c1)、右下 (r2,c2)，含端點）：
/// <c>prefix[r2+1, c2+1] - prefix[r1, c2+1] - prefix[r2+1, c1] + prefix[r1, c1]</c>（容斥原理）。</para>
/// 複雜度：建表 O(m·n)，查詢 O(1)，空間 O(m·n)。
/// </summary>
public sealed class PrefixSum2D : IPrefixSumExample
{
    public string Title => "2D 二維前綴和（矩陣區域和）";

    public string Description => "以容斥原理建立二維前綴和，查詢任意子矩陣總和為 O(1)。";

    /// <summary>建立二維前綴和。回傳尺寸為 (m+1) × (n+1)，邊界補 0 以簡化容斥。</summary>
    public static long[,] Build(int[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        int m = matrix.GetLength(0);
        int n = matrix.GetLength(1);
        long[,] prefix = new long[m + 1, n + 1];

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                // 容斥：當前格子 = 上方累計 + 左方累計 - 重疊區 + 自身
                prefix[i + 1, j + 1] = prefix[i, j + 1] + prefix[i + 1, j] - prefix[i, j] + matrix[i, j];
            }
        }

        return prefix;
    }

    /// <summary>查詢左上 (r1,c1)、右下 (r2,c2) 的子矩陣總和（含端點）。</summary>
    public static long RegionSum(long[,] prefix, int r1, int c1, int r2, int c2)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        if (r1 > r2 || c1 > c2)
        {
            throw new ArgumentOutOfRangeException(nameof(r1), "左上座標不可大於右下。");
        }

        return prefix[r2 + 1, c2 + 1] - prefix[r1, c2 + 1] - prefix[r2 + 1, c1] + prefix[r1, c1];
    }

    public void Run()
    {
        int[,] matrix =
        {
            { 3, 0, 1, 4, 2 },
            { 5, 6, 3, 2, 1 },
            { 1, 2, 0, 1, 5 },
            { 4, 1, 0, 1, 7 },
        };

        Console.WriteLine("原始矩陣：");
        PrintMatrix(matrix);

        long[,] prefix = Build(matrix);
        Console.WriteLine();
        Console.WriteLine("二維前綴和（含 0 邊界）：");
        PrintPrefix(prefix);

        (int r1, int c1, int r2, int c2)[] queries =
        [
            (0, 0, 1, 2), // 左上 2x3
            (1, 1, 2, 3), // 中央 2x3
            (2, 1, 3, 4), // 下方 2x4
            (0, 0, 3, 4), // 全矩陣
        ];

        Console.WriteLine();
        Console.WriteLine("子矩陣區域和查詢：");
        foreach ((int r1, int c1, int r2, int c2) in queries)
        {
            long s = RegionSum(prefix, r1, c1, r2, c2);
            Console.WriteLine($"  RegionSum[({r1},{c1}) → ({r2},{c2})] = {s}");
        }

        Console.WriteLine();
        Console.WriteLine("公式：S = P[r2+1, c2+1] - P[r1, c2+1] - P[r2+1, c1] + P[r1, c1]");
        Console.WriteLine("複雜度：建表 O(m·n)、查詢 O(1)。");
    }

    private static void PrintMatrix(int[,] matrix)
    {
        int m = matrix.GetLength(0);
        int n = matrix.GetLength(1);
        for (int i = 0; i < m; i++)
        {
            Console.Write("  [");
            for (int j = 0; j < n; j++)
            {
                Console.Write($"{matrix[i, j],3}");
                if (j < n - 1)
                {
                    Console.Write(",");
                }
            }
            Console.WriteLine(" ]");
        }
    }

    private static void PrintPrefix(long[,] prefix)
    {
        int m = prefix.GetLength(0);
        int n = prefix.GetLength(1);
        for (int i = 0; i < m; i++)
        {
            Console.Write("  [");
            for (int j = 0; j < n; j++)
            {
                Console.Write($"{prefix[i, j],4}");
                if (j < n - 1)
                {
                    Console.Write(",");
                }
            }
            Console.WriteLine(" ]");
        }
    }
}
