# 🎮 PJOne


---

## 🛠️ 개발 환경 및 스택

| 항목 | 내용                    |
|---|-----------------------|
| **Engine** | Unity 6000.3.7f1 LTS  |
| **Language** | C#                    |
| **IDE** | Visual Studio / Rider |
| **Platform** | PC (Windows)          |

---


## 🏷️ 파일 명명 규칙 (Naming Convention)

모든 명칭은 **PascalCase** 적용. 기능명을 앞에, 역할 구분자를 뒤에 붙인다.

| 분류 | 규칙 | 예시 |
|---|---|---|
| **Script** | 기능명 그대로 | `PlayerMovement.cs`, `CameraController.cs` |
| **Interface** | `I` 접두사 | `IAttackable.cs`, `IDamageable.cs` |
| **ScriptableObject** | 대상명 + `Data` | `UnitData.cs`, `WeaponData.cs` |
| **Prefab** | 오브젝트명 그대로 | `HealPack.prefab` |

---

## 📝 커밋 컨벤션 (Commit Convention)

```
태그: [작업대상] 세부내용
```

| 태그 | 설명 | 예시 |
|---|---|---|
| `Add` | 새로운 기능, 신규 에셋 추가 | `Add: [Player] 대시 스킬 추가` |
| `Fix` | 버그 수정 | `Fix: [HealPack] 힐팩 중복 획득 버그 수정` |
| `Mod` | 코드 수정, 구조 변경, 밸런싱 | `Mod: [Enemy] 이동 속도 하향 (3 → 2)` |
| `Clean` | 주석·파일 정리, 미사용 에셋 삭제 | `Clean: [Scripts] 테스트 스크립트 제거` |

---

## 🚩 마일스톤 (Milestone)

| # | 목표 | 상태 |
|---|---|---|
| M1 | 프로젝트 세팅 및 기본 구조 구성 | ✅ 완료 |
| M2 | 플레이어 이동 및 기본 전투 구현 | ✅ 완료 |
| M3 | 힐팩 등 인터랙터블 오브젝트 완성 | ✅ 완료 |

