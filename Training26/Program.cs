namespace Training26;

class Program {
   static void Main (string[] args) {
      List<int> lArr = [ 30, 31, 29, 32, 28, 27, 30, 25 ];

      var iCoolerDay = CoolerDayCheck(lArr);
      for(int i=0;i<iCoolerDay.Count;i++) {
         Console.Write (iCoolerDay[i]);
         if(i< iCoolerDay.Count-1)
            Console.Write(", ");
      }
   }

   public static List<int> CoolerDayCheck (List<int> lArr) {
      List<int> lReturn = new List<int>();

      for(int i = 0; i< lArr.Count;i++) {
         int count = 0;
         for(int j = i; j < lArr.Count; j++) {
            if (lArr[j] < lArr[i]) {
               lReturn.Add (count);
               break;
            }
            else
               count++;
         }
      }
      lReturn.Add (0);
      return lReturn;
   }
}
