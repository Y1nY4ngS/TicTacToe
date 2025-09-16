using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Player
    {
        public string Name { get; private set; }
        public char Symbol { get; private set; }

        private Player(string name, char symbol)
        {
            Name = name;
            Symbol = symbol;
        }
        public static Player[] SetupPlayers() 
        {
            Console.Write("Player 1, enter your name: ");
            string name1 = Console.ReadLine();

            Console.Write("Player 2, enter your name: ");
            string name2 = Console.ReadLine();

            Player player1 = new Player(name1, 'X');
            Player player2 = new Player(name2, 'O');

            return new Player[] { player1, player2 };
        }
    }
}
