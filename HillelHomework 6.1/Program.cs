namespace CsharpLight
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            string[] field = { "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            bool gameOver = false;
            string currentPlayer = "X";
            

            while (!gameOver)
            {
                bool moveMade = false;
                Console.WriteLine($"{field[0]} | {field[1]} | {field[2]}");
                Console.WriteLine("---------");
                Console.WriteLine($"{field[3]} | {field[4]} | {field[5]}");
                Console.WriteLine("---------");
                Console.WriteLine($"{field[6]} | {field[7]} | {field[8]}");

                Console.WriteLine($"Choose your move player {currentPlayer}: ");
                int move = int.Parse(Console.ReadLine());
                if (move < 1 || move > 9)
                {
                    Console.WriteLine("incorrect number");
                }
                else if (field[move - 1] == "X" || field[move - 1] == "O")
                {
                    Console.WriteLine("place already taken");
                }
                else
                {
                    field[move - 1] = currentPlayer;
                    moveMade = true;
                }
                if (moveMade)
                {
                    if (currentPlayer == "X")
                        currentPlayer = "O";
                    else
                        currentPlayer = "X";

                    if (field[0] == field[1] && field[1] == field[2])
                    {
                        Console.WriteLine($"player {field[0]} won!");
                        gameOver = true;
                    }
                    if (field[3] == field[4] && field[4] == field[5])
                    {
                        Console.WriteLine($"player {field[3]} won!");
                        gameOver = true;
                    }
                    if (field[6] == field[7] && field[7] == field[8])
                    {
                        Console.WriteLine($"player {field[6]} won!");
                        gameOver = true;
                    }
                    if (field[0] == field[3] && field[3] == field[6])
                    {
                        Console.WriteLine($"player {field[0]} won!");
                        gameOver = true;
                    }
                    if (field[1] == field[4] && field[4] == field[7])
                    {
                        Console.WriteLine($"player {field[1]} won!");
                        gameOver = true;
                    }
                    if (field[2] == field[5] && field[5] == field[8])
                    {
                        Console.WriteLine($"player {field[2]} won!");
                        gameOver = true;
                    }
                    if (field[0] == field[4] && field[4] == field[8])
                    {
                        Console.WriteLine($"player {field[0]} won!");
                        gameOver = true;
                    }
                    if (field[2] == field[4] && field[4] == field[6])
                    {
                        Console.WriteLine($"player {field[2]} won!");
                        gameOver = true;
                    }
                    bool draw = true;
                    for (int i = 0; i < 9; i++)
                    {
                        if (field[i] != "X" && field[i] != "O")
                        {
                            draw = false;
                            break; 
                        }
                    }
                    if (draw && !gameOver)
                    {
                        Console.WriteLine("Draw");
                        gameOver = true;
                    }
                }
            }
        }
    }
}