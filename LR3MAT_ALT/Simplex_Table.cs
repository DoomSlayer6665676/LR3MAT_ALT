using ConsoleTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR3MAT_ALT
{
    //Вспомогательная структура
    struct Support
    {
        public bool Switch;
        public int index;
        public Support(bool B, int i) { this.Switch = B; this.index = i; }
        private static readonly long NegativeZeroBits =
    BitConverter.DoubleToInt64Bits(-0.0); //Битовое представление отрицательного нуля
        public static bool IsNegativeZero(double x) //Проверка на отрицательный 0
        {
            return BitConverter.DoubleToInt64Bits(x) == NegativeZeroBits;
        }
    }
    //Главный класс
    public class Simplex_Table
    {
        Support Negative_in_free_members_column()
        {
            for (int i = 0; i < basis.Length; i++)
            {
                if (Table[i, 0] < 0)
                {
                    return new Support(true, i);
                }
            }
            return new Support(false, -1);
        }
        Support Positive_in_last_row()
        {
            for (int i = 0; i < free_variables.Length; i++)
            {
                if (Table[basis.Length, i + 1] > 0)
                {
                    return new Support(true, i + 1);
                }
            }
            return new Support(false, -1);
        }
        protected string[] basis;
        protected string[] free_variables;
        protected double[,] Table;
        protected double[] end_variables;
        protected string mode;
        int[] last_iter = new int[2];
        public Simplex_Table(double[] c, double[,] A, double[] b, string[] b_sign, string mode = "max") 
        {
            //Заполняем верхнюю строчку с x(типо х1, х2, х3 и т.д.)
            free_variables = new string[c.Length];
            for (int i = 0; i < c.Length; i++) free_variables[i] = $"X{i + 1}";
            //Заполняем левый столбец с x(x4, x5, x6)
            basis = new string[b.Length];
            for (int i = 0; i < b.Length; i++) basis[i] = $"X{c.Length + 1 + i}";
            //Заполняем таблицу
            Table = new double[b.Length + 1, c.Length + 1];
            for (int i = 0;i < A.GetLength(0); i++)
            {
                //обрабатываем знак неравенстваа
                int _sign = 1;
                if (b_sign[i] == ">=") _sign = -1;
                //запись Si0
                Table[i, 0] = _sign * b[i];
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    //запись строки A[i, ...]
                    Table[i, j + 1] = _sign * A[i, j];
                }
            }
            //записываем строчку F
            Table[b.Length, 0] = 0; //записываем первый элемент == 0
            int sign = 1;
            if (mode == "min") sign = -1; //учитываем максимизацию\минимизыцию
            for (int i = 0; i < c.Length; i++) Table[b.Length, i+1] = sign * c[i];
            end_variables = new double[c.Length];
            this.mode = mode;
        }
        public void Print()
        {
            //Задаём верхнюю строчку и размечаем столбцы
            string[] start = new string[free_variables.Length + 2];
            start[0] = "X";
            start[1] = "Si0";
            for (int i = 0; i < free_variables.Length; i++)
            {
                start[i+2] = free_variables[i];
            }
            //Создаём тоблица начинаем заполнять размеченные столбцы
            var table = new ConsoleTable(start);
            for (int i = 0; i < Table.GetLength(0); i++)
            {
                string[] trow = new string[Table.GetLength(1)+1];
                if (i == Table.GetLength(0) - 1) trow[0] = "F";
                else trow[0] = $"{basis[i]}";
                for (int j = 0; j < Table.GetLength(1); j++)
                {
                    //Проверка на -0
                    if (Support.IsNegativeZero(Table[i, j])) trow[j + 1] = " 0.00";
                    else
                    {
                        if (Table[i, j] >= 0) trow[j + 1] += " "; //уравниваем -
                        trow[j + 1] += $"{Table[i, j]:F2}";
                    }
                }
                table.AddRow(trow);
            }
            table.Write(Format.Default);
            Console.WriteLine();
        }
        int iter(int x)
        {
            int y = -1;
            double mini = double.MaxValue;
            int counter = 0;
            for (int i = 0; i < basis.Length; i++)
            {
                if (Table[i, x] < 0) counter++;
                double relation = Table[i, 0] / Table[i, x];
                if (relation < mini && relation >= 0 
                    && ((last_iter[1] == x && last_iter[0] == i) != true)) { mini = relation; y = i; }
            }
            if (counter == basis.Length) { return 2; }
            if (mini == double.MaxValue) { return 1; }
            double[,] table2 = new double[Table.GetLength(0), Table.GetLength(1)];
            string _ = free_variables[x - 1];
            free_variables[x - 1] = basis[y];
            basis[y] = _;
            table2[y, x] = 1 / Table[y, x];
            last_iter[0] = y;
            last_iter[1] = x;
            for (int i = 0; i < Table.GetLength(1); i++) //Srj
            {
                if (i != x)
                {
                    table2[y, i] = Table[y, i] / Table[y, x];
                }
            }
            for (int i = 0; i < Table.GetLength(0); i++) //Sik
            {
                if (i != y)
                {
                    table2[i, x] = -Table[i, x] / Table[y, x];
                }
            }
            for (int i = 0; i < Table.GetLength(0); i++)
            {
                for (int j = 0; j < Table.GetLength(1); j++)
                {
                    if (j != x && i != y)
                    {
                        table2[i, j] = Table[i, j] - ((Table[y, j] * Table[i, x]) / Table[y, x]);
                    }
                }
            }
            Table = table2;
            return 0;
        }
        protected string end_string() 
        {
            string str = "";
            for (int i = 0; i < end_variables.Length; ++i)
            {
                str += $"X{i + 1} = {end_variables[i]}\t";
            }
            if (mode == "min") str += $"F = {Table[basis.Length, 0]}";
            else str += $"F = {-Table[basis.Length, 0]}";
            return str;
        }

        public int simplex_method()
        {
            this.Print();
            var Flag = Negative_in_free_members_column();
            while (Flag.Switch)
            {
                int x = -1;
                for (int i = 0; i < free_variables.Length; ++i) if (Table[Flag.index, i + 1] < 0) x = i + 1;
                if (x == -1) return 1; //Не имеет допустимых решений
                int Error = iter(x);
                if (Error == 0) this.Print();
                else if (Error == 1) return 1; //Не имеет допустимых решений
                else if (Error == 2) return 2; //Функция F неограничена снизу
                Flag = Negative_in_free_members_column();
            }
            Flag = Positive_in_last_row();
            while (Flag.Switch)
            {
                int Error = iter(Flag.index);
                if (Error == 0) this.Print();
                else if (Error == 1) return 1; //Не имеет допустимых решений
                else if (Error == 2) return 2; //Функция F неограничена снизу
                Flag = Positive_in_last_row();
            }
            for (int i = 0; i < basis.Length; ++i)
            {
                var n = int.Parse(basis[i][1].ToString());
                if (n <= free_variables.Length)
                {
                    end_variables[n - 1] = Table[i, 0];
                }
            }
            Console.WriteLine(end_string());
            return 0;
        }
    }
}
