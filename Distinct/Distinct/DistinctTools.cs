/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1AHIF
*--------------------------------------------------------------
*              Eymen Sevim
*--------------------------------------------------------------
* Description: (Array-)Distinct with UnitTests
*--------------------------------------------------------------
*/

using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Distinct
{
    public static class DistinctTools
    {
        public static bool IsDistinct(int[] ar)
        {
            int[] distinctArray = Distinct(ar);
            if (distinctArray.Length == ar.Length)
            {
                return true;
            }
            return false;
        }

        public static int[] Distinct(int[] ar)
        {
            int[] temp = new int[ar.Length];
            int idx = 0;

            for (int i = 0; i < ar.Length; i++)
            {
                bool exists = false;
                for (int j = 0; j < temp.Length; j++)
                {
                    exists = exists || temp[j] == ar[i];
                }
                if (!exists)
                {
                    temp[idx] = ar[i];
                    idx++;
                }
            }

            int[] result = new int[idx];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = temp[i];
            }
            return result;

        }
        public static int[] Duplicate(int[] ar)
        {
            int[] counts = new int[ar.Length];
            int duplicateCount = 0;
            for (int i = 0; i < ar.Length; i++)
            {
                int current = ar[i];
                int currentCount = 0;
                for (int j = 0; j < ar.Length; j++)
                {
                    if (current == ar[j])
                    {
                        currentCount++;
                    }
                }
                if (currentCount > 1)
                {
                    duplicateCount++;
                }
                counts[i] = currentCount;
            }

            int[] duplicates = new int[duplicateCount];
            int idx = 0;
            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] > 1)
                {
                    duplicates[idx] = ar[i];
                    idx++;
                }
            }

            return Distinct(duplicates);
        }

    }
}

