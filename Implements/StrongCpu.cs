using TicTacToe.Components;
using TicTacToe.Enums;
using TicTacToe.Interfaces;

namespace TicTacToe.Implements;

/// <summary>
/// 上級CPU
/// </summary>
internal class StrongCpu : IPlayer
{
    /// <summary>対戦相手の記号</summary>
    private const CellValueType OpponentType = CellValueType.Circle;

    /// <inheritdoc/>
    public string Name => "CPU";

    /// <inheritdoc/>
    public CellValueType InputType => CellValueType.Cross;

    /// <inheritdoc/>
    public CellState DecidePlacement(Board board)
    {
        // 自分のリーチがあれば勝ちを優先し、なければ相手のリーチを阻止する
        var reachCell = board.GetReachCellNum(this.InputType)
            ?? board.GetReachCellNum(OpponentType);
        if (reachCell is not null)
        {
            return new CellState((int)reachCell, this.InputType);
        }

        // 負けにつながるセルを候補から外す（全て負けにつながる場合は空きセル全体を候補とする）
        var emptyCells = board.EmptyCells.ToList();
        var candidates = emptyCells.Where(x => !this.IsLosingPlacement(board, x)).ToList();
        if (candidates.Count == 0)
        {
            candidates = emptyCells;
        }

        // 真ん中が候補にあれば優先的に埋める
        var centerNum = board.CenterCell.CellNumber;
        if (candidates.Contains(centerNum))
        {
            return new CellState(centerNum, this.InputType);
        }

        // 四隅が候補にあれば優先的に埋める
        var corners = candidates.Intersect(board.CornerNumbers).ToList();
        if (corners.Count > 0)
        {
            return new CellState(CreateRandomNum(corners), this.InputType);
        }

        // それ以外は候補からランダム
        return new CellState(CreateRandomNum(candidates), this.InputType);
    }

    /// <summary>
    /// 指定したセルに置くと、相手に必ず勝たれる状態になるかを判定
    /// </summary>
    private bool IsLosingPlacement(Board board, int cellNumber)
    {
        return TryPlacement(board, cellNumber, this.InputType, this.CanOpponentForceWin);
    }

    /// <summary>
    /// 相手の手番で、相手が必ず勝てる手順があるかを判定
    /// </summary>
    private bool CanOpponentForceWin(Board board)
    {
        if (board.GetReachCellNum(OpponentType) is not null) return true;

        return board.EmptyCells.ToList()
            .Any(x => TryPlacement(board, x, OpponentType, this.IsLosingPosition));
    }

    /// <summary>
    /// 自分の手番で、どこに置いても負ける状態かを判定
    /// </summary>
    private bool IsLosingPosition(Board board)
    {
        if (board.GetReachCellNum(this.InputType) is not null) return false;

        // 空きセルがなければ引き分け
        var emptyCells = board.EmptyCells.ToList();
        return emptyCells.Count > 0
            && emptyCells.All(x => this.IsLosingPlacement(board, x));
    }

    /// <summary>
    /// セルに仮置きした盤面を判定し、盤面を元に戻す
    /// </summary>
    private static bool TryPlacement(
        Board board, int cellNumber, CellValueType valueType, Func<Board, bool> judge)
    {
        board.SetState(new CellState(cellNumber, valueType));
        var result = judge(board);
        board.SetState(new CellState(cellNumber, CellValueType.Empty));
        return result;
    }

    /// <summary>
    /// intのコレクションの数値の範囲でランダムに番号を生成
    /// </summary>
    private static int CreateRandomNum(List<int> cellNumbers)
    {
        return cellNumbers[new Random().Next(cellNumbers.Count)];
    }
}
