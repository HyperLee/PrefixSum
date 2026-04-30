namespace PrefixSum;

/// <summary>
/// 統一所有前綴和範例的執行契約。
/// 每個演算法主題實作此介面，由 <c>Program</c> 集中註冊到互動選單。
/// </summary>
public interface IPrefixSumExample
{
    /// <summary>選單顯示的標題（繁中）。</summary>
    string Title { get; }

    /// <summary>主題的一行簡介，於選單與範例頁首顯示。</summary>
    string Description { get; }

    /// <summary>執行範例：輸出輸入資料、推導步驟、結果與複雜度說明。</summary>
    void Run();
}
