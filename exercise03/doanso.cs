using System;

namespace exercise03
{
    internal class doanso
    {
        static void Main(string[] args)
        {
            game_engine();
        }
        static void game_engine()
        {
            int von = 100;
            int thang = 0, thua = 0;
            Console.WriteLine("Chao mung den voi tro choi doan so");
            Console.WriteLine("Ban dang co 100$ lam von");
            do
            {
                Console.WriteLine("Level:\n\tKho: 4 lan choi - gia tri 10$\n\tTrung Binh: 7 lan choi - gia tri 7$\n\tDe: 10 lan choi - gia tri 4$");
                Console.Write("\n\t[1 - Kho ; 2 - Trung Binh ; 3 - De]\n\tBan chon cap do nao: ");
                string s = Console.ReadLine();
                int level;
                while (!int.TryParse(s, out level) || level < 1 || level > 3)
                {
                    Console.Write("Nhap sai! Moi ban nhap lai: ");
                    s = Console.ReadLine();
                }
                level = Convert.ToInt32(s);
                int solanchoi = 10;
                solanchoi = level == 1 ? 4 : level == 2 ? 7 : 10;
                int diem = level == 1 ? 10 : level == 2 ? 7 : 4;
                Random rnd = new Random();
                int comp_num = rnd.Next(0, 100) + 1;
                bool win = false;
                for (int i = 0; i < solanchoi; i++)
                {
                    Console.Write("\n- Moi ban doan so (0 - 100): ");
                    s = Console.ReadLine();
                    int user_num;
                    while (!int.TryParse(s, out user_num) || user_num < 0 || user_num > 100)
                    {
                        Console.Write("Nhap sai! Moi ban nhap lai: ");
                        s = Console.ReadLine();
                    }
                    user_num = Convert.ToInt32(s);
                    if (user_num == comp_num)
                    {
                        win = true;
                        Console.WriteLine($"<< Chuc mung ban! >>");
                        break;
                    }
                    else if (user_num < comp_num)
                    {
                        Console.WriteLine("So ban doan nho hon so may tinh\n\t");
                    }
                    else
                    {
                        Console.WriteLine("So ban doan lon hon so may tinh\n\t");
                    }
                    Console.WriteLine("Ban con " + (solanchoi - i - 1) + " lan doan\n\t");
                }
                if (win)
                {
                    von= von + diem;
                    thang = thang + 1;
                    Console.WriteLine("So may tinh da chon la: " + comp_num);
                    Console.WriteLine($"Ban duoc cong {diem}$\nTong so von hien tai la {von}$");
                }
                else
                {
                    von = von - diem;
                    thua = thua + 1;
                    Console.WriteLine("So may tinh da chon la: " + comp_num);
                    Console.WriteLine($"Ban bi tru {diem}$\nTong so von hien tai la {von}$");
                }
                if (von <= 0)
                {
                    Console.WriteLine("Ban da het von de choi. Game Over!");
                    break;
                }
                Console.Write("Ban muon choi tiep khong ? <c/k>: ");
                string tl = Console.ReadLine();
                if (tl.ToLower().Equals("k"))
                {
                    Console.WriteLine("------ THONG KE KET QUA------\n\tSo lan thang: " + thang + "\n\tSo lan thua: " + thua + "\n\tTong so von hien tai: " + von + "$");
                    Console.WriteLine("bai bai. Hen gap lai lan sau!");
                    break;
                }
            } while (true);
        }
    }
}
