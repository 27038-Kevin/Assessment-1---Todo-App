namespace TodoApp.Exceptions
{
    public class PastDateException : Exception
    {
        public PastDateException() : base() { }

        public PastDateException(string message) : base(message) { }

        public PastDateException(string message, Exception innerException) : base(message, innerException) { }
    }
}
