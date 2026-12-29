using TextUtilsLib;

namespace TextUtilsLib.Tests;

public class TextUtilsTests
{
    // 反轉一般 ASCII 字串，確認輸入的順序會完整反轉。
    [Theory]
    [InlineData("abc", "cba")]
    [InlineData("Hello", "olleH")]
    [InlineData("a b", "b a")]
    [InlineData("12345", "54321")]
    public void ReverseString_正常輸入_會反轉文字順序(string input, string expected)
    {
        string actual = TextUtils.ReverseString(input);

        Assert.Equal(expected, actual);
    }

    // 空字串反轉後仍應為空字串。
    [Fact]
    public void ReverseString_空字串_會回傳空字串()
    {
        Assert.Equal(string.Empty, TextUtils.ReverseString(string.Empty));
    }

    // 反轉 emoji 或 combining mark 時，文字元素不可被拆開。
    [Theory]
    [InlineData("a😀b", "b😀a")]
    [InlineData("e\u0301x", "xe\u0301")]
    [InlineData("😀🎉", "🎉😀")]
    public void ReverseString_Unicode文字元素_會保持文字元素完整(string input, string expected)
    {
        Assert.Equal(expected, TextUtils.ReverseString(input));
    }

    // 傳入 null 時應立即拋出 ArgumentNullException，且參數名稱為 input。
    [Fact]
    public void ReverseString_null輸入_會拋出ArgumentNullException()
    {
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() => TextUtils.ReverseString(null!));

        Assert.Equal("input", exception.ParamName);
    }

    // 一般迴文、大小寫及標點符號應被正確忽略。
    [Theory]
    [InlineData("racecar", true)]
    [InlineData("RaceCar", true)]
    [InlineData("A man, a plan, a canal: Panama!", true)]
    [InlineData("No 'x' in Nixon", true)]
    [InlineData("hello", false)]
    [InlineData("abca", false)]
    public void IsPalindrome_正常輸入_會忽略大小寫與標點符號(string input, bool expected)
    {
        Assert.Equal(expected, TextUtils.IsPalindrome(input));
    }

    // 空字串與只包含標點或空白的字串，清理後皆為空字串，因此視為迴文。
    [Theory]
    [InlineData("", true)]
    [InlineData("!!!", true)]
    [InlineData("   ", true)]
    [InlineData(" ,.!? ", true)]
    public void IsPalindrome_空字串或只有標點空白_會視為迴文(string input, bool expected)
    {
        Assert.Equal(expected, TextUtils.IsPalindrome(input));
    }

    // 中文字元屬於 char.IsLetterOrDigit，應可參與迴文判斷。
    [Theory]
    [InlineData("上海自來水來自海上", true)]
    [InlineData("中文中", true)]
    [InlineData("中文漢", false)]
    public void IsPalindrome_中文文字_會依字元判斷(string input, bool expected)
    {
        Assert.Equal(expected, TextUtils.IsPalindrome(input));
    }

    // 傳入 null 時應立即拋出 ArgumentNullException，且參數名稱為 text。
    [Fact]
    public void IsPalindrome_null輸入_會拋出ArgumentNullException()
    {
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() => TextUtils.IsPalindrome(null!));

        Assert.Equal("text", exception.ParamName);
    }

    // 一般句子應忽略大小寫與標點，並計算各單字出現次數。
    [Fact]
    public void WordFrequency_正常句子_會忽略大小寫與標點並計數()
    {
        Dictionary<string, int> result =
            TextUtils.WordFrequency("Hello, hello! World world. HELLO.");

        Assert.Equal(3, result["hello"]);
        Assert.Equal(2, result["world"]);
        Assert.Equal(2, result.Count);
    }

    // 空字串與 null 都應回傳新的空 Dictionary。
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void WordFrequency_null或空字串_會回傳空Dictionary(string? input)
    {
        Dictionary<string, int> result = TextUtils.WordFrequency(input!);

        Assert.Empty(result);
    }

    // 重複單字應依出現次數由高到低排序；相同次數時保留目前實作的插入順序。
    [Fact]
    public void WordFrequency_重複單字_會依次數由高到低排序()
    {
        Dictionary<string, int> result =
            TextUtils.WordFrequency("apple banana apple cherry banana apple");

        Assert.Equal(
            new[] { "apple", "banana", "cherry" },
            result.Keys.ToArray());
        Assert.Equal(
            new[] { 3, 2, 1 },
            result.Values.ToArray());
    }

    // 標點會被直接移除，不會替換為空格；因此 hello-world 會黏成一個單字。
    [Fact]
    public void WordFrequency_標點被移除_可能把相鄰單字黏在一起()
    {
        Dictionary<string, int> result =
            TextUtils.WordFrequency("hello-world hello_world");

        Assert.Single(result);
        Assert.Equal(2, result["helloworld"]);
    }

    // 全形標點目前也會被直接移除；中文相鄰文字因此會黏成一個單字。
    [Fact]
    public void WordFrequency_全形標點_目前會被移除並黏合相鄰文字()
    {
        Dictionary<string, int> result =
            TextUtils.WordFrequency("中文，英文！");

        Assert.Single(result);
        Assert.Equal(1, result["中文英文"]);
    }

    // 只有空白或標點的輸入，清理與分割後不會產生任何單字。
    [Theory]
    [InlineData("   ")]
    [InlineData("!!!")]
    [InlineData(" ,.!? ")]
    public void WordFrequency_只有空白或標點_會回傳空Dictionary(string input)
    {
        Assert.Empty(TextUtils.WordFrequency(input));
    }

    // tab 或 newline 不是普通空格，Split(' ') 不會以它們分割，因此可能留在單字中。
    [Theory]
    [InlineData("hello\tworld", "hello\tworld")]
    [InlineData("hello\nworld", "hello\nworld")]
    public void WordFrequency_非普通空格_目前不會被當作分隔符(string input, string expectedWord)
    {
        Dictionary<string, int> result = TextUtils.WordFrequency(input);

        Assert.Single(result);
        Assert.Equal(1, result[expectedWord]);
    }
}
