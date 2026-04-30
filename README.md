# 前綴和 (Prefix Sum) 演算法教學

> 一個以 .NET 10 / C# 14 撰寫的演算法教學專案，深入介紹「前綴和 (Prefix Sum)」家族技巧。
> 內含 7 個可互動執行的範例與對應 LeetCode 推薦題目，協助理解原理、複雜度與應用場景。

---

## 目錄

- [專案簡介](#專案簡介)
- [什麼是前綴和](#什麼是前綴和)
- [核心公式與推導](#核心公式與推導)
- [複雜度分析](#複雜度分析)
- [使用說明](#使用說明)
- [各主題說明](#各主題說明)
  - [1D 一維前綴和](#1-1d-一維前綴和)
  - [2D 二維前綴和](#2-2d-二維前綴和)
  - [差分陣列](#3-差分陣列-difference-array)
  - [前綴和 + HashMap](#4-前綴和--hashmap)
  - [前綴異或和](#5-前綴異或和-xor-prefix)
  - [模運算前綴和](#6-模運算前綴和-prefix-mod)
  - [效能比較 Benchmark](#7-效能比較-benchmark)
- [常見陷阱](#常見陷阱)
- [LeetCode 推薦題目](#leetcode-推薦題目)
- [延伸閱讀](#延伸閱讀)
- [專案結構](#專案結構)

---

## 專案簡介

**前綴和 (Prefix Sum)** 是一種高效的演算法技巧，用於快速查詢陣列中「連續區間」的總和。
透過 \(O(n)\) 預處理建立一個前綴和陣列，能將任意區間的求和查詢從 \(O(n)\) 降至 \(O(1)\)。
這是在「頻繁查詢區間和」情境下，以**空間換取時間**的經典策略。

本專案以 Console 互動選單呈現 7 個主題範例，每個範例包含完整推導步驟、程式碼註解、Console 輸出與複雜度分析。

---

## 什麼是前綴和

直觀比喻：想像你站在收銀台前，要不停地被問「第 3 件到第 7 件商品總共多少錢？」。
每次重新加總很慢，但若你預先把「從第 1 件累積到第 i 件的小計」全部記下來，
任意區間和就只是「兩個小計相減」，瞬間完成。

數學定義（一維）：

$$\text{prefix}[0] = 0,\quad \text{prefix}[i] = \sum_{k=0}^{i-1} \text{nums}[k]$$

則任意閉區間 \([l, r]\) 的和：

$$\text{sum}(l, r) = \text{prefix}[r+1] - \text{prefix}[l]$$

---

## 核心公式與推導

### 一維（1D）

```
索引：       0    1    2    3    4    5
nums  =  [  3,   1,   4,   1,   5,   9 ]
prefix= [0,  3,   4,   8,   9,  14,  23 ]
            ↑                   ↑
          prefix[1]          prefix[5]

sum(2,4) = nums[2]+nums[3]+nums[4]
         = prefix[5] - prefix[2]
         =     14    -    4    = 10
```

### 二維（2D）—— 容斥原理

二維前綴和 \(P[i+1, j+1]\) 表示「左上角 (0,0) 到 (i,j) 的子矩陣總和」。

```
   左上 (r1,c1)            右下 (r2,c2)
        ┌────────────────────┐
        │                    │
        │       目標子矩陣      │
        │                    │
        └────────────────────┘

S = P[r2+1, c2+1] − P[r1, c2+1] − P[r2+1, c1] + P[r1, c1]
       (大區)        (扣上方)        (扣左方)     (補回重疊)
```

---

## 複雜度分析

| 主題 | 預處理 | 單次查詢 | 單次更新 | 空間 |
|------|:------:|:--------:|:--------:|:----:|
| 1D 前綴和 | O(n) | O(1) | — | O(n) |
| 2D 前綴和 | O(m·n) | O(1) | — | O(m·n) |
| 差分陣列 | O(n) | O(n)（還原一次） | **O(1)** | O(n) |
| 前綴和 + HashMap (LC560) | — | — | — | O(n) 時間、O(n) 空間 |
| 前綴 XOR | O(n) | O(1) | — | O(n) |
| 模運算前綴和 (LC974) | — | — | — | O(n) 時間、O(k) 空間 |

**樸素 vs 前綴和（q 次區間和查詢）**：O(n·q) → **O(n + q)**。

---

## 使用說明

### 環境需求

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)（C# 14）
- Windows / macOS / Linux 任一終端機（建議使用支援 UTF-8 的終端）

### 執行

```bash
# 在儲存庫根目錄下執行
dotnet run --project PrefixSum
```

### 互動選單示意

```
================================================================
           前綴和 (Prefix Sum) 演算法教學 — 範例選單
================================================================
  1. 1D 一維前綴和（基礎）
      └─ 建立前綴和陣列，任意區間和查詢從 O(n) 降至 O(1)。
  2. 2D 二維前綴和（矩陣區域和）
      └─ 以容斥原理建立二維前綴和，查詢任意子矩陣總和為 O(1)。
  3. 差分陣列 (Difference Array)
      └─ 前綴和的逆運算：以 O(1) 完成區間加值，最後一次 O(n) 還原。
  4. 前綴和 + HashMap（子陣列和等於 K）
      └─ 以前綴和差查 HashMap 計數，O(n) 解 LeetCode 560。
  5. 前綴異或和 (XOR Prefix)
      └─ XOR 滿足自反性與結合律，可借用前綴和概念以 O(1) 查區間 XOR。
  6. 模運算前綴和 (Prefix Mod)
      └─ 利用同餘性質計算可被 K 整除的子陣列數量（LC974）。
  7. 效能比較：樸素 vs 前綴和
      └─ 以 Stopwatch 量測 N=100,000、Q=10,000 下兩種解法耗時差異。
  0. 離開
================================================================
請輸入選項 (0/q 離開)：
```

> 在 Windows 若終端顯示為亂碼，可先執行 `chcp 65001` 切換到 UTF-8 碼頁。

---

## 各主題說明

### 1. 1D 一維前綴和

**何時使用**：需多次查詢「靜態陣列」的任意區間和。

```csharp
long[] prefix = PrefixSum1D.BuildPrefix(nums);
long s = PrefixSum1D.RangeSum(prefix, l, r); // O(1)
```

**範例**：`nums = [3, 1, 4, 1, 5]`，查 `[1, 3]` 的和 → `prefix[4] - prefix[1] = 9 - 3 = 6`。

---

### 2. 2D 二維前綴和

**何時使用**：對靜態二維矩陣多次查詢任意子矩陣總和（影像處理、地圖統計）。

```csharp
long[,] P = PrefixSum2D.Build(matrix);
long region = PrefixSum2D.RegionSum(P, r1, c1, r2, c2); // O(1)
```

**關鍵**：以 `(m+1)×(n+1)` 表配 0 邊界，省去判斷越界的分支。

---

### 3. 差分陣列 (Difference Array)

**何時使用**：對陣列做大量「區間加值」，最後才查詢結果。

```csharp
long[] diff = DifferenceArray.Build(nums);
DifferenceArray.RangeUpdate(diff, l, r, val); // O(1) 多次
long[] result = DifferenceArray.Restore(diff); // 最後一次 O(n) 還原
```

**範例**：航班預訂統計（LC1109），把每段「起訖航班 + 票數」轉為 `diff[l] += seats; diff[r+1] -= seats`，最後一次前綴和還原。

---

### 4. 前綴和 + HashMap

**何時使用**：問「**有幾個** / **是否存在** 連續子陣列滿足某種累積和條件」。

```csharp
int answer = SubarraySumEqualsK.CountSubarraysWithSum(nums, k);
```

**核心想法**：若 `prefix[j] - prefix[i] = k`，則 `nums[i..j-1]` 為合法子陣列。
邊掃邊把走過的 `prefix` 計數放進 `Dictionary<long,int>`，每步以 `currSum - k` 反查。

**坑**：必須初始放入 `counts[0] = 1`，以涵蓋「整段前綴本身就等於 k」的情況。

---

### 5. 前綴異或和 (XOR Prefix)

**何時使用**：查詢「區間 XOR」或「XOR 等於某值的子陣列數」。

XOR 的性質 `a ^ a = 0`、`a ^ 0 = a` 與結合律，使其完美套用前綴和模型：

```csharp
int[] xp = XorPrefix.BuildXorPrefix(nums);
int x = XorPrefix.RangeXor(xp, l, r);                // = xp[r+1] ^ xp[l]
int cnt = XorPrefix.CountSubarraysWithXor(nums, k);  // HashMap 解
```

---

### 6. 模運算前綴和 (Prefix Mod)

**何時使用**：問「**有幾個** 連續子陣列其和能被 K 整除」（LC974）。

**核心**：兩個前綴和對 \(k\) 同餘 ⇔ 其差可被 \(k\) 整除。

```csharp
int cnt = PrefixMod.CountSubarraysDivisibleByK(nums, k);
```

**坑**：C# `%` 對負數會回傳負餘數，必須以 `((x % k) + k) % k` 正規化到 `[0, k)`。

---

### 7. 效能比較 Benchmark

對 `N=100,000` 隨機陣列發出 `Q=10,000` 次區間查詢，比較：

- 樸素 O(n·q)：每次線性累加。
- 前綴和 O(n + q)：建表 + 每次 O(1) 查詢。

並以 XOR checksum 校驗兩者結果一致。

---

## 常見陷阱

1. **Off-by-one**：`prefix` 長度為 `n + 1`，`prefix[0] = 0`。`sum(l, r) = prefix[r + 1] - prefix[l]`，注意 `r + 1` 而非 `r`。
2. **整數溢位**：累加時務必使用 `long`（XOR 例外，使用 `int`/`long` 對應原型別即可）。
3. **負數取模**：C# 中 `(-7) % 5 == -2`；正規化用 `((x % k) + k) % k`。
4. **差分陣列越界**：`diff` 長度需 `n + 1`，以容納 `diff[r + 1] -= val`。
5. **HashMap 初值**：`counts[0] = 1` 必須初始化，否則會漏掉「從首格起算」的子陣列。
6. **二維容斥**：減完上方與左方後要「補回」重疊的左上角，否則重複扣除。

---

## LeetCode 推薦題目

> 難度標示：🟢 Easy / 🟡 Medium / 🔴 Hard

### 1D 一維前綴和

| # | 題目 | 難度 | 解法提示 |
|---|------|------|----------|
| 303 | [Range Sum Query - Immutable](https://leetcode.com/problems/range-sum-query-immutable/) | 🟢 | 直接前綴和 |
| 724 | [Find Pivot Index](https://leetcode.com/problems/find-pivot-index/) | 🟢 | 左和 = 總和 − 左和 − nums[i] |
| 1480 | [Running Sum of 1d Array](https://leetcode.com/problems/running-sum-of-1d-array/) | 🟢 | 原地累加 |

### 2D 二維前綴和

| # | 題目 | 難度 | 解法提示 |
|---|------|------|----------|
| 304 | [Range Sum Query 2D - Immutable](https://leetcode.com/problems/range-sum-query-2d-immutable/) | 🟡 | 二維前綴 + 容斥 |
| 1314 | [Matrix Block Sum](https://leetcode.com/problems/matrix-block-sum/) | 🟡 | 對每格查 (i±k, j±k) 範圍 |

### 差分陣列

| # | 題目 | 難度 | 解法提示 |
|---|------|------|----------|
| 1109 | [Corporate Flight Bookings](https://leetcode.com/problems/corporate-flight-bookings/) | 🟡 | 經典差分陣列 |
| 1854 | [Maximum Population Year](https://leetcode.com/problems/maximum-population-year/) | 🟢 | 差分 + 掃描 |
| 2381 | [Shifting Letters II](https://leetcode.com/problems/shifting-letters-ii/) | 🟡 | 差分標記方向 |

### 前綴和 + HashMap

| # | 題目 | 難度 | 解法提示 |
|---|------|------|----------|
| 560 | [Subarray Sum Equals K](https://leetcode.com/problems/subarray-sum-equals-k/) | 🟡 | counts[currSum − k] |
| 523 | [Continuous Subarray Sum](https://leetcode.com/problems/continuous-subarray-sum/) | 🟡 | 前綴和 mod k |
| 525 | [Contiguous Array](https://leetcode.com/problems/contiguous-array/) | 🟡 | 0→−1，再求和 = 0 |
| 930 | [Binary Subarrays With Sum](https://leetcode.com/problems/binary-subarrays-with-sum/) | 🟡 | 同 LC560 |

### 前綴異或和

| # | 題目 | 難度 | 解法提示 |
|---|------|------|----------|
| 1310 | [XOR Queries of a Subarray](https://leetcode.com/problems/xor-queries-of-a-subarray/) | 🟡 | 直接前綴 XOR |
| 1442 | [Count Triplets...XOR](https://leetcode.com/problems/count-triplets-that-can-form-two-arrays-of-equal-xor/) | 🟡 | 區間 XOR = 0 ⇔ 任意切點都成立 |
| 1734 | [Decode XORed Permutation](https://leetcode.com/problems/decode-xored-permutation/) | 🟡 | XOR 推導 |

### 模運算前綴和

| # | 題目 | 難度 | 解法提示 |
|---|------|------|----------|
| 974 | [Subarray Sums Divisible by K](https://leetcode.com/problems/subarray-sums-divisible-by-k/) | 🟡 | 同餘計數 |
| 1590 | [Make Sum Divisible by P](https://leetcode.com/problems/make-sum-divisible-by-p/) | 🟡 | 找最短「同餘」子陣列移除 |

---

## 延伸閱讀

當前綴和不再夠用時（例如「動態更新單點 + 查區間和」），可進一步學習：

- **Fenwick Tree / Binary Indexed Tree (BIT)**：單點更新 O(log n)、前綴查詢 O(log n)。
- **Segment Tree**：支援更彈性的區間操作（max/min/sum/lazy 標記）。
- **Sparse Table**：靜態陣列上的 RMQ，預處理 O(n log n)、查詢 O(1)。
- **Mo's Algorithm**：離線區間查詢，借助分塊降低重排成本。

| 操作需求 | 推薦結構 |
|----------|---------|
| 靜態陣列、區間和查詢多 | **前綴和** |
| 多次區間加值、最後查結果 | **差分陣列** |
| 動態單點更新 + 區間和查詢 | Fenwick / Segment Tree |
| 動態區間加值 + 區間和查詢 | Segment Tree（含 Lazy） |

---

## 專案結構

```
PrefixSum/
├─ PrefixSum.slnx
├─ README.md
└─ PrefixSum/
   ├─ PrefixSum.csproj
   ├─ Program.cs                  # 互動選單入口
   ├─ IPrefixSumExample.cs        # 範例介面
   └─ Examples/
      ├─ PrefixSum1D.cs           # 一維前綴和
      ├─ PrefixSum2D.cs           # 二維前綴和
      ├─ DifferenceArray.cs       # 差分陣列
      ├─ SubarraySumEqualsK.cs    # 前綴和 + HashMap (LC560)
      ├─ XorPrefix.cs             # 前綴異或和
      ├─ PrefixMod.cs             # 模運算前綴和 (LC974)
      └─ BenchmarkDemo.cs         # 效能比較
```

---

## 授權

本專案以教學為目的提供，歡迎 fork 與引用。如發現錯誤或想新增主題，歡迎開 issue / PR。
