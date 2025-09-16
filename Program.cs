namespace TicTacToe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player[] players = Player.SetupPlayers();
            Player player1 = players[0];
            Player player2 = players[1];

            System.Threading.Thread.Sleep(4000);

            Board board = new Board();

            // Start with player1
            Player currentPlayer = player1;

            // Example game loop (simplified)
            while (true)
            {
                RefreshScreen(player1, player2, currentPlayer, board);

                int row, col;

                Console.Write("Enter row (0-2): ");
                while (!int.TryParse(Console.ReadLine(), out row) || row < 0 || row > 2)
                    Console.Write("Invalid row. Enter 0, 1, or 2: ");

                Console.Write("Enter col (0-2): ");
                while (!int.TryParse(Console.ReadLine(), out col) || col < 0 || col > 2)
                    Console.Write("Invalid col. Enter 0, 1, or 2: ");

                if (board.MakeMove(row, col, currentPlayer.Symbol))
                {
                    // check winner
                    if (board.HasWinner(out char winner))
                    {
                        RefreshScreen(player1, player2, currentPlayer, board);
                        var winnerName = (winner == player1.Symbol) ? player1.Name : player2.Name;
                        Console.WriteLine($"\n{winnerName} wins! 🎉");
                        break;
                    }

                    // check draw
                    if (board.IsFull())
                    {
                        RefreshScreen(player1, player2, currentPlayer, board);
                        Console.WriteLine("\nIt's a draw!");
                        break;
                    }

                    // switch turn
                    currentPlayer = (currentPlayer == player1) ? player2 : player1;
                }
                else
                {
                    Console.WriteLine("Invalid move (occupied or out of range). Press any key...");
                    Console.ReadKey();
                }
            }
        }

        static void RefreshScreen(Player player1, Player player2, Player currentPlayer, Board board)
        {
            Console.Clear();

            Console.WriteLine($"{player1.Name} ({player1.Symbol}) VS {player2.Name} ({player2.Symbol})");
            Console.WriteLine();

            Console.WriteLine($"It's {currentPlayer.Name}'s turn!");
            Console.WriteLine();

            board.Draw();
        }
    }
}
