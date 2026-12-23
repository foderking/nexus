using Nexus.Core.Models;
using Xunit.Sdk;

namespace Nexus.Core.Tests;

public static class AssertExtensions
{
    extension(Assert)
    {
        public static E IsFailure<T,E>(NexusResult<T, E> result, E expectedError) where E: NexusError {
            if (result is not Failure<E>(var actualError)) {
                throw IsTypeException.ForMismatchedType(
                    typeof(Failure<E>).FullName ?? nameof(Failure<>),
                    result.GetType().FullName
                );
            }

            if (!Equals(actualError, expectedError))
            {
                throw EqualException.ForMismatchedValues(
                    expectedError,
                    actualError
                );
            }

            return actualError;
        }

        public static T IsSuccess<T, E>(NexusResult<T, E> result)
            where E : NexusError {
            if (result is Success<T>(var succ))
                return succ;
            
            throw IsTypeException.ForMismatchedType(
                typeof(Success<T>).FullName ?? nameof(Success<T>),
                result.GetType().FullName
            );
        }

        public static T IsSome<T>(NexusOption<T> result) {
            if (result is Some<T>(var val))
                return val;
            throw IsTypeException.ForMismatchedType(
                typeof(Some<T>).FullName ?? nameof(Success<T>),
                result.GetType().FullName
            );
        }
        
        public static void IsNone<T>(NexusOption<T> result) {
            if (result.IsSome)
                throw IsTypeException.ForMismatchedType(
                    typeof(Some<T>).FullName ?? nameof(Success<T>),
                    result.GetType().FullName
                );
        }
        
    }
}