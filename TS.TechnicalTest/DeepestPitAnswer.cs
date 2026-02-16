namespace TS.TechnicalTest;

public class DeepestPitAnswer
{
    public static int Solution(int[] points)
    {

        //check if the array is null or has less than 3 elements
        if (points == null || points.Length < 3)
            return -1;

        int maxDepth = -1;

        // loop through the points to get where the starting point
        for (int P = 0; P < points.Length - 2; P++)
        {
            // Check if decline starts above ground
            if (points[P] < 0)
                continue;

            int Q = P;
            bool foundValidQ = false;

            for (int i = P + 1; i < points.Length; i++)
            {

                // Check if we are still going down
                if (points[i] < points[i - 1])
                {
                    
                    Q = i;
                    foundValidQ = true;
                }
                else if (points[i] == points[i - 1])
                {
                    //flat area,stop
                    break;
                }
                else
                {
                    // Started increasing
                    break;
                }
            }

            if (!foundValidQ || Q == P)
                continue;


            // let's find the R point where it starts increasing again
            for (int R = Q + 1; R < points.Length; R++)
            {
                // Check if strictly increasing from Q to R
                bool IsIncrease = true;

                for (int i = Q + 1; i <= R; i++)
                {
                    if (points[i] <= points[i - 1])
                    {
                        IsIncrease = false;
                        break;
                    }
                }

                if (IsIncrease)
                {
                    //We Calculate the depth
                    int depthFromP = points[P] - points[Q];
                    int depthFromR = points[R] - points[Q];
                    int depth = Math.Min(depthFromP, depthFromR);

                    if (depth > maxDepth)
                    {
                        maxDepth = depth;
                    }
                }
                else
                {
                    // If we hit a flat or decreasing point, stop checking from this Q
                    break;
                }
            }
        }

        return maxDepth;

        throw new NotImplementedException("Not completed yet");
    }
}
