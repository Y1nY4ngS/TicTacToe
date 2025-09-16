using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Board
    {
        private readonly char[,] _cells;

        public Board()
        {
            _cells = new char[3, 3];
            Clear();
        }

        public void Clear()
        {
            for (int row = 0; row < _cells.GetLength(0); row++)
            {
                for (int col = 0; col < _cells.GetLength(1); col++)
                {
                    _cells[row, col] = ' ';
                }
            }
        }

        public void Draw()
        {
            int size = _cells.GetLength(0);

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    Console.Write($" {_cells[row, col]} ");
                    if (col < size - 1)
                        Console.Write("|");
                }
                Console.WriteLine();
                if (row < size - 1)
                    Console.WriteLine("---+---+---");
            }
        }

        public bool MakeMove(int row, int col, char symbol)
        {
            // bounds check
            if (row < 0 || row > 2 || col < 0 || col > 2) return false;
            // occupied?
            if (_cells[row, col] != ' ') return false;

            _cells[row, col] = symbol;
            return true;
        }

        public bool HasWinner(out char winner)
        {
            int size = _cells.GetLength(0);
            winner = ' ';

            // rows
            for (int r = 0; r < size; r++)
                if (_cells[r, 0] != ' ' && _cells[r, 0] == _cells[r, 1] && _cells[r, 1] == _cells[r, 2])
                { winner = _cells[r, 0]; return true; }

            // cols
            for (int c = 0; c < size; c++)
                if (_cells[0, c] != ' ' && _cells[0, c] == _cells[1, c] && _cells[1, c] == _cells[2, c])
                { winner = _cells[0, c]; return true; }

            // diagonals
            if (_cells[0, 0] != ' ' && _cells[0, 0] == _cells[1, 1] && _cells[1, 1] == _cells[2, 2])
            { winner = _cells[0, 0]; return true; }

            if (_cells[0, 2] != ' ' && _cells[0, 2] == _cells[1, 1] && _cells[1, 1] == _cells[2, 0])
            { winner = _cells[0, 2]; return true; }

            return false;
        }

        public bool IsFull()
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    if (_cells[r, c] == ' ') return false;
            return true;
        }
    }
}
