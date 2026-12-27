namespace advanced_C01.route;

public static class Helper
{
    #region q4
//Q4: What is a generic method? Write Swap<T> method.
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
    #endregion

    #region q5
//Q5: Write a generic method FindMax<T> that finds maximum
// value
    public static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }

    #endregion
}