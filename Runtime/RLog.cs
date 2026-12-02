using System;
using System.Diagnostics;
using UDebug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using UnityEngine;

namespace Juahn.V2.Logging
{
    /// <summary>
    /// Release-safe 로거. Release 빌드(DEBUG_ENABLED 미정의)에서 Log/LogWarning 계열 호출이
    /// 컴파일러 레벨에서 제거된다. [Conditional] 어트리뷰트 덕분에 호출부의 문자열 보간($"...")조차
    /// 평가되지 않아 zero-cost가 보장된다. LogError/LogException은 릴리즈에서도 유지(크래시 리포팅용).
    ///
    /// 사용 전제: 개발 빌드에서 스크립팅 정의 심볼 "DEBUG_ENABLED"를 켜야 Log/Warning이 출력된다.
    /// (Player Settings > Scripting Define Symbols, 또는 asmdef의 defineConstraints/versionDefines,
    /// 또는 csc.rsp). 정의하지 않으면 에러/예외 로그만 남는다.
    ///
    /// UnityEngine.Debug를 상속하므로 Debug의 나머지 멤버(DrawLine 등)도 그대로 사용할 수 있다.
    /// </summary>
    public class RLog : UDebug
    {
        private const string DEBUG_SYMBOL = "DEBUG_ENABLED";

        [Conditional(DEBUG_SYMBOL)]
        public static new void Assert(bool condition)
        {
            UDebug.Assert(condition);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Assert(bool condition, Object context)
        {
            UDebug.Assert(condition, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Assert(bool condition, string message)
        {
            UDebug.Assert(condition, message);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Assert(bool condition, object message, Object context)
        {
            UDebug.Assert(condition, message, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Assert(bool condition, string message, Object context)
        {
            UDebug.Assert(condition, message, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Assert(bool condition, object message)
        {
            UDebug.Assert(condition, message);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Log(object message, Object context)
        {
            UDebug.Log(message, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void Log(object message)
        {
            UDebug.Log(message);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogAssertion(object message, Object context)
        {
            UDebug.LogAssertion(message, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogAssertion(object message)
        {
            UDebug.LogAssertion(message);
        }

        // LogError: 릴리즈 빌드에서도 유지 (크래시 리포팅, 에러 추적에 필수)
        public static new void LogError(object message)
        {
            UDebug.LogError(message);
        }

        // LogError: 릴리즈 빌드에서도 유지
        public static new void LogError(object message, Object context)
        {
            UDebug.LogError(message, context);
        }

        // LogErrorFormat: 릴리즈 빌드에서도 유지
        public static new void LogErrorFormat(string format, params object[] args)
        {
            UDebug.LogErrorFormat(format, args);
        }

        // LogException: 릴리즈 빌드에서도 유지 (크래시 리포팅 필수)
        public static new void LogException(Exception exception)
        {
            UDebug.LogException(exception);
        }

        // LogException: 릴리즈 빌드에서도 유지
        public static new void LogException(Exception exception, Object context)
        {
            UDebug.LogException(exception, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogFormat(Object context, string format, params object[] args)
        {
            UDebug.LogFormat(context, format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogFormat(LogType logType, LogOption logOptions, Object context, string format, params object[] args)
        {
            UDebug.LogFormat(logType, logOptions, context, format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogFormat(string format, params object[] args)
        {
            UDebug.LogFormat(format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogWarning(object message, Object context)
        {
            UDebug.LogWarning(message, context);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogWarning(object message)
        {
            UDebug.LogWarning(message);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogWarningFormat(Object context, string format, params object[] args)
        {
            UDebug.LogWarningFormat(context, format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogWarningFormat(string format, params object[] args)
        {
            UDebug.LogWarningFormat(format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void AssertFormat(bool condition, string format, params object[] args)
        {
            UDebug.AssertFormat(condition, format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void AssertFormat(bool condition, Object context, string format, params object[] args)
        {
            UDebug.AssertFormat(condition, context, format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogAssertionFormat(string format, params object[] args)
        {
            UDebug.LogAssertionFormat(format, args);
        }

        [Conditional(DEBUG_SYMBOL)]
        public static new void LogAssertionFormat(Object context, string format, params object[] args)
        {
            UDebug.LogAssertionFormat(context, format, args);
        }
    }
}
