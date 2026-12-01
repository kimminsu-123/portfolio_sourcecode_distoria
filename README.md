# Distoria — 김민수 작성 코드

**Distoria**는 청강문화산업대학교 졸업작품으로 만든 PC 로그라이크 FPS입니다 (16인 팀, 프로그래머 3명, 2025.03 - 2025.11, Stove 출시).
저는 Technical Director이자 리드 프로그래머로 참여했습니다.

이 저장소는 팀 프로젝트 저장소에서 **제가 작성한 C# 스크립트만** 뽑아 원래 폴더 구조 그대로 옮긴 것입니다.
팀원 코드, 에셋, 씬, 프로젝트 설정은 들어 있지 않아서 **이 저장소만으로는 빌드되지 않습니다.**

- Unity 6000.2.9f1, URP, C#
- 주요 사용 기술: Job System (Physics Command), ScriptableObject, Custom Editor / Inspector, UniTask, FMOD

## 포트폴리오 페이지와 코드 위치

| 포트폴리오 섹션 | 주요 파일 |
|---|---|
| 물리 최적화 (Raycast → 총알별 Physics Command → PhysicsManager 일괄 처리) | `Core/Managers/PhysicsManager.cs`, `Core/Sensor/OptimizedSensor.cs`, `OptimizedSensorData.cs`, `OptimizedSensorModel.cs` |
| 총기 시스템 | `WeaponSystem/Base/WeaponBase.cs`, `WeaponSystem/Normal/WeaponNormal.cs`, `WeaponSystem/WeaponHandler.cs`, `WeaponSystem/Fire/FireStrategy.cs`, `ScriptableObjects/Spread/BaseSpreadDataSO.cs` |
| 탄창 시스템 | `WeaponSystem/Generator/MagazineGenerator.cs`, `WeaponSystem/Base/MagazineBase.cs`, `Core/Managers/WeaponManager.cs` |
| 총알 시스템 | `WeaponSystem/Base/BulletBase.cs`, `WeaponSystem/Normal/BulletNormal.cs`, `WeaponSystem/Normal/BulletHit/BulletHitHandler.cs`, `Core/Scanner/OverlapBlockScanner.cs` |
| 데이터 테이블 연동 | `Core/Managers/DatabaseManager.cs`, `ScriptableObjects/DataTables/DataTableSO.cs` |
| LivingEntity / HurtBox | `Core/Entity/LivingEntity.cs`, `Core/Entity/HurtBox.cs`, `Utils/Data.cs` |
| 몬스터 스포너 및 Custom Inspector | `Mob/Stage/MonsterStage.cs`, `MonsterArea.cs`, `MonsterSpawnPoint.cs`, `Mob/Stage/Editor/MonsterStageInspector.cs`, `ScriptableObjects/Pool/ObjectPoolSO.cs` |
| 석상 시스템 | `Interactables/Statue/StoneStatue.cs` 외, `Utils/Interfaces/IPredicate.cs` |
| 플레이어 액션 | `Player/Actions/PlayerInteractAction.cs`, `PlayerFireAction.cs`, `PlayerReloadAction.cs`, `PlayerEscAction.cs` |
| 애니메이션 이벤트 툴 | 별도 공개 저장소: [AnimationEventEditorToolkit](https://github.com/kimminsu-123/AnimationEventEditorToolkit) |

경로는 모두 `01_Scripts/` 아래 기준입니다.

### 물리 최적화 흐름

1. **1단계:** `Physics.Raycast` / `Physics.SphereCast` 동기 호출
2. **2단계:** 총알마다 Physics Command(SpherecastCommand)를 Job으로 따로 예약하고 기다림
3. **3단계:** `PhysicsManager`가 모든 총알의 요청을 모아 FixedUpdate마다 한 번에 Job으로 처리 (이 저장소의 코드)

2단계 → 3단계 측정 (Unity Profiler `FixedUpdate.ScriptRunBehaviourFixedUpdate`, 총알 1,000발, 프레임당 300프레임 중앙값, Unity 6000.0.32f1 Editor, i3-12100F / RTX 2060):

| | 2단계 | 3단계 |
|---|---|---|
| 처리 시간 (프레임당) | 324ms | 4.3ms |
| GC Alloc (프레임당) | 14.2MB | 420KB |

## 어떤 파일을 골랐나

팀 저장소의 커밋 기록으로 아래 두 조건을 **모두** 만족하는 파일만 넣었습니다.

1. 제가 처음 만든 파일 (이동·이름 변경 전의 최초 작성자 기준)
2. `git blame -w -M -C` 기준으로 현재 코드의 절반 넘는 줄을 제가 작성

그래서 제가 많이 고쳤더라도 팀원이 처음 만든 파일은 넣지 않았습니다. 서드파티 코드와 Unity가 자동 생성한 코드, 테스트 코드도 뺐습니다.

## 공개하면서 바꾼 부분

- `Core/ConfigLoader.cs`의 설정 파일 복호화 키 값은 `<REDACTED_16_CHAR_KEY>`로 가렸습니다. 코드 구조는 원본과 같습니다.
