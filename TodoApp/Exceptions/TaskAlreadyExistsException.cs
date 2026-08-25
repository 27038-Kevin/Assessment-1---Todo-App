namespace TodoApp.Exceptions
{
    public class TaskAlreadyExistsException : Exception
    {
        public TaskAlreadyExistsException() : base() { }

        public TaskAlreadyExistsException(string message) : base(message) { }

        public TaskAlreadyExistsException(string message, Exception innerException) : base(message, innerException) { }
    }
}
