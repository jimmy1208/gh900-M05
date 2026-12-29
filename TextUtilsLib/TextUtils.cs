namespace TextUtilsLib;

public static class TextUtils
{
    // 請於此處輸入下方繁體中文註解
    // 反轉字串的靜態方法 ReverseString，接收 string 參數並回傳反轉後的字串
    public static string ReverseString(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var enumerator = System.Globalization.StringInfo.GetTextElementEnumerator(input);
        var textElements = new List<string>();
        while (enumerator.MoveNext())
        {
            textElements.Add(enumerator.GetTextElement());
        }

        textElements.Reverse();
        return string.Concat(textElements);
    }

    /// <summary>
    /// 判斷指定的文字是否為迴文。判斷時會忽略英文字母大小寫，以及所有非英數字元。
    /// </summary>
    /// <param name="text">要判斷是否為迴文的文字。</param>
    /// <returns>
    /// 如果 <paramref name="text"/> 在忽略英文字母大小寫與非英數字元後，與其反轉後的文字相同，
    /// 則為 <see langword="true"/>；否則為 <see langword="false"/>。空字串會被視為迴文。
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> 為 <see langword="null"/>。
    /// </exception>
    public static bool IsPalindrome(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (string.IsNullOrEmpty(text))
        {
            return true;
        }

        // 移除非英數字元並轉換為小寫
        string cleanedInput = new string(text.Where(char.IsLetterOrDigit).ToArray()).ToLower();

        // 反轉字串
        string reversedInput = ReverseString(cleanedInput);

        // 比較原始字串與反轉後的字串
        return cleanedInput == reversedInput;
    }
    
    // 計算句子中各單字出現次數的靜態方法 WordFrequency，忽略大小寫與標點符號，並回傳依出現次數由高到低排序的 Dictionary<string, int>
    public static Dictionary<string, int> WordFrequency(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return new Dictionary<string, int>();
        }

        // 移除標點符號並轉換為小寫
        string cleanedInput = new string(input.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray()).ToLower();

        // 分割單字
        string[] words = cleanedInput.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        // 計算單字出現次數
        var frequencyDict = new Dictionary<string, int>();
        foreach (var word in words)
        {
            if (frequencyDict.ContainsKey(word))
            {
                frequencyDict[word]++;
            }
            else
            {
                frequencyDict[word] = 1;
            }
        }

        // 依出現次數由高到低排序
        return frequencyDict.OrderByDescending(kv => kv.Value).ToDictionary(kv => kv.Key, kv => kv.Value);
    }
}