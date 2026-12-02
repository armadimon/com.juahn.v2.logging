# Changelog

All notable changes to this package are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.1] - 2026-12-02

- Apply the caller’s DEBUG_ENABLED policy to contextual, severity-formatted and assertion overloads. LogError, LogErrorFormat and LogException remain available in release builds.

## [0.1.0] - 2026-07-21

### Added

- Initial release. `RLog` release-safe logger (namespace `Juahn.V2.Logging`), ported from BunkerDefense.
- `Log`, `LogWarning`, `LogFormat`, `LogWarningFormat`, `Assert`, `LogAssertion` are stripped in release
  builds via `[Conditional("DEBUG_ENABLED")]`.
- `LogError`, `LogErrorFormat`, `LogException` are retained in release builds for crash reporting.
