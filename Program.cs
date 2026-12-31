
namespace TicTacToe
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var master = new GameMaster();
            Console.WriteLine("○×ゲームへようこそ！");
            try
            {
                master.SelectMode();
                master.Start();
            }
            catch (EndOfStreamException)
            {
                // 標準入力が閉じられた場合は続行できないため終了する
                Console.WriteLine("入力が終了したため、ゲームを終了します");
            }
        }
    }
}
