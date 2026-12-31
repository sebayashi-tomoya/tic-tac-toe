namespace TicTacToe.Components;

/// <summary>
/// コンソールからの入力を管理
/// </summary>
internal static class ConsoleInput
{
    /// <summary>
    /// 1行読み取る
    /// </summary>
    /// <exception cref="EndOfStreamException">標準入力が閉じている場合</exception>
    internal static string ReadLine()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}
