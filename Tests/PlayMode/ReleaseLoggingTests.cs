#undef DEBUG_ENABLED
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Juahn.V2.Logging.Tests
{
    public sealed class ReleaseLoggingTests
    {
        [Test]
        public void DiagnosticOverloadsDoNotEvaluateArguments()
        {
            int calls = 0;
            RLog.LogFormat((Object)null, "{0}", ++calls);
            RLog.LogFormat(LogType.Log, LogOption.None, null, "{0}", ++calls);
            RLog.LogWarningFormat((Object)null, "{0}", ++calls);
            RLog.Assert(++calls != 0, "assert", (Object)null);
            RLog.AssertFormat(++calls != 0, (Object)null, "{0}", calls);
            RLog.LogAssertion(++calls, null);
            RLog.LogAssertionFormat((Object)null, "{0}", ++calls);
            Assert.That(calls, Is.Zero);
        }

        [Test]
        public void ErrorFormatRemainsAvailableWithContext()
        {
            LogAssert.Expect(LogType.Error, "release error 1");
            int calls = 0;
            RLog.LogErrorFormat((Object)null, "release error {0}", ++calls);
            Assert.That(calls, Is.EqualTo(1));
        }
    }
}
