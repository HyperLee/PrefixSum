# 前綴和 (Prefix Sum) 教學專案 — 開發規格書

## 1. 專案概述

本專案為一個**演算法教學專案**，以 .NET 10 / C# 14 Console App 形式呈現「前綴和 (Prefix Sum)」家族演算法。內容同時兼顧：
- **理論說明**：以 README.md 完整介紹概念、推導、複雜度、應用情境。
- **可執行範例**：以 Console 互動式選單，讓使用者挑選不同主題的範例執行，觀察輸入/輸出與效能差異。
- **真實題目對應**：每個主題附 LeetCode 推薦題目（含連結、難度、解法提示）。

### 1.1 目標讀者
- 演算法初學者：理解「前綴和為什麼快」。
- 面試刷題者：對應到 LeetCode 常見題型。
- C# 學習者：學習以 C# 14 撰寫清晰、有註解的演算法程式碼。

### 1.2 不在範圍內 (Out of Scope)
- 樹狀結構（Fenwick Tree / BIT、線段樹），雖屬區間和進階解，但獨立於前綴和家族。
- xUnit 自動化測試專案（本次需求未要求）。
- 圖形化介面 (GUI/Web)。

---

## 2. 技術規格

| 項目 | 內容 |
|------|------|
| 語言 / 版本 | C# 14（使用最新語法） |
| Runtime | .NET 10 (`net10.0`) |
| 專案類型 | Console Application（已存在） |
| Nullable | enable |
| ImplicitUsings | enable |
| 命名空間 | `PrefixSum`（主） / `PrefixSum.Examples`（各演算法子類別） |
| 編碼 | UTF-8 with BOM（與既有檔案一致） |
| 文件語言 | 繁體中文（README、註解、Console 訊息） |

### 2.1 編碼規範（依 `.github/instructions/csharp.instructions.md`）
- PascalCase：類別、方法、公開成員。
- camelCase：私有欄位、區域變數。
- File-scoped namespace。
- `is null` / `is not null`，禁用 `== null`。
- 使用 `nameof`、Pattern matching、Switch expression。
- 公開 API 必須含 XML doc comments（含 `<example>` / `<code>` 區塊）。
- Open brace 換行（依 .editorconfig）。

---

## 3. 專案結構

```
PrefixSum/
├─ PrefixSum.slnx
├─ README.md                          ← 主說明文件（繁體中文）
└─ PrefixSum/
   ├─ PrefixSum.csproj
   ├─ Program.cs                      ← Console 互動選單入口
   ├─ IPrefixSumExample.cs            ← 範例介面（統一執行契約）
   └─ Examples/
      ├─ PrefixSum1D.cs               ← 一維前綴和
      ├─ PrefixSum2D.cs               ← 二維前綴和（矩陣區域和）
      ├─ DifferenceArray.cs           ← 差分陣列
      ├─ SubarraySumEqualsK.cs        ← 前綴和 + HashMap
      ├─ XorPrefix.cs                 ← 前綴異或和
      ├─ PrefixMod.cs                 ← 模運算前綴和
      └─ BenchmarkDemo.cs             ← O(n) vs O(1) 效能比較
```

### 3.1 介面設計

```csharp
public interface IPrefixSumExample
{
    string Title { get; }            // 選單顯示名稱
    string Description { get; }      // 簡短說明
    void Run();                      // 執行範例（含 Console 輸出說明）
}
```

每個範例類別實作 `IPrefixSumExample`，由 `Program.cs` 集中註冊，避免 Main 變肥大。

---

## 4. 功能規格

### 4.1 Console 互動選單 (`Program.cs`)
- 啟動時顯示標題、簡介。
- 列出所有範例（編號 + Title）。
- 使用者輸入編號執行對應範例；`0` 或 `q` 離開。
- 範例執行完畢回到主選單。
- 輸入驗證：非數字、超出範圍時友善提示。
- 例外處理：以 try/catch 包住範例執行，避免單一範例炸掉整個程式。

### 4.2 各主題規格

#### 4.2.1 PrefixSum1D — 一維前綴和（基礎）
**核心 API**
- `BuildPrefix(int[] nums) → long[]`：建立 `prefix[0]=0, prefix[i]=nums[0]+…+nums[i-1]`。
- `RangeSum(long[] prefix, int l, int r) → long`：回傳 `nums[l..r]`（含端點）總和 = `prefix[r+1] - prefix[l]`。

**Run 流程**
- 印出原始陣列 → 印出前綴和陣列。
- 示範三組區間查詢，比較「直接累加 O(n)」vs「前綴和 O(1)」結果。
- 解釋邊界（含/不含、index 偏移）。

**複雜度**：建表 O(n)、單次查詢 O(1)、空間 O(n)。

#### 4.2.2 PrefixSum2D — 二維前綴和（矩陣區域和）
**核心 API**
- `Build(int[,] matrix) → long[,]`：`prefix[i+1,j+1] = matrix[i,j] + prefix[i,j+1] + prefix[i+1,j] - prefix[i,j]`。
- `RegionSum(long[,] prefix, int r1, int c1, int r2, int c2) → long`：左上 (r1,c1)、右下 (r2,c2) 的子矩陣和。

**Run 流程**
- 列印 4×5 範例矩陣 → 二維前綴和表。
- 計算數個矩形區域總和，並以 ASCII 標示查詢框。
- 解釋容斥原理（加加減減）。

**複雜度**：建表 O(m·n)、查詢 O(1)。

#### 4.2.3 DifferenceArray — 差分陣列
**核心 API**
- `Build(int[] nums) → int[] diff`：`diff[0]=nums[0], diff[i]=nums[i]-nums[i-1]`。
- `RangeUpdate(int[] diff, int l, int r, int val)`：區間加值，`diff[l]+=val; diff[r+1]-=val`。
- `Restore(int[] diff) → int[]`：對 diff 取前綴和還原。

**Run 流程**
- 起始陣列 → 連續多次區間加值（如：`[1,3]+=2, [0,2]+=3`）→ 還原成最終陣列。
- 對比「樸素每次 O(n) 更新 + O(1) 查詢」vs「差分 O(1) 更新 + 最後 O(n) 還原」適用情境。

**複雜度**：每次更新 O(1)、最終還原 O(n)。

#### 4.2.4 SubarraySumEqualsK — 前綴和 + HashMap
**核心 API**
- `CountSubarraysWithSum(int[] nums, int k) → int`：對應 LeetCode 560。
  - 一邊掃陣列一邊累加 `currSum`，查 `currSum - k` 是否在 `Dictionary<long,int>` 出現過。

**Run 流程**
- 範例 `nums=[1,1,1], k=2` → 2 組。
- 範例含負數 `nums=[1,-1,5,-2,3], k=3` → 4 組。
- 顯示 HashMap 過程表（每步 currSum、查詢值、累計答案）。

**複雜度**：時間 O(n)、空間 O(n)。

#### 4.2.5 XorPrefix — 前綴異或和
**核心 API**
- `BuildXorPrefix(int[] nums) → int[]`：`xp[0]=0, xp[i]=nums[0]^…^nums[i-1]`。
- `RangeXor(int[] xp, int l, int r) → int`：區間 XOR = `xp[r+1] ^ xp[l]`。
- 進階 demo：`CountSubarraysWithXor(int[] nums, int k)`（對應 LeetCode 1310/1442 風格）。

**Run 流程**
- 介紹 XOR 性質：`a^a=0, a^0=a` → 「前綴和」概念可直接套用 XOR。
- 多組區間 XOR 查詢示範。

#### 4.2.6 PrefixMod — 模運算前綴和
**核心 API**
- `CountSubarraysDivisibleByK(int[] nums, int k) → int`：對應 LeetCode 974。
  - 維護前綴和的 `mod k` 之計數，注意負數取模需 `((x % k) + k) % k`。

**Run 流程**
- 範例 `nums=[4,5,0,-2,-3,1], k=5` → 7 組。
- 解釋同餘原理：兩前綴和同餘 ⇔ 區間和可被 k 整除。

#### 4.2.7 BenchmarkDemo — 效能比較
- 隨機產生 `N=100_000` 陣列、`Q=10_000` 查詢。
- 量測：
  - 樸素法：每次查詢 O(n) 累加。
  - 前綴和：建表 O(n) + 每次查詢 O(1)。
- 使用 `System.Diagnostics.Stopwatch`，輸出毫秒對比表格。
- 結論：說明大量查詢場景下前綴和的價值。

---

## 5. README.md 內容大綱

撰寫語言：**繁體中文**。

1. **專案簡介** — 一段話說明專案目的與內容。
2. **什麼是前綴和** — 直觀比喻 + 數學定義。
3. **核心公式與推導**
   - 1D：`sum(l,r) = prefix[r+1] - prefix[l]`，含 ASCII 圖示。
   - 2D：容斥原理示意（`A - B - C + D`）。
4. **複雜度分析**
   - 表格列出各主題的「建表 / 查詢 / 更新 / 空間」複雜度。
   - 與樸素解的對比（O(nq) → O(n+q)）。
5. **使用說明**
   - 環境需求：.NET 10 SDK。
   - 執行：`dotnet run --project PrefixSum`。
   - Console 選單操作示意（截圖 ASCII）。
6. **各主題說明** — 每個主題一個小節：
   - 概念
   - 何時使用
   - 程式碼片段
   - 一個小範例
7. **常見陷阱**
   - Index off-by-one。
   - 整數溢位（用 `long`）。
   - 負數模運算。
   - 差分陣列右端點 `r+1` 越界處理。
8. **LeetCode 推薦題目**（按主題分組，含連結、難度、解法提示）：
   - 1D：303, 724, 1480
   - 2D：304, 1314
   - 差分：1109, 1854, 2381
   - 前綴和+HashMap：560, 523, 525, 930
   - XOR：1310, 1442, 1734
   - 模：974, 1590
9. **延伸閱讀** — Fenwick Tree、線段樹、Mo's algorithm 簡介與差異。
10. **授權 / 貢獻說明**（簡短即可）。

---

## 6. 編碼與註解策略

- 每個演算法類別檔頭以 XML doc 說明：用途、複雜度、典型題型。
- 公開方法皆有 `<summary>` / `<param>` / `<returns>`，必要處附 `<example>`。
- 關鍵推導步驟以 inline 註解標出（如二維前綴和的容斥）。
- Console 輸出採繁中，必要時保留英文術語（例：`prefix[]`）。
- 整數一律使用 `long` 累加避免溢位（除 XOR 外）。

---

## 7. 驗收標準 (Acceptance Criteria)

1. `dotnet build` 無錯誤、無警告（含 nullable warnings）。
2. `dotnet run --project PrefixSum` 進入互動選單，可成功執行所有 7 個範例（含 Benchmark）。
3. 每個範例 Console 輸出包含：輸入資料、計算過程要點、最終結果、複雜度說明。
4. README.md 內含所有第 5 節列示章節，且 LeetCode 連結可點擊。
5. 所有 `.cs` 公開類別 / 方法皆有 XML doc 註解。
6. 程式碼通過 `.editorconfig` 格式化（`dotnet format` 無變更）。

---

## 8. 開發任務拆解

依下列順序實作；每個任務完成後 `dotnet build` 驗證。

1. **scaffold** — 建立 `Examples/` 資料夾、`IPrefixSumExample` 介面。
2. **prefix1d** — 實作 `PrefixSum1D.cs`。
3. **prefix2d** — 實作 `PrefixSum2D.cs`。
4. **diff-array** — 實作 `DifferenceArray.cs`。
5. **subarray-k** — 實作 `SubarraySumEqualsK.cs`。
6. **xor-prefix** — 實作 `XorPrefix.cs`。
7. **prefix-mod** — 實作 `PrefixMod.cs`。
8. **benchmark** — 實作 `BenchmarkDemo.cs`。
9. **menu** — 改寫 `Program.cs` 為互動選單，註冊所有範例。
10. **readme** — 撰寫 `README.md`（依第 5 節大綱）。
11. **polish** — `dotnet format`、`dotnet build`、`dotnet run` 整體驗證。

---

## 9. 風險與注意事項

- **.NET 10 / C# 14**：尚屬預覽期，需確認本機 SDK 版本支援；若不支援回退至 net9.0 並通知使用者。
- **整數溢位**：1D/2D 累加一律用 `long`。
- **差分陣列邊界**：`diff` 長度應為 `n+1` 以容納 `r+1` 寫入。
- **Console 編碼**：Windows Console 顯示繁中需 `Console.OutputEncoding = Encoding.UTF8;`。
- **效能 Demo**：避免太長阻塞 UI，控制 N、Q 在數秒內完成。
