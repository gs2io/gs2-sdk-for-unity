using System;
using System.Linq;
using Gs2.Core.Exception;

namespace Gs2.Unity.Util
{
    public static class ReceiptErrors
    {
        public const string AlreadyGranted = "money2.event.transactionId.error.alreadyExists";

        public static bool IsAlreadyGranted(Exception exception)
        {
            for (var e = exception; e != null; e = e.InnerException) {
                if (e is AggregateException aggregate && aggregate.InnerExceptions.Count == 1) {
                    return IsAlreadyGranted(aggregate.InnerExceptions[0]);
                }
                if (e is Gs2Exception gs2 && gs2.Errors != null &&
                    gs2.Errors.Any(error => error?.Message == AlreadyGranted)) {
                    return true;
                }
            }
            return false;
        }
    }
}
