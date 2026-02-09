namespace Bowling_Scores
{
    class Program
    { 
        private static List<Frame> frames = null;
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Press enter to start or q to quit");
                string input = Console.ReadLine();
                if (input == "q")
                {
                    break;
                }
                // get scores
                GetScores();

                // calculate scores
                CalculateScores();

                // print out scores
                WriteScores();
            }
        }

        static void GetScores()
        {
            bool valid = true;
            do
            {
                Console.Write("File to be used (default is scores.txt): ");
                frames = new List<Frame>();
                string input = Console.ReadLine();
                string file = input != "" ? input : "scores.txt";
                string directory = Directory.GetCurrentDirectory().Replace("\\bin\\Debug\\net7.0", "");
                StreamReader sr = new StreamReader(directory + "\\" + file);
                string line = sr.ReadLine();
                try
                {
                    while (line != null)
                    {
                        List<string> splitLine = line.Split(" ").ToList();
                        Frame frame = new Frame();
                        // first score
                        string first = splitLine[0];
                        // second score
                        string second = splitLine.Count > 1 ? splitLine[1] : "";
                        if (first == "X")
                        {
                            frame.firstType = "X";
                            frame.firstScore = 10;
                        }
                        else if (first == "-")
                        {
                            frame.firstType = "-";
                            frame.firstScore = 0;
                        }
                        else if (first == "F")
                        {
                            frame.firstType = "F";
                            frame.firstScore = 0;
                        }
                        else if (first.StartsWith("S"))
                        {
                            frame.firstType = first;
                            frame.firstScore = Convert.ToInt32(first[1]);
                        }
                        else
                        {
                            frame.firstScore = Convert.ToInt32(first);
                        }
                        // second score
                        if (second == "-")
                        {
                            frame.secondType = "-";
                            frame.secondScore = 0;
                        }
                        else if (second == "F")
                        {
                            frame.secondType = "F";
                            frame.secondScore = 0;
                        }
                        else if (second == "/")
                        {
                            frame.secondType = "/";
                            frame.secondScore = 10 - frame.firstScore;
                        }
                        else if (second == "X")
                        {
                            frame.secondType = "X";
                            frame.secondScore = 10;
                        }
                        else if (second != "")
                        {
                            frame.secondScore = Convert.ToInt32(second);
                        }
                        //last frame
                        string third = splitLine.Count > 2 ? splitLine[2] : "";
                        if (third == "X")
                        {
                            frame.thirdType = "X";
                            frame.thirdScore = 10;
                        }
                        else if (third == "F")
                        {
                            frame.thirdType = "F";
                            frame.thirdScore = 0;
                        }
                        else if (third == "-")
                        {
                            frame.thirdType = "-";
                            frame.thirdScore = 0;
                        }
                        else if (third != "")
                        {
                            frame.thirdScore = Convert.ToInt32(third);
                        }

                        frames.Add(frame);
                        line = sr.ReadLine();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid file format");
                    valid = false;
                }
            } while (!valid);
        }

        static void CalculateScores()
        {
            // frames 1-9
            for (int i = 0; i < frames.Count-1; i++)
            {
                Frame frame = frames[i];
                int currentScore = frame.firstScore + frame.secondScore;
                if (i > 0)
                {
                    currentScore += frames[i - 1].currentScore;
                }
                // strike
                if (frame.firstType == "X")
                {
                    currentScore += GetNextScores(i+1, 2);
                }
                // spare
                if (frame.secondType == "/")
                {
                    currentScore += GetNextScores(i+1, 1);
                }
                frame.currentScore = currentScore;
            }
            // last frame
            Frame lastFrame = frames[9];
            int totalScore = lastFrame.firstScore + lastFrame.secondScore + lastFrame.thirdScore + frames[8].currentScore;
            lastFrame.currentScore = totalScore;
        }

        static int GetNextScores(int index, int count)
        {
            int nextScores = frames[index].firstScore;
            if (count == 2)
            {
                if (frames[index].firstType == "X")
                {
                    if (index == 9)
                    {
                        nextScores += frames[index].secondScore;
                    }
                    else
                    {
                        nextScores += frames[index + 1].firstScore;
                    }
                } else
                {
                    nextScores += frames[index].secondScore;
                }
            }
            return nextScores;
        }

        static void WriteScores()
        {
            Console.WriteLine("  1  |  2  |  3  |  4  |  5  |  6  |  7  |  8  |  9  |  10 |");
            Console.WriteLine("------------------------------------------------------------");
            foreach(Frame frame in frames)
            {
                Console.Write(frame);
            }
            Console.WriteLine();
            foreach(Frame frame in frames)
            {
                string score = Convert.ToString(frame.currentScore).PadLeft(5);
                Console.Write($"{score}|");
            }
            Console.WriteLine("\n");
        }
    }
}