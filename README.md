# Sprite Lab Unity Packages

Unity packages for Sprite Lab character rigs. There is one package so far, `com.skylight.sprite-lab`: it turns a folder of character layers and a bone list into an animated prefab.

[한국어 README](README.ko.md)

## What the package does

- **Imports a "Rigging V2" rig** (a folder or ZIP with `manifest.json`, `rig-v2.json`, `layers/` and `expressions/`) and builds a prefab: one skinned sprite per layer (2D Animation `SpriteSkin`), the bone hierarchy, and the components that move it.
- **Moves the character at runtime**: breathing, body and head sway, hair, animal ears, tails and ribbons, blinking, an open mouth for talking, and four gestures (nod, tilt, laugh, wave).
- **Builds a UI version too**: a `RawImage` prefab that draws the same character inside a Canvas.
- Imports the older "Rigging V1" ZIP (layers only, no bones).
- On Windows, receives `spritelab-unity://` links from the Sprite Lab site and imports the linked rig. This is off until you turn it on; see [One-click link](#one-click-link-windows).

## Where a rig comes from

- [gemini-nanobanana-rigging](https://github.com/SkylightStudio07/gemini-nanobanana-rigging): a Claude Code skill that splits one illustration into layers and writes this folder with `export_rigv2.py`.
- The Sprite Lab site, which exports the same format as a ZIP.

To look at a rig before opening Unity, drop the folder on the [browser viewer](https://skylightstudio07.github.io/gemini-nanobanana-rigging/viewer/). It follows the same rules as this importer.

## Requirements

- Unity 2022.3 LTS or newer. The package is in daily use on Unity 6000.3 with 2D Animation 13.
- The 2D Animation package (9.0.4 or newer). Unity adds it on its own when this package is installed.

## Install

In Unity: **Window > Package Manager > + > Add package from git URL**, then paste

```
https://github.com/SkylightStudio07/SpriteLab-Packages.git?path=com.skylight.sprite-lab
```

Or copy the `com.skylight.sprite-lab` folder into your project's `Packages` folder.

## Import a rig

**From a ZIP**: `Tools > Sprite Lab > Import Rigging V2 ZIP`. `manifest.json` and `rig-v2.json` must sit at the top of the ZIP, not inside a sub-folder. The files are unpacked to `Assets/RiggingV2/Imported/<zip name>_<time>/`.

**From a folder**: copy the rig folder anywhere under `Assets`, select it in the Project window and run `Tools > Sprite Lab > Reimport Selected Rigging V2 Folder`. Run the same command again after you change `rig-v2.json`; the prefabs are saved to the same paths, so scene references survive.

Either way the folder gets two prefabs:

| Prefab | Use |
|---|---|
| `RiggingV2Avatar.prefab` | World space. Sprites with `SpriteSkin`, 100 pixels per unit. |
| `RiggingV2Portrait.prefab` | UI. Put it under a Canvas. It renders the avatar with its own camera into a `RawImage`, and it shows only in Play mode. It uses layer 31 for that camera. |

The motion amounts (sway, breathing, arm sway, blink interval and so on) are fields on the components. On the portrait prefab, set them on `RiggingV2Portrait`; it passes them to the avatar it creates.

## Script API

```csharp
using SpriteLab.RiggingV1;
using SpriteLab.RiggingV2;

GameObject avatar = portrait.AvatarInstance;          // or your instance of RiggingV2Avatar.prefab

avatar.GetComponent<RiggingV2Avatar>().PlayGesture("nod");   // "nod", "tilt", "laugh", "wave"

var face = avatar.GetComponent<RiggingV1Avatar>();
face.SetEyeSmile(1f);      // 0 = normal eyes, 1 = smiling eyes
face.SetMouthOpen(0.6f);   // 0 = closed, 1 = fully open
face.SetEyeOpen(0f);       // 0 = closed, 1 = open
```

## Names the importer reacts to

The importer decides how each layer moves from its `id` in `manifest.json` and from the bone names in `rig-v2.json`. Bones that are not in the rig are skipped.

**Bones**

| Bone | Effect |
|---|---|
| `hips`, `spine`, `chest`, `neck`, `head` | Required. List `hips` first. |
| `shoulder_l/r`, `arm_l/r`, `hand_l/r` | Arm sway, and the wave gesture. |
| `leg_l/r` (`knee_l/r`, `foot_l/r`) | Standing weight shift: the hips slide to one side and tilt, the feet stay put. |
| `skirt_c`, `skirt_l`, `skirt_r` | Skirt sway. |
| `ear_l`, `ear_r` | Animal ears that flick now and then. |
| `bust` | Follows the breath a little late, on a spring. |
| `thigh_front`, `shin_swing`, `foot_front` | A crossed leg whose shin swings slowly. |
| `swing_<name>`, `swing_<name>_tip` | A tail or ribbon: the root swings, the tip follows later. |
| `flutter_<name>` | A floating prop (a butterfly) that drifts and flaps. |
| `hair_<part id>` | Replaces the automatic hair bone of that part, for example to hang a tail from the hips. |

**Layer ids**

| Id | Effect |
|---|---|
| contains `hair`, or has the word `tail` | Gets a root and a tip bone of its own and sways. |
| starts with `eyewhite`, `irides`, `eyelash` | Hidden while the eyes are closed or smiling. |
| `ear_l`, `ear_r`, `swing_*`, `flutter_*` | Follow the bone of the same name. |
| contains `bust` | Follows `bust` and `chest`. |
| `leg_front` | Follows the crossed-leg bones. |
| starts with `prop_` | Does not move (a sofa, a pet on the floor). |
| starts with `coat` | Follows the torso, and the hem follows the hips. |
| contains `hand` or `arm` | Follows the arm on its side of the hips. |
| contains `leg`, `foot`, `shoe` | Follows the leg bones. |
| contains `bottom`, `skirt` | Follows the hips, legs and skirt bones. |
| contains `top`, `object` | Follows the torso, shoulders and hands. |
| face parts (`face`, `head`, `eye`, `brow`, `nose`, `mouth`…) | Follow the head. |

**Expression ids**: `eye_close*` (blink), `eye_smile*`, `mouth_open`, `mouth_close`. They are plain sprites attached to the head.

## One-click link (Windows)

The Sprite Lab site can open a rig in Unity through a `spritelab-unity://` link. This is off until you run `Tools > Sprite Lab > One-click Link > Enable for this project`. Installing the package alone writes nothing outside your project.

Enable does two things:

- writes a small script, the editor path and the project path to `%LOCALAPPDATA%\SpriteLabUnityLink\`. While that project's editor is open, it also updates a heartbeat file there every two seconds.
- registers the `spritelab-unity://` protocol for your Windows user (`HKCU\Software\Classes\spritelab-unity`).

Only the project you enabled receives links. Enabling another project moves the link to that one. `Tools > Sprite Lab > One-click Link > Disable` removes the registry entry and the saved project, and the link stays off until you enable it again.

A link can only point to an HTTPS address (or to this computer), and the editor asks before the first download from each host.

## Notes

- Dialogs and log messages are in Korean.
- The editor code uses Unity's 2D Animation sprite data providers, so the skin weights are stored in the texture import settings of each layer.

## License

[MIT License](LICENSE).
