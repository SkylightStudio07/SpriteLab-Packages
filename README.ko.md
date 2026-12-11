# Sprite Lab Unity Packages

Sprite Lab 캐릭터 리그용 Unity 패키지 모음입니다. 지금은 `com.skylight.sprite-lab` 하나가 있습니다. 캐릭터 레이어 폴더와 뼈 목록을 움직이는 프리팹으로 만들어 줍니다.

[English README](README.md)

## 패키지가 하는 일

- **"Rigging V2" 리그 가져오기**: `manifest.json`, `rig-v2.json`, `layers/`, `expressions/`가 든 폴더나 ZIP을 읽어 프리팹을 만듭니다. 레이어마다 스킨이 걸린 스프라이트(2D Animation `SpriteSkin`), 뼈 계층, 움직임을 담당하는 컴포넌트가 들어갑니다.
- **런타임 움직임**: 숨쉬기, 몸과 머리 흔들림, 머리카락, 동물 귀, 꼬리와 리본, 눈 깜빡임, 말할 때 벌리는 입, 몸짓 네 가지(끄덕, 갸웃, 들썩, 손 흔들기).
- **UI용 프리팹**: 같은 캐릭터를 Canvas 안에 그리는 `RawImage` 프리팹도 같이 만듭니다.
- 예전 형식인 "Rigging V1" ZIP(레이어만 있고 뼈 없음)도 가져옵니다.
- Windows에서는 Sprite Lab 사이트의 `spritelab-unity://` 링크를 받아 그 리그를 가져옵니다. 직접 켜기 전에는 꺼져 있습니다. [원클릭 링크](#원클릭-링크-windows)를 보세요.

## 리그는 어디서 나오나

- [gemini-nanobanana-rigging](https://github.com/SkylightStudio07/gemini-nanobanana-rigging): 일러스트 한 장을 레이어로 나누고 `export_rigv2.py`로 이 폴더를 써 주는 Claude Code 스킬.
- Sprite Lab 사이트. 같은 형식을 ZIP으로 내보냅니다.

Unity를 열기 전에 리그를 보고 싶으면 폴더를 [브라우저 뷰어](https://skylightstudio07.github.io/gemini-nanobanana-rigging/viewer/)에 끌어다 놓으세요. 이 임포터와 같은 규칙으로 움직입니다.

## 필요한 것

- Unity 2022.3 LTS 이상. 이 패키지는 Unity 6000.3과 2D Animation 13에서 매일 쓰고 있습니다.
- 2D Animation 패키지(9.0.4 이상). 이 패키지를 설치하면 Unity가 알아서 추가합니다.

## 설치

Unity에서 **Window > Package Manager > + > Add package from git URL**을 누르고 아래 주소를 붙여 넣습니다.

```
https://github.com/SkylightStudio07/SpriteLab-Packages.git?path=com.skylight.sprite-lab
```

또는 `com.skylight.sprite-lab` 폴더를 프로젝트의 `Packages` 폴더에 복사합니다.

## 리그 가져오기

**ZIP에서**: `Tools > Sprite Lab > Import Rigging V2 ZIP`. `manifest.json`과 `rig-v2.json`이 하위 폴더가 아니라 ZIP 맨 위에 있어야 합니다. 파일은 `Assets/RiggingV2/Imported/<ZIP 이름>_<시각>/`에 풀립니다.

**폴더에서**: 리그 폴더를 `Assets` 아래 아무 곳에나 복사하고, Project 창에서 그 폴더를 선택한 뒤 `Tools > Sprite Lab > Reimport Selected Rigging V2 Folder`를 실행합니다. `rig-v2.json`을 고친 뒤에도 같은 메뉴를 다시 실행하면 됩니다. 프리팹이 같은 경로에 저장되므로 씬의 참조가 유지됩니다.

어느 쪽이든 폴더에 프리팹 두 개가 생깁니다.

| 프리팹 | 쓰임 |
|---|---|
| `RiggingV2Avatar.prefab` | 월드용. `SpriteSkin`이 걸린 스프라이트, 100픽셀이 1유닛. |
| `RiggingV2Portrait.prefab` | UI용. Canvas 아래에 둡니다. 전용 카메라로 아바타를 `RawImage`에 그리며 Play 모드에서만 보입니다. 그 카메라용으로 31번 레이어를 씁니다. |

움직임 크기(흔들림, 숨쉬기, 팔 흔들림, 깜빡임 간격 등)는 컴포넌트의 필드입니다. UI 프리팹에서는 `RiggingV2Portrait`에서 맞추면 그것이 만들어 내는 아바타로 전달됩니다.

## 스크립트에서 쓰기

```csharp
using SpriteLab.RiggingV1;
using SpriteLab.RiggingV2;

GameObject avatar = portrait.AvatarInstance;          // 또는 RiggingV2Avatar.prefab 인스턴스

avatar.GetComponent<RiggingV2Avatar>().PlayGesture("nod");   // "nod", "tilt", "laugh", "wave"

var face = avatar.GetComponent<RiggingV1Avatar>();
face.SetEyeSmile(1f);      // 0 = 평소 눈, 1 = 웃는 눈
face.SetMouthOpen(0.6f);   // 0 = 다문 입, 1 = 다 벌린 입
face.SetEyeOpen(0f);       // 0 = 감은 눈, 1 = 뜬 눈
```

## 임포터가 알아보는 이름

임포터는 `manifest.json`의 레이어 `id`와 `rig-v2.json`의 뼈 이름을 보고 각 레이어가 어떻게 움직일지 정합니다. 리그에 없는 뼈는 건너뜁니다.

**뼈**

| 뼈 | 효과 |
|---|---|
| `hips`, `spine`, `chest`, `neck`, `head` | 필수. `hips`를 맨 처음에 적습니다. |
| `shoulder_l/r`, `arm_l/r`, `hand_l/r` | 팔 흔들림, 손 흔들기 몸짓. |
| `leg_l/r` (`knee_l/r`, `foot_l/r`) | 서 있을 때 체중 이동. 골반이 한쪽으로 옮겨 가며 기울고 발은 제자리. |
| `skirt_c`, `skirt_l`, `skirt_r` | 치마 흔들림. |
| `ear_l`, `ear_r` | 가끔 파닥이는 동물 귀. |
| `bust` | 숨쉬기를 조금 늦게 따라 출렁임. |
| `thigh_front`, `shin_swing`, `foot_front` | 꼬아 올린 다리. 정강이가 천천히 흔들림. |
| `swing_<이름>`, `swing_<이름>_tip` | 꼬리나 리본. 뿌리가 흔들리고 끝이 늦게 따라옴. |
| `flutter_<이름>` | 떠 있는 소품(나비). 떠돌며 날갯짓. |
| `hair_<파츠 id>` | 그 파츠의 자동 머리카락 뼈를 대신함. 예: 꼬리를 골반에 매달 때. |

**레이어 id**

| id | 효과 |
|---|---|
| `hair` 포함, 또는 `tail`이라는 단어 포함 | 전용 뿌리 뼈와 끝 뼈가 생기고 흔들림. |
| `eyewhite`, `irides`, `eyelash`로 시작 | 눈을 감거나 웃는 눈일 때 숨김. |
| `ear_l`, `ear_r`, `swing_*`, `flutter_*` | 같은 이름의 뼈를 따름. |
| `bust` 포함 | `bust`와 `chest`를 따름. |
| `leg_front` | 꼬아 올린 다리 뼈를 따름. |
| `prop_`로 시작 | 움직이지 않음(소파, 바닥의 동물). |
| `coat`로 시작 | 몸통을 따르고 아랫단은 골반을 따름. |
| `hand` 또는 `arm` 포함 | 골반 기준으로 자기 쪽 팔을 따름. |
| `leg`, `foot`, `shoe` 포함 | 다리 뼈를 따름. |
| `bottom`, `skirt` 포함 | 골반, 다리, 치마 뼈를 따름. |
| `top`, `object` 포함 | 몸통, 어깨, 손을 따름. |
| 얼굴 파츠(`face`, `head`, `eye`, `brow`, `nose`, `mouth`…) | 머리를 따름. |

**표정 id**: `eye_close*`(깜빡임), `eye_smile*`, `mouth_open`, `mouth_close`. 머리에 붙는 일반 스프라이트입니다.

## 원클릭 링크 (Windows)

Sprite Lab 사이트는 `spritelab-unity://` 링크로 리그를 Unity에서 열 수 있습니다. 이 기능은 `Tools > Sprite Lab > One-click Link > Enable for this project`를 실행하기 전에는 꺼져 있습니다. 패키지를 설치한 것만으로는 프로젝트 밖에 아무것도 쓰지 않습니다.

Enable은 두 가지를 합니다.

- `%LOCALAPPDATA%\SpriteLabUnityLink\`에 작은 스크립트, 에디터 경로, 프로젝트 경로를 씁니다. 그 프로젝트의 에디터가 열려 있는 동안에는 그 안의 heartbeat 파일도 2초마다 갱신합니다.
- Windows 사용자 계정에 `spritelab-unity://` 프로토콜을 등록합니다(`HKCU\Software\Classes\spritelab-unity`).

Enable을 실행한 프로젝트만 링크를 받습니다. 다른 프로젝트에서 Enable을 실행하면 링크가 그쪽으로 옮겨 갑니다. `Tools > Sprite Lab > One-click Link > Disable`은 레지스트리 항목과 저장해 둔 프로젝트 정보를 지우며, 다시 Enable을 실행할 때까지 꺼진 채로 있습니다.

링크는 HTTPS 주소(또는 이 컴퓨터)만 가리킬 수 있고, 호스트마다 첫 다운로드 전에 에디터가 물어봅니다.

## 참고

- 대화상자와 로그 문구는 한국어입니다.
- 에디터 코드는 Unity 2D Animation의 스프라이트 데이터 공급자를 쓰므로, 스킨 가중치는 각 레이어의 텍스처 임포트 설정에 저장됩니다.

## 라이선스

[MIT 라이선스](LICENSE)입니다.
