# TextUtilsLib 單元測試報告

## 1. 報告目的

本報告描述針對 `TextUtilsLib.TextUtils` 三個靜態方法所撰寫的 xUnit 單元測試：

- `ReverseString(string input)`
- `IsPalindrome(string text)`
- `WordFrequency(string input)`

測試程式位於：

- [TextUtilsTests.cs](./TextUtilsTests.cs)
- [TextUtilsLib.Tests.csproj](./TextUtilsLib.Tests.csproj)

測試目標包括正常輸入、空字串、大小寫、標點符號、重複單字排序、Unicode 文字元素、中文文字，以及傳入 `null` 時的例外或空集合行為。

---

## 2. 測試環境與條件

| 項目 | 內容 |
|---|---|
| 作業系統 | Windows |
| .NET SDK | 10.0.405 |
| 目標 Framework | .NET 10.0 (`net10.0`) |
| 測試框架 | xUnit 2.9.3 |
| Test SDK | Microsoft.NET.Test.Sdk 17.14.1 |
| xUnit Runner | xunit.runner.visualstudio 3.1.4 |
| 被測專案 | `TextUtilsLib` |
| 測試專案 | `TextUtilsLib.Tests` |
| 測試命令 | `dotnet test C:\Users\Admin\M05\M05.slnx --nologo` |
| 測試日期 | 2026-12-29 |

測試專案使用：

- `[Fact]`：沒有參數的單一案例。
- `[Theory]`：同一測試方法執行多組參數。
- `[InlineData]`：提供每組測試輸入及預期值。
- `Assert.Equal`：驗證字串、布林值、Dictionary key/value 或例外參數名稱。
- `Assert.Throws<ArgumentNullException>`：驗證 `null` 輸入是否拋出指定例外。
- `Assert.Empty`、`Assert.Single`：驗證空集合或單一元素集合。

---

## 3. 完整執行結果

執行命令：

```powershell
dotnet test C:\Users\Admin\M05\M05.slnx --nologo
```

實際結果：

```text
TextUtilsLib -> C:\Users\Admin\M05\TextUtilsLib\bin\Debug\net10.0\TextUtilsLib.dll
TextUtilsLib.Tests -> C:\Users\Admin\M05\TextUtilsLib.Tests\bin\Debug\net10.0\TextUtilsLib.Tests.dll
C:\Users\Admin\M05\TextUtilsLib.Tests\bin\Debug\net10.0\TextUtilsLib.Tests.dll 的測試回合 (.NETCoreApp,Version=v10.0)
總共有 1 個測試檔案與指定的模式相符。

已通過! - 失敗: 0，通過: 34，略過: 0，總計: 34，持續時間: 128 ms
```

結論：

- 全部 34 個測試案例皆通過。
- 失敗案例：0。
- 略過案例：0。
- 測試結果符合目前 `TextUtils` 程式碼的實際行為。

---

## 4. `ReverseString` 測試

### 4.1 測試目的

確認 `ReverseString` 能：

- 反轉一般 ASCII 字串。
- 保留空格及數字。
- 空字串反轉後仍為空字串。
- emoji 或 combining mark 不會因 UTF-16 surrogate pair 或 combining mark 被拆開。
- 傳入 `null` 時拋出 `ArgumentNullException`。
- 例外參數名稱為 `input`。

### 4.2 測試條件與輸入

| 測試方法 | 測試類型 | 輸入 | 預期結果 | 實際結果 |
|---|---|---|---|---|
| `ReverseString_正常輸入_會反轉文字順序` | Theory | `"abc"` | `"cba"` | 通過 |
| `ReverseString_正常輸入_會反轉文字順序` | Theory | `"Hello"` | `"olleH"` | 通過 |
| `ReverseString_正常輸入_會反轉文字順序` | Theory | `"a b"` | `"b a"` | 通過 |
| `ReverseString_正常輸入_會反轉文字順序` | Theory | `"12345"` | `"54321"` | 通過 |
| `ReverseString_空字串_會回傳空字串` | Fact | `""` | `""` | 通過 |
| `ReverseString_Unicode文字元素_會保持文字元素完整` | Theory | `"a😀b"` | `"b😀a"` | 通過 |
| `ReverseString_Unicode文字元素_會保持文字元素完整` | Theory | `"e\u0301x"` | `"xe\u0301"` | 通過 |
| `ReverseString_Unicode文字元素_會保持文字元素完整` | Theory | `"😀🎉"` | `"🎉😀"` | 通過 |
| `ReverseString_null輸入_會拋出ArgumentNullException` | Fact | `null` | `ArgumentNullException`，`ParamName == "input"` | 通過 |

### 4.3 Unicode 測試說明

`"e\u0301"` 是：

```text
e + combining acute accent
```

它在視覺上通常是一個帶有重音的字母，但在 UTF-16 中可能由多個 `char` 表示。

測試預期：

```text
"e\u0301x" -> "xe\u0301"
```

這可確認 combining mark 不會與前面的 `e` 分開，也不會被反轉成錯誤的順序。

emoji `"😀"` 通常由 surrogate pair 表示。測試 `"a😀b"` 預期 `"b😀a"`，可確認 emoji 不會被拆開。

### 4.4 `null` 測試條件

測試呼叫：

```csharp
TextUtils.ReverseString(null!)
```

預期：

- 擲出 `ArgumentNullException`
- `ParamName` 為 `"input"`

實際測試結果：通過。

---

## 5. `IsPalindrome` 測試

### 5.1 測試目的

確認 `IsPalindrome` 能：

- 判斷一般迴文與非迴文。
- 忽略英文字母大小寫。
- 忽略標點、空格及其他非英數字元。
- 空字串視為迴文。
- 只有標點或空白的字串清理後為空字串，因此視為迴文。
- 中文字元依目前 `char.IsLetterOrDigit` 行為參與判斷。
- 傳入 `null` 時拋出 `ArgumentNullException`。
- 例外參數名稱為 `text`。

### 5.2 測試條件與輸入

| 測試方法 | 測試類型 | 輸入 | 預期結果 | 實際結果 |
|---|---|---|---|---|
| `IsPalindrome_正常輸入_會忽略大小寫與標點符號` | Theory | `"racecar"` | `true` | 通過 |
| `IsPalindrome_正常輸入_會忽略大小寫與標點符號` | Theory | `"RaceCar"` | `true` | 通過 |
| `IsPalindrome_正常輸入_會忽略大小寫與標點符號` | Theory | `"A man, a plan, a canal: Panama!"` | `true` | 通過 |
| `IsPalindrome_正常輸入_會忽略大小寫與標點符號` | Theory | `"No 'x' in Nixon"` | `true` | 通過 |
| `IsPalindrome_正常輸入_會忽略大小寫與標點符號` | Theory | `"hello"` | `false` | 通過 |
| `IsPalindrome_正常輸入_會忽略大小寫與標點符號` | Theory | `"abca"` | `false` | 通過 |
| `IsPalindrome_空字串或只有標點空白_會視為迴文` | Theory | `""` | `true` | 通過 |
| `IsPalindrome_空字串或只有標點空白_會視為迴文` | Theory | `"!!!"` | `true` | 通過 |
| `IsPalindrome_空字串或只有標點空白_會視為迴文` | Theory | `"   "` | `true` | 通過 |
| `IsPalindrome_空字串或只有標點空白_會視為迴文` | Theory | `" ,.!? "` | `true` | 通過 |
| `IsPalindrome_中文文字_會依字元判斷` | Theory | `"上海自來水來自海上"` | `true` | 通過 |
| `IsPalindrome_中文文字_會依字元判斷` | Theory | `"中文中"` | `true` | 通過 |
| `IsPalindrome_中文文字_會依字元判斷` | Theory | `"中文漢"` | `false` | 通過 |
| `IsPalindrome_null輸入_會拋出ArgumentNullException` | Fact | `null` | `ArgumentNullException`，`ParamName == "text"` | 通過 |

### 5.3 大小寫與標點條件

`"A man, a plan, a canal: Panama!"` 清理後應為：

```text
amanaplanacanalpanama
```

反轉後相同，因此預期為迴文。

`"No 'x' in Nixon"` 清理後應為：

```text
noxinnixon
```

反轉後相同，因此預期為迴文。

### 5.4 空字串與只有標點的條件

以下輸入清理後皆為空字串：

```text
""
"!!!"
"   "
" ,.!? "
```

目前 `IsPalindrome` 將空字串視為迴文，因此以上案例預期皆為 `true`。

### 5.5 中文測試條件

目前程式使用：

```csharp
char.IsLetterOrDigit
```

中文 BMP 字元會被視為字母或數字，因此可參與迴文判斷。

測試案例：

```text
"上海自來水來自海上" -> true
"中文中"               -> true
"中文漢"               -> false
```

### 5.6 `null` 測試條件

測試呼叫：

```csharp
TextUtils.IsPalindrome(null!)
```

預期：

- 擲出 `ArgumentNullException`
- `ParamName` 為 `"text"`

實際測試結果：通過。

---

## 6. `WordFrequency` 測試

### 6.1 測試目的

確認 `WordFrequency` 能：

- 忽略大小寫。
- 忽略標點。
- 計算重複單字。
- 依出現次數由高到低排序。
- `null` 或空字串回傳空 Dictionary。
- 只有空白或標點時回傳空 Dictionary。
- 目前實作對標點黏合、全形標點、tab/newline 的實際行為。

### 6.2 測試條件與輸入

| 測試方法 | 測試類型 | 輸入 | 預期結果 | 實際結果 |
|---|---|---|---|---|
| `WordFrequency_正常句子_會忽略大小寫與標點並計數` | Fact | `"Hello, hello! World world. HELLO."` | `hello=3, world=2, Count=2` | 通過 |
| `WordFrequency_null或空字串_會回傳空Dictionary` | Theory | `null` | 空 Dictionary | 通過 |
| `WordFrequency_null或空字串_會回傳空Dictionary` | Theory | `""` | 空 Dictionary | 通過 |
| `WordFrequency_重複單字_會依次數由高到低排序` | Fact | `"apple banana apple cherry banana apple"` | keys: `apple, banana, cherry`；values: `3, 2, 1` | 通過 |
| `WordFrequency_標點被移除_可能把相鄰單字黏在一起` | Fact | `"hello-world hello_world"` | `helloworld=2`，Count=1 | 通過 |
| `WordFrequency_全形標點_目前會被移除並黏合相鄰文字` | Fact | `"中文，英文！"` | `中文英文=1`，Count=1 | 通過 |
| `WordFrequency_只有空白或標點_會回傳空Dictionary` | Theory | `"   "` | 空 Dictionary | 通過 |
| `WordFrequency_只有空白或標點_會回傳空Dictionary` | Theory | `"!!!"` | 空 Dictionary | 通過 |
| `WordFrequency_只有空白或標點_會回傳空Dictionary` | Theory | `" ,.!? "` | 空 Dictionary | 通過 |
| `WordFrequency_非普通空格_目前不會被當作分隔符` | Theory | `"hello\tworld"` | 單一 key `"hello\tworld"`，count=1 | 通過 |
| `WordFrequency_非普通空格_目前不會被當作分隔符` | Theory | `"hello\nworld"` | 單一 key `"hello\nworld"`，count=1 | 通過 |

### 6.3 一般句子計數

輸入：

```text
"Hello, hello! World world. HELLO."
```

目前處理流程：

1. 保留字母、數字及空白。
2. 移除標點。
3. 轉為小寫。
4. 以普通空格分割。
5. 計數。

預期 Dictionary：

```text
hello -> 3
world -> 2
```

Dictionary count 為 2。

實際測試結果：通過。

### 6.4 重複單字排序

輸入：

```text
"apple banana apple cherry banana apple"
```

計數：

```text
apple  -> 3
banana -> 2
cherry -> 1
```

排序後預期：

```text
keys   = ["apple", "banana", "cherry"]
values = [3, 2, 1]
```

實際測試結果：通過。

測試同時確認：

- 出現次數由高到低排序。
- 相同次數時沒有額外測試，因為目前實作未明確指定次要排序規則。

### 6.5 標點黏合單字

輸入：

```text
"hello-world hello_world"
```

目前程式會直接刪除標點：

```text
"hello-world" -> "helloworld"
"hello_world" -> "helloworld"
```

因此預期：

```text
helloworld -> 2
```

Dictionary count 為 1。

實際測試結果：通過。

此案例不是「期望正確斷詞」，而是用來記錄目前實作的實際行為。

### 6.6 全形標點黏合中文

輸入：

```text
"中文，英文！"
```

目前程式會直接刪除全形標點：

```text
"中文，英文！" -> "中文英文"
```

因此預期：

```text
中文英文 -> 1
```

Dictionary count 為 1。

實際測試結果：通過。

此案例用來確認目前全形標點不會被當作分隔符，中文相鄰文字會黏成一個單字。

### 6.7 `null` 與空字串

目前 `WordFrequency` 使用：

```csharp
if (string.IsNullOrEmpty(input))
```

因此：

```text
WordFrequency(null) -> 空 Dictionary
WordFrequency("")   -> 空 Dictionary
```

不會拋出 `ArgumentNullException`。

測試呼叫 `WordFrequency(input!)`，其中 `input` 為 `null` 時使用 null-forgiving operator，只為消除編譯器 nullable warning；實際執行時仍傳入 `null`。

實際測試結果：通過。

### 6.8 tab/newline 分隔條件

目前清理階段保留 `char.IsWhiteSpace`，所以 tab/newline 會保留。

但分割階段只使用：

```csharp
Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
```

因此只以普通空格分割。

輸入：

```text
"hello\tworld"
"hello\nworld"
```

目前預期為單一 key：

```text
"hello\tworld"
"hello\nworld"
```

各 count 為 1。

實際測試結果：通過。

此案例用來記錄目前實作的實際行為，不代表 tab/newline 應該不被視為分隔符。

---

## 7. 測試案例數量統計

| 方法 | Fact | Theory 資料組 | 總案例數 |
|---|---:|---:|---:|
| `ReverseString` | 2 | 7 | 9 |
| `IsPalindrome` | 1 | 13 | 14 |
| `WordFrequency` | 4 | 7 | 11 |
| 總計 | 7 | 27 | 34 |

其中：

- `ReverseString`：
  - 4 組一般輸入
  - 1 組空字串
  - 3 組 Unicode
  - 1 組 null
- `IsPalindrome`：
  - 6 組一般輸入
  - 4 組空字串/標點/空白
  - 3 組中文
  - 1 組 null
- `WordFrequency`：
  - 1 組一般句子
  - 2 組 null/空字串
  - 1 組排序
  - 1 組標點黏合
  - 1 組全形標點
  - 3 組只有空白或標點
  - 2 組 tab/newline

---

## 8. 測試結果與目前實作的注意事項

本報告中的測試結果是「符合目前程式實際行為」，不一定代表未來需求的理想行為。

需要特別注意：

1. `WordFrequency(null)` 目前回傳空 Dictionary，不會拋出 `ArgumentNullException`。
2. `ReverseString(null)` 與 `IsPalindrome(null)` 目前會拋出 `ArgumentNullException`。
3. `WordFrequency` 標點會直接刪除，可能把 `"hello-world"` 變成 `"helloworld"`。
4. 全形標點目前也會直接刪除，`"中文，英文！"` 會變成 `"中文英文"`。
5. `WordFrequency` 只以普通空格分割；tab/newline 不會被當作分隔符。
6. `IsPalindrome` 使用 `char.IsLetterOrDigit`，實際會保留 Unicode BMP 字母及數字，不完全等同「只保留英文字母與數字」。
7. `WordFrequency` 使用 `char.IsLetterOrDigit`，補充平面 Unicode 字母或數字可能由 surrogate pair 表示，單一 `char` 判斷可能不保留。
8. `IsPalindrome` 與 `WordFrequency` 的 `.ToLower()` 使用目前文化特性，可能受 Turkish 等文化特性影響。
9. `WordFrequency` 相同計數的排序沒有明確次要排序規則；測試只驗證不同計數的由高到低排序。

---

## 9. 最終結論

針對 `TextUtilsLib.TextUtils` 三個靜態方法所撰寫的 34 個 xUnit 測試案例全部通過。

測試已涵蓋：

- 正常輸入。
- 空字串。
- `null`。
- 大小寫。
- 標點。
- 重複單字排序。
- 中文文字。
- Unicode emoji/combining mark。
- 全形標點目前的黏合行為。
- tab/newline 目前不會被分割的行為。

測試報告同時記錄了目前實作的特殊行為，讓後續若修改 `WordFrequency` 或 `IsPalindrome` 時，可以明確知道哪些測試代表既有行為、哪些測試代表預期需求。
