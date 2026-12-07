using System;

namespace _Project.Develop.Runtime.Infrastructure.Serializer
{
    public class IncompatibleSaveException : Exception
    {
        public IncompatibleSaveException(string message) : base(message)
        {
        }

        public IncompatibleSaveException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}