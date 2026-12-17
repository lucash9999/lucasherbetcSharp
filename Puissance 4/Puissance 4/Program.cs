
namespace Puissance_4
{
    internal class Program
    {
        // Convertit un numéro de joueur en représentation du pion
        static char PlayerToChar(int player)
        {
            return player == 1 ? 'X' : 'O';
        }

        // ==================== AVANT ====================

        // Initialise le plateau de jeu
        static void NewGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }
        }

        // Vérifie si la grille est pleine
        static bool IsGridFull(int[,] tab)
        {
            for (int column = 0; column < tab.GetLength(1); column++)
            {
                if (tab[0, column] == 0)
                {
                    return false;
                }
            }

            return true;
        }

        // ==================== PENDANT ====================

        // Affiche le plateau de jeu
        static void DisplayGame(int[,] tab)
        {
            Console.WriteLine("  1   2   3   4   5   6   7");

            for (int row = 0; row < tab.GetLength(0); row++)
            {
                Console.Write("|");

                for (int column = 0; column < tab.GetLength(1); column++)
                {
                    char piece = tab[row, column] == 0
                        ? ' '
                        : PlayerToChar(tab[row, column]);

                    Console.Write($" {piece} |");
                }

                Console.WriteLine();
            }

            Console.WriteLine(new string('-', tab.GetLength(1) * 4 + 1));
        }

        // Place un pion dans la colonne choisie
        static bool DropPiece(int[,] tab, int column, int player)
        {
            for (int row = tab.GetLength(0) - 1; row >= 0; row--)
            {
                if (tab[row, column] == 0)
                {
                    tab[row, column] = player;
                    return true;
                }
            }

            return false;
        }

        // Vérifie si un joueur a gagné
        static bool HasWon(int[,] tab, int player)
        {
            int[] rowDirections = { 0, 1, 1, 1 };
            int[] columnDirections = { 1, 0, 1, -1 };

            for (int row = 0; row < tab.GetLength(0); row++)
            {
                for (int column = 0; column < tab.GetLength(1); column++)
                {
                    if (tab[row, column] != player)
                    {
                        continue;
                    }

                    for (int direction = 0; direction < rowDirections.Length; direction++)
                    {
                        int count = 1;
                        int nextRow = row + rowDirections[direction];
                        int nextColumn = column + columnDirections[direction];

                        while (nextRow >= 0 && nextRow < tab.GetLength(0)
                            && nextColumn >= 0 && nextColumn < tab.GetLength(1)
                            && tab[nextRow, nextColumn] == player)
                        {
                            count++;
                            nextRow += rowDirections[direction];
                            nextColumn += columnDirections[direction];
                        }

                        if (count >= 4)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // ==================== MAIN ====================

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            bool replay = true;

            while (replay)
            {
                // Initialise une nouvelle partie
                NewGame(gameTab);
                int currentPlayer = 1;
                bool gameOver = false;

                Console.WriteLine("\n===== NOUVELLE PARTIE DE PUISSANCE 4 =====\n");

                // ==================== DÉROULEMENT DE LA PARTIE ====================

                while (!gameOver)
                {
                    DisplayGame(gameTab);

                    Console.WriteLine($"Joueur {currentPlayer} ({PlayerToChar(currentPlayer)}), choisissez une colonne (1-7) :");
                    string? input = Console.ReadLine();

                    if (!int.TryParse(input, out int chosenColumn)
                        || chosenColumn < 1
                        || chosenColumn > gameTab.GetLength(1))
                    {
                        Console.WriteLine("Choix invalide. Entrez un nombre entre 1 et 7.");
                        continue;
                    }

                    if (!DropPiece(gameTab, chosenColumn - 1, currentPlayer))
                    {
                        Console.WriteLine("Colonne pleine ! Choisissez une autre colonne.");
                        continue;
                    }

                    // Vérifie si un joueur a gagné
                    if (HasWon(gameTab, currentPlayer))
                    {
                        DisplayGame(gameTab);
                        Console.WriteLine($"Le joueur {PlayerToChar(currentPlayer)} a gagné !");
                        gameOver = true;
                    }

                    // Vérifie si la grille est pleine (match nul)
                    else if (IsGridFull(gameTab))
                    {
                        DisplayGame(gameTab);
                        Console.WriteLine("Match nul ! Le plateau est plein.");
                        gameOver = true;
                    }

                    // Change de joueur
                    else
                    {
                        currentPlayer = currentPlayer == 1 ? 2 : 1;
                    }
                }

                // ==================== DEMANDE DE REVANCHE ====================

                Console.WriteLine("\nVoulez-vous faire une revanche ? (O/N)");
                string? answer = Console.ReadLine();

                while (answer == null
                    || (answer.ToUpper() != "O" && answer.ToUpper() != "N"))
                {
                    Console.WriteLine("Réponse invalide. Entrez O pour oui ou N pour non.");
                    answer = Console.ReadLine();
                }

                if (answer.ToUpper() == "N")
                {
                    replay = false;
                    Console.WriteLine("\nMerci d'avoir joué au Puissance 4 !");
                }
                else
                {
                    Console.WriteLine("\nC'est reparti pour une revanche !");
                }
            }
        }
    }
}
