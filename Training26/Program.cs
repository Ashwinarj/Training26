using System.Numerics;

namespace Training26;

class Program {
   static void Main (string[] args) {
      int[][] iArr = { [8, 1, 6], [3, 5, 7], [4, 2, 9] };
      Console.WriteLine (isArrMagicSquare (iArr));
   }

   public static bool isArrMagicSquare (int[][] iArr) {
      int iSum, iPrevSum = 0, iDiagonalSum = 0, iDiagonalSumPrev = 0, iColSum = 0, iColSumPrev = 0;

      for (int i = 0; i < iArr.Length; i++) {
         iSum = 0;
         iColSum = 0;
         for (int j = 0; j < iArr[0].Length; j++) {
            iSum += iArr[i][j];
            iColSum += iArr[j][i];
            if (i == j)
               iDiagonalSum += iArr[i][j];
            if (i + j == iArr.Length - 1) {
               iDiagonalSumPrev += iArr[j][i];
            }
         }
         if (iPrevSum == 0)
            iPrevSum = iSum;
         else if (iPrevSum != iSum)
            return false;

         if (iColSumPrev == 0)
            iColSumPrev = iColSum;
         else if (iColSum != iColSumPrev)
            return false;
      }

      if (iDiagonalSum != iDiagonalSumPrev)
         return false;

      return true;
   }
}
