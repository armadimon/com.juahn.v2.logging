#define DEBUG_ENABLED
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Juahn.V2.Logging.Tests
{
    public sealed class DebugLoggingTests
    {
        [Test]
        public void ContextAndSeverityOverloadsForwardInDebugCallers()
        {
            LogAssert.Expect(LogType.Log, "debug context 1");
            LogAssert.Expect(LogType.Warning, "debug severity 2");
            LogAssert.Expect(LogType.Warning, "debug warning 3");
            int calls = 0;
            RLog.LogFormat((Object)null, "debug context {0}", ++calls);
            RLog.LogFormat(LogType.Warning, LogOption.NoStacktrace, null, "debug severity {0}", ++calls);
            RLog.LogWarningFormat((Object)null, "debug warning {0}", ++calls);
            Assert.That(calls, Is.EqualTo(3));
        }
    }
}
