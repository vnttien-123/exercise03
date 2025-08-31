using System;
using System.Diagnostics.CodeAnalysis;
internal class taixiu
{
    public static void Main(string[] args)
    {
        dice_game();
    }
    static void dice_game()
    { 
        int von = 100;
        int thang = 0, thua = 0;
        Random rnd = new Random();
        do
        {
            Console.WriteLine("Chao mung den voi tro choi TAI/XIU");
            Console.WriteLine("Ban dang co 100$ lam von");
            int dice1 = rnd.Next(6) + 1;
            int dice2 = rnd.Next(6) + 1;
            int tong = dice1 + dice2;
            Console.WriteLine("Ban chon tai [t] hay xiu [x] hay so 5 [5]: ");
            string chon = Console.ReadLine().ToLower();
            Console.WriteLine($"Ket Qua: {dice1} + {dice2} = {tong}");
            string kq = tong > 5 ? "t" : tong < 5 ? "x" : "5";
            if (chon == kq)
            {
                if (tong == 5)
                {
                    von = von + 15;
                    thang = thang + 1;
                    Console.WriteLine("Chuc mung ban doan dung so 5! Ban duoc +15$");
                }
                else
                {
                    von = von + 5;
                    thang = thang + 1;
                    Console.WriteLine("Chuc mung ban da doan dung! Ban duoc +5$");
                }
            }
            else
            {
                von = von - 5;
                thua = thua + 1;
                Console.WriteLine("Rat tiec ban da doan sai! Ban bi -5$");
            }
            if (von <= 0)
            {
                Console.WriteLine("Ban da het tien! GAME OVER.");
                break;
            }
            Console.Write("Ban muon choi tiep khong ? <c/k>: ");
            string tl = Console.ReadLine();
            if (tl.ToLower().Equals("k"))
            {
                Console.WriteLine("------ THONG KE KET QUA------\n\tSo van thang: " + thang + "\n\tSo van thua: " + thua + "\n\tTong so von con lai: " + von + "$");
                Console.WriteLine("bai bai. Hen gap lai lan sau!");
                break;
            }
        } while (true);
    }
}