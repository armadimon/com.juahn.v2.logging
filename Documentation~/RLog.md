# RLog

`Juahn.V2.Logging.RLog` — `UnityEngine.Debug`를 상속한 릴리즈 안전 정적 로거.

## 왜 쓰나
Unity의 `Debug.Log($"...")`는 릴리즈 빌드에서도 **문자열 보간이 평가되고 호출이 남아** 런타임 비용이 든다. `RLog`은 개발용 로그를 `[Conditional("DEBUG_ENABLED")]`로 감싸 **릴리즈에서 호출 자체를 컴파일러가 제거**한다. 따라서:
- 개발 중: 평소처럼 자유롭게 로그.
- 릴리즈: 개발 로그는 흔적 없이 사라지고(보간 비용 0), 에러/예외 로그만 남는다.

## 동작 규칙

| 메서드 | `[Conditional("DEBUG_ENABLED")]` | 릴리즈에서 |
|--------|:--:|--|
| `Log`, `Log(msg, context)` | ✓ | 제거됨 |
| `LogWarning`, `LogWarningFormat` | ✓ | 제거됨 |
| `LogFormat` | ✓ | 제거됨 |
| `Assert`, `AssertFormat`, `LogAssertion`, `LogAssertionFormat` | ✓ | 제거됨 |
| `LogError`, `LogError(msg, context)` | ✗ | **유지** |
| `LogErrorFormat` | ✗ | **유지** |
| `LogException`, `LogException(ex, context)` | ✗ | **유지** |

`UnityEngine.Debug` 상속이므로 `RLog.DrawLine`, `RLog.Break` 등 `Debug`의 다른 멤버도 사용 가능.

컨텍스트를 받는 서식 오버로드에도 같은 호출부 규칙이 적용된다. `LogFormat(LogType, LogOption, …)`은 전달한 심각도에 관계없이 개발용이다. 릴리스에 남길 오류는 `LogErrorFormat`으로 기록한다.

## API 사용 예시
```csharp
public class RLog : UnityEngine.Debug
{
    [Conditional("DEBUG_ENABLED")] static void Log(object message);
    [Conditional("DEBUG_ENABLED")] static void Log(object message, Object context);
    [Conditional("DEBUG_ENABLED")] static void LogWarning(object message);
    [Conditional("DEBUG_ENABLED")] static void LogWarning(object message, Object context);
    [Conditional("DEBUG_ENABLED")] static void LogFormat(string format, params object[] args);
    [Conditional("DEBUG_ENABLED")] static void LogFormat(Object context, string format, params object[] args);
    [Conditional("DEBUG_ENABLED")] static void LogWarningFormat(string format, params object[] args);
    [Conditional("DEBUG_ENABLED")] static void LogWarningFormat(Object context, string format, params object[] args);
    [Conditional("DEBUG_ENABLED")] static void Assert(bool condition, object message);
    [Conditional("DEBUG_ENABLED")] static void LogAssertion(object message);

    static new void LogError(object message);                       // 릴리즈 유지
    static new void LogError(object message, Object context);       // 릴리즈 유지
    static new void LogErrorFormat(string format, params object[] args); // 릴리즈 유지
    static new void LogException(Exception exception);              // 릴리즈 유지
    static new void LogException(Exception exception, Object context);   // 릴리즈 유지
}
```

## 사용 예
```csharp
using Juahn.V2.Logging;

RLog.Log($"웨이브 {wave} 시작, 적 {count}마리");   // 릴리즈: 이 줄 전체가 사라짐(보간 미평가)
RLog.LogWarning("스킬 쿨다운 중");                  // 릴리즈: 제거
RLog.LogError($"세이브 로드 실패: {e}");            // 릴리즈: 유지
```

## 전제 조건
개발 빌드에서 로그를 보려면 **`DEBUG_ENABLED`** 스크립팅 정의 심볼을 켜야 한다. 안 켜면 에러/예외만 출력(릴리즈 기본 동작).

## 주의(gotcha)
- `[Conditional]`은 **호출부**를 제거한다. 즉 `int x = SideEffect();` 를 인자로 넘기면 릴리즈에서 그 인자 평가도 사라진다 → **로그 인자에 부수효과(side effect)를 넣지 말 것.**
- `LogError`/`LogException`은 릴리즈에서도 남으므로, 민감정보를 담지 말 것(크래시 리포트로 수집될 수 있음).
