# com.juahn.v2.logging

JuahnFrameworkV2의 **릴리즈 안전(release-safe) 로거** 패키지. BunkerDefense의 `RLog`를 이식·네임스페이스화한 것.

## 핵심 아이디어
- `RLog`은 `UnityEngine.Debug`를 상속한다 → `Debug`의 모든 멤버를 그대로 쓰면서 로그 정책만 덮어쓴다.
- `Log` / `LogWarning` / `LogFormat` / `Assert` 계열은 `[Conditional("DEBUG_ENABLED")]`로 표시 → **`DEBUG_ENABLED`가 정의되지 않은 릴리즈 빌드에서는 호출 자체가 컴파일러 레벨에서 제거**된다. 호출부의 문자열 보간(`$"..."`)조차 평가되지 않아 **zero-cost**.
- `LogError` / `LogException` / `LogErrorFormat`은 `[Conditional]`을 붙이지 않음 → **릴리즈에서도 유지**(크래시 리포팅·에러 추적 필수).

## 설치
```
https://github.com/armadimon/com.juahn.v2.logging.git
```
(UPM: Package Manager → Add package from git URL)

## 전제: DEBUG_ENABLED 정의
개발 빌드에서 `Log`/`LogWarning`을 출력하려면 스크립팅 정의 심볼 **`DEBUG_ENABLED`**를 켜야 한다:
- Player Settings → Scripting Define Symbols에 `DEBUG_ENABLED` 추가, 또는
- 소비 asmdef의 `versionDefines`/`defineConstraints`, 또는 `csc.rsp`.

정의하지 않으면 `LogError`/`LogException`만 출력된다(의도된 동작 — 릴리즈 기본값).

## 사용
```csharp
using Juahn.V2.Logging;

RLog.Log($"플레이어 입장: {playerId}");        // 릴리즈에서 완전 제거(보간도 미평가)
RLog.LogWarning("재화 부족");                   // 릴리즈에서 제거
RLog.LogError($"저장 실패: {ex.Message}");       // 릴리즈에서도 유지
RLog.LogException(ex);                          // 릴리즈에서도 유지
```

무마찰(zero-friction) 전역 접근을 원하면 소비 프로젝트에서:
```csharp
global using static Juahn.V2.Logging.RLog;   // 이후 Log(...)/LogError(...) 직접 호출
```

## 서비스 문서
- [RLog](Documentation~/RLog.md)

## 독립성
다른 juahn 패키지에 의존하지 않는다. 단독 사용 가능.
