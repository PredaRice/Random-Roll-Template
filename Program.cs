namespace Random_Roll_Template
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RandomRoll();
        }

        static void RandomRoll()
        {
            Random playerOneRoll = new Random();
            Random playerTwoRoll = new Random();

            int roll1 = playerOneRoll.Next(2, 13);
            int roll2 = playerTwoRoll.Next(2, 13);

            DiceOutcomes(roll1, roll2);

            if (roll1 == roll2)
            {
                RandomRoll();
            }
        }

        static void DiceOutcomes(int roll1, int roll2)
        {
            Console.WriteLine("\nPlayer One has rolled: " + roll1);
            Console.WriteLine("Player Two has rolled: " + roll2);

            if (roll1 == roll2)
            {
                Console.WriteLine("\nBoth players have the same values, a reroll will occur for a Player with the highest value to start first.\n\n==================================");
            }
            else if (roll1 > roll2)
            { 
                Console.WriteLine("\nPlayer One has the highest roll, they take initiative for the round.\n\n==================================");
                PlayerOneRound();
            }
            else
            {
                Console.WriteLine("\nPlayer Two has the highest roll, they take initiative for the round.\n\n==================================");
                PlayerTwoRound();
            }
            
        }

        static void PlayerOneRound()
        {

        }

        static void PlayerTwoRound()
        {

        }
    }
}
