using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LR3MAT;

namespace LR3MAT_ALT
{
    struct Solution 
    { 
        public int x;
        public bool flag;
        public Solution(int x, bool flag)
            { this.x = x; this.flag = flag; }
    }
    public class Branches_and_borders : Simplex_Table
    {
        TreeNode branch;
        double[] c;
        double[,] A;
        double[] b;
        string[] b_sign;
        Solution is_int(double[] table)
        {
            for (int i = 0; i < table.Length; i++) if (Math.Round(table[i], 2) % 1 != 0) return new Solution(i, false);
            return new Solution(0, true);
        }
        public Branches_and_borders(double[] c, double[,] A, double[] b, string[] b_sign, string mode = "max", TreeNode? branch = null) : base(c, A, b, b_sign, mode)
        {
            this.c = c;
            this.A = A;
            this.b = b;
            this.b_sign = b_sign;
            if (branch == null) this.branch = new TreeNode("Дерево решений");
            else this.branch = branch;
        }
        public void simplex_method()
        {
            int Flag0 = base.simplex_method();
            TreeNode branch_new;
            if (Flag0 != 0)
            {
                string Error = "";
                if (Flag0 == 1) Error = "не имеет допустимых решений";
                else if (Flag0 == 2) Error = "функция F неограничена снизу";
                branch_new = new TreeNode($"Задача не решается {Error} - Конец ветви");
                Console.WriteLine($"Задача не решается {Error}\nКонец ветви");
            }
            else
            {
                string str = base.end_string();
                branch_new = new TreeNode(str);
                Solution flag1 = is_int(this.end_variables);
                if (flag1.flag)
                {
                    TreeNode branch_new_instruction = new TreeNode("Найдено целое решение - Конец ветви");
                    Console.WriteLine("Найдено целое решение\nКонец ветви");
                    branch_new.AddChild(branch_new_instruction);
                }
                else
                {
                    TreeNode branch_new_instruction = new TreeNode($"Решение не является целым,X{flag1.x + 1} = {this.end_variables[flag1.x]} дробное");
                    Console.WriteLine($"Решение не является целым,X{flag1.x + 1} = {this.end_variables[flag1.x]} дробное");
                    double[,] new_A = new double[A.GetLength(0) + 1,A.GetLength(1)];
                    for (int i = 0; i < A.GetLength(0); ++i)
                    {
                        for (int j = 0; j < A.GetLength(1); ++j)
                        {
                            new_A[i, j] = A[i, j];
                        }
                    }
                    new_A[A.GetLength(0), flag1.x] = 1;
                    double[] new_b = new double[b.Length+1];
                    string[] new_b_sign = new string[b_sign.Length + 1];
                    for (int i = 0; i < b.Length; ++i) 
                    { 
                        new_b[i] = b[i]; 
                        new_b_sign[i] = b_sign[i];
                    }
                    new_b[b.Length] = Math.Floor(this.end_variables[flag1.x]);
                    new_b_sign[b.Length] = "<="; 
                    TreeNode branch_new_branch = new TreeNode($"Ветвь X{flag1.x + 1} <= {Math.Floor(this.end_variables[flag1.x])}");
                    Console.WriteLine($"Ветвь X{flag1.x + 1} <= {Math.Floor(this.end_variables[flag1.x])}");
                    Branches_and_borders branch1 = new Branches_and_borders(c, new_A, new_b, new_b_sign, mode, branch_new_branch);
                    branch1.simplex_method();
                    branch_new_instruction.AddChild(branch_new_branch);
                    new_b[b.Length] = Math.Floor(this.end_variables[flag1.x]) + 1;
                    new_b_sign[b.Length] = ">=";
                    branch_new_branch = new TreeNode($"Ветвь X{flag1.x + 1} >= {Math.Floor(this.end_variables[flag1.x]) + 1}");
                    Console.WriteLine($"Ветвь X{flag1.x + 1} >= {Math.Floor(this.end_variables[flag1.x]) + 1}");
                    Branches_and_borders branch2 = new Branches_and_borders(c, new_A, new_b, new_b_sign, mode, branch_new_branch);
                    branch2.simplex_method();
                    branch_new_instruction.AddChild(branch_new_branch);
                    branch_new.AddChild(branch_new_instruction);
                }
            }
            this.branch.AddChild(branch_new);
        }
        public void print_Tree()
        {
            Console.WriteLine("\n\n");
            TreePrinter.PrintTree(this.branch);
            Console.WriteLine("\n\n");
        }
        public void Brute_force()
        {
            int max_arg = 10;
            for (int x1 = 0; x1 < max_arg; x1++)
            {
                for (int x2 = 0; x2 < max_arg; x2++)
                {
                    for (int x3 = 0; x3 < max_arg; x3++)
                    {
                        bool f = true;
                        for (int i = 0; i < this.A.GetLength(0); i++)
                        {
                            if (x1 * this.A[i, 0] + x2 * this.A[i, 1] + x3 * this.A[i, 2] > this.b[i]) { f = false; break; }
                        }
                        if (f)
                        {
                            int F = (int)(x1 * this.c[0] + x2 * this.c[1] + x3 * this.c[2]);
                            Console.WriteLine($"X1={x1}, X2={x2}, X3={x3}, F={F}");
                        }
                    }
                }
            }
        }
    }
}
