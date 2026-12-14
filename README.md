# twMVC59_CS15

C# 15／.NET 11 語言功能示範專案。此 repository 以多個獨立小型範例呈現新語法與語言功能，並透過程式碼展示用途及其和既有寫法的差異。部分功能仍屬預覽或實驗性功能，實際行為可能隨 SDK 更新而改變。

## 範例一覽

| 範例 | 主題 |
| --- | --- |
| `Closed001`、`Closed001Library` | `closed` 型別階層，以及對封閉階層進行 switch pattern matching。 |
| `Indexer001` | 使用 extension member 為 `IEnumerable<T>` 加入索引器。 |
| `Labeled001`、`Labeled002` | 比較 labeled `break`／`continue` 與傳統布林旗標在巢狀迴圈中的流程控制。 |
| `Static001` | 在 .NET Framework 4.8 專案中使用 C# 15 靜態介面成員。 |
| `UnionType001`–`UnionType006` | 從 `object` 回傳、簡易及自訂 union type，到 adapter 用法與泛型 `Result<T>` 的比較。 |
| `Unsafe001`–`Unsafe004` | updated memory safety rules：指標操作、`unsafe` 呼叫者契約、安全封裝、`unsafe(...)` 運算式，以及透過 `LibraryImport` 呼叫原生函式和管理非受控記憶體。 |
| `With001`、`With002` | 在 collection expression 中使用 `with(...)`，搭配建構式參數或 `CollectionBuilder`。 |

## 環境需求

- 支援這些語言功能的 .NET 11 SDK／C# 15 編譯器。預覽功能範例可能需要預覽版 SDK。
- `Unsafe001`–`Unsafe004` 的專案設定啟用了 `LangVersion=preview`、`updated-memory-safety-rules` 及 `AllowUnsafeBlocks`；這些設定彼此用途不同，詳情請參閱各範例的 `.csproj`。
- `Labeled002` 目前以 `net10.0` 為目標；`Static001` 則以 .NET Framework 4.8 為目標。建置 `Static001` 需要相應的 .NET Framework targeting pack／建置工具。

## 建置與執行

在此目錄開啟終端機，選擇一個範例專案執行：

```powershell
dotnet run --project .\Unsafe004\Unsafe004.csproj
```

或先建置單一專案：

```powershell
dotnet build .\UnionType006\UnionType006.csproj
```

將範例路徑替換成上表中的其他專案即可。各目錄大多是獨立範例；`Closed001` 使用 `Closed001Library`，請透過根目錄的 `twMVC59_CS15.slnx` 一併載入相關專案。

## 閱讀建議

- 想先了解 C# 15 功能，可從 `Closed001`、`Indexer001`、`With001` 或 `With002` 開始。
- 想觀察新舊寫法差異，可比較 `Labeled001`／`Labeled002`，以及 `UnionType001` 到 `UnionType006`。
- `unsafe` 範例展示的是語言層級的安全契約，不代表原生指標操作本身自動安全；閱讀時請特別留意邊界檢查、指標有效性與記憶體釋放責任。