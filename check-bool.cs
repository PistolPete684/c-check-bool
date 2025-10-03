using System;

public class Kata
{
  public static bool CheckForFactor(int num, int factor)
  {
    // code here
    return num % factor == 0;
    }
}


    // original idea
//     if (num % factor == 0) {
//       return true;
//     } else {
//       return false;


// public class Kata
// {
//   public static bool CheckForFactor(int num, int factor)
//   {
//     return num % factor != 0 ? false : true;
//   }
// }


// public class Kata
// {
//   public static bool CheckForFactor(int num, int factor) => num % factor == 0;
// }