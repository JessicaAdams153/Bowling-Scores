using System.Collections.Generic;

namespace Bowling_Scores
{
    public class Frame
    {
        public string firstType { get; set; }
        public int firstScore { get; set; }
        public string secondType { get; set; }
        public int secondScore { get; set; } = 0;
        public string thirdType {  get; set; }
        public int thirdScore { get; set; } = 0;
        public int currentScore { get; set; }
        public bool lastFrame { get; set; } = false;
        public override string ToString()
        {
            string scores = "";
            if (firstType == "X")
            {
                scores =  "  X|";
            }
            else
            {
                string firstString = firstType == null ? Convert.ToString(firstScore) : firstType;
                string secondString = secondType == null ? Convert.ToString(secondScore) : secondType;
                scores = $"{firstString} {secondString}|";
            }
            // last frame
            if (thirdType != null || thirdScore != 0)
            {
                string firstString = firstType == null ? Convert.ToString(firstScore) : firstType;
                string secondString = secondType == null ? Convert.ToString(secondScore) : secondType;
                string thirdString = thirdType == null ? Convert.ToString(thirdScore) : thirdType;
                scores = $"{firstString} {secondString} {thirdString}|";
            }
            return scores.PadLeft(6);
        }
    }
}
