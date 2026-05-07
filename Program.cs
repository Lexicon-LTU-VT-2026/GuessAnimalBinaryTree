namespace GuessAnimalBinaryTree
{
    using System;

    class Program
    {
        static void Main()
        {
            // Roten i trädet: första frågan
            QuestionNode root = new QuestionNode("Har djuret päls?", "katt", "orm");

            // Vänster gren: om svaret är ja
            root.Yes = new QuestionNode("Morrar det ofta?", "katt", "hund");

            // Höger gren: om svaret är nej
            root.No = new QuestionNode("Har det fjäll?", "orm", "fisk");

            Console.WriteLine("Tänk på ett djur och svara med ja eller nej.\n");
            Play(root);
        }

        static void Play(QuestionNode node)
        {
            // Om vi har kommit till en lövnod är det en gissning
            if (node.IsAnswer)
            {
                Console.WriteLine($"Är det en {node.Text}?");

                Console.Write("Svar (ja/nej): ");
                string answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "ja")
                    Console.WriteLine("Jag vann!");
                else
                    Console.WriteLine("Jag gissade fel.");
                return;
            }

            // Annars är noden en fråga
            Console.WriteLine(node.Text);
            Console.Write("Svar (ja/nej): ");
            string reply = Console.ReadLine()?.Trim().ToLower();

            if (reply == "ja")
                Play(node.Yes);
            else
                Play(node.No);
        }
    }

    class QuestionNode
    {
        public string Text { get; set; }
        public QuestionNode Yes { get; set; }
        public QuestionNode No { get; set; }

        public bool IsAnswer => Yes == null && No == null;

        public QuestionNode(string text, string yesAnswer, string noAnswer)
        {
            Text = text;
            Yes = new QuestionNode(yesAnswer);
            No = new QuestionNode(noAnswer);
        }

        private QuestionNode(string answer)
        {
            Text = answer;
        }
    }
}
