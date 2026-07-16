namespace Training26;

class Program {
   static void Main (string[] args) {
      string s = "(]";
      bool bVal = checkIsBracketValid (s);
      Console.WriteLine (bVal);
   }

   public static bool checkIsBracketValid(string s) {
      Stack<char> stChar = new Stack<char>();

      foreach (char c in s) {
         if (c == '[') { stChar.Push (']'); }
         else if (c=='(') { stChar.Push (')'); }
         else if (stChar.Peek() != c) { return false;}
         else { stChar.Pop (); }
      }
      return (stChar.Count == 0);
   }
}
