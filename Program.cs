namespace _2020_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("開始測試自訂 Exception");
                ThrowMyException();
            }
            catch (MyException ex)
            {
                Console.WriteLine($"捕捉到 MyException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"捕捉到一般 Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("程式結束");
            }
        }

        static void ThrowMyException()
        {
            // 丟出自訂例外
            throw new MyException("這是自訂例外訊息");
        }
    }

    // 自訂 Exception 類別
    class MyException : Exception
    {
        public MyException(string msg) : base(msg) { }
    }
}
