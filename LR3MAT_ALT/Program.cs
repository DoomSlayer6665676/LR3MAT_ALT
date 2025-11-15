using LR3MAT_ALT;
class Program
{
    static void Main(string[] args)
    {
        double[] c = { 2, 5, 3 };
        double[] b = { 6, 6, 2 };
        double[,] A = { {2,1,2 }, {1,2,0 }, {0,0.5,1 } };
        string[] sign = { "<=", "<=", "<=" };
        Branches_and_borders Table = new Branches_and_borders(c, A, b, sign, "max");
        Table.simplex_method();
        Table.print_Tree();
        Table.Brute_force();
    }
}