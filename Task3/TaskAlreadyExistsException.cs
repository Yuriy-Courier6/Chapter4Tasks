using System;

namespace Task3
{
    public class TaskAlreadyExistsException : Exception
    {
        public TaskAlreadyExistsException(string message) : base(message)
        {
        }
    }
}