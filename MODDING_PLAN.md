# AI LIMIT modding plan

Дата разведки: 2026-12-08. Статус: **только read-only recon; мод не создан, игра не запускалась, файлы игры не изменялись**.

## Установка и платформа

- Install: `C:\Program Files (x86)\Steam\steamapps\common\AI Limit` (Steam appid `2407270`, buildid `25457783`).
- Engine: Unity `2022.3.39f1`, IL2CPP, native x64; `GameAssembly.dll` + `global-metadata.dat`.
- Anti-cheat / online: ничего не обнаружено сканером; Steam описывает игру как Single-player. Мод только для одиночной игры.
- Host: Windows x64, нативный запуск без compatibility layer. `Player.log` подтверждает D3D11 и RTX 4060.
- Loaders: BepInEx/MelonLoader и mod folders в установке не найдены.
- Saves: `C:\Users\zer0puck\AppData\LocalLow\SenseGames\AILIMIT\Archive\` (основные `.sav`, слоты и DLC).
- Config: `HKCU\Software\SenseGames\AILIMIT` (Unity PlayerPrefs, графика/ввод).
- Logs: `C:\Users\zer0puck\AppData\LocalLow\SenseGames\AILIMIT\Player.log` и `Player-prev.log`.

## Community route

- Предпочтительный маршрут: **MelonLoader 0.7.3 + C#/.NET 6 + Il2CppInterop/Harmony**, без замены игровых DLL.
- Актуальный пример: [AI-Limit_DifficultyScaling_Mod](https://github.com/CyrixJD115/AI-Limit_DifficultyScaling_Mod), release `v1.2.7` (2026-06-14), явно требует MelonLoader `0.7.3+`, моды кладутся в `Mods/`.
- Дополнительный пример: [AI_LIMIT_BossReforged](https://github.com/JerryAZR/AI_LIMIT_BossReforged), MelonLoader + `Mods/BossReforged.dll`. Релиз старый (2025), поэтому это пример API, а не подтверждение совместимости с текущим buildid.
- Loader: [LavaGang/MelonLoader v0.7.3](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.3). Установка только после согласования и backup.
- Nexus страница игры отдала HTTP 403; общий web search отдал HTTP 402. GitHub API и Steam appdetails использованы напрямую.

## Цель и предварительный вердикт

Цель исследования: проверить перенос особого огненного уворота Ursula / Blader Huntress на Arrisa с использованием родных ресурсов и механизмов игры.

**Вердикт: технически реализуемо нативно.** Для этого не требуется заменять скелет Arrisa, пересобирать её модель или перепаковывать игровые bundle. Нужна player-side связка:

1. загрузить оригинальные Humanoid `AnimationClip` Ursula и воспроизвести их на аватаре Arrisa (`AnimatorOverrideController` или Playables);
2. загрузить оригинальные огненные prefab’ы через Addressables/`AddressGameObjectPool`;
3. написать небольшой player-action adapter для последовательности исчезновения, i-frames, безопасного перемещения и появления;
4. подключить активацию к нужной концепции: замена/вариант Thunder Step либо отдельный навык — решить после уточнения пользователя.

`Monster1205NormalActionGroup` напрямую на игрока не вызывать: он принадлежит AI босса и работает с `Monster`. Поведение переносится на эквивалентный `Player` API.

## Что подтверждено в ресурсах

### Ursula, фаза 1 (`1205`, `Monster1205NormalActionGroup`)

- Клипы: `Dodge` (1.3333 s), `DodgeLeft` и `DodgeRight` (по 1.0 s), Humanoid, 200 muscle indices.
- Avatar: `c_Boss1205_1Avatar`, 53 human nodes, `human_scale = 1.0772858`.
- VFX: `Ef_Boss1205_01DodgeFire`, GUID `def961e2ea0a3c64eb1983a366fd7ede`; 23 ParticleSystems + `TimeObjectRecovery`.
- Методы: `R18`, `SkillFlash`, `SkillHide`, `SkillShow`, `FlashEffect`.
- `M1205Define.R18_DodgeDistance = 14.0`.

### Ursula, фаза 2 (`120502`, `Monster120502NormalActionGroup`)

- Клипы: `DodgeBack`, `DodgeLeft`, `DodgeRight` (по 1.3333 s), Humanoid, 200 muscle indices.
- Avatar: `c_Boss1205_2Avatar`, 53 human nodes, `human_scale = 1.0772506`.
- VFX: `Ef_Boss1205_02DodgeFire`, GUID `39c0924ea44340742a9ed9135ce1b00c`; 15 ParticleSystems + `TimeObjectRecovery`.
- Аналогичные `SkillFlash`, `SkillHide`, `SkillShow`, `FlashEffect`.

### Arrisa и Thunder Step

- `c_Arrisa_Skeleton_FlatAvatar`: 53 human nodes, `human_scale = 0.9509283`; `Animator.applyRootMotion = true`.
- Humanoid-ретаргетинг Ursula → Arrisa возможен штатными средствами Unity. Ручной bone remap не нужен; визуальную проверку пропорций всё равно надо сделать в игре.
- Thunder Step = special magic `1003`, `LightingDodge`; `DoAction` входит в `PlayerRollState`, выбирает roll type 5/6 по Sync, directional `Magic13_1..4`, стоимость 10 Sync на 0.16 s. Это удобный эталон player-side активации, но конечную активацию Ursula-уворота пользователь ещё уточнит.
- У `Player` есть нужные методы: `SetIsInvincibleTrue/False`, `Hide/Show`, `AddMoveIncrement`, `DealAllMoveIncrement`, `Rotate`, `SetPosition`, `GetAnimator`, `GetCharacterController`.

### Важный вывод о механике

Огненное перемещение Ursula — **не один root-motion клип и не один VFX**:

- `SkillHide` включает неуязвимость, вызывает огненный эффект и dissolve;
- `SkillFlash` выбирает направление/точку возле цели, делает `Utility.Raycast`, перемещает актора через `AddMoveIncrementDontFix` + `DealAllMoveIncrement` и вызывает `Rotate`;
- `SkillShow` снимает неуязвимость, повторяет эффект и возвращает видимость;
- VFX самодостаточны и не содержат AI/скелетной логики;
- в клипах первой фазы есть только footstep events, поэтому тайминг hide/show надо брать из action code, а не выдумывать из animation events.

## Unknowns to resolve first

1. Какая версия нужна: первая Ursula, вторая фаза или переключаемый вариант.
2. Активация: замена Thunder Step, отдельный special skill, модификатор обычного уворота или другая концепция пользователя.
3. Направление/дистанция, target-relative vs input-relative, стоимость Sync, cooldown, cancel/recovery окна.
4. Точные native timings `SkillHide → SkillFlash → SkillShow` для выбранной фазы; восстановить из `Attack_Ready` / `Attack_Attack` и behavior action, затем сверить live.
5. Выбор воспроизведения: `AnimatorOverrideController` против PlayableGraph; проверить layers/upper body и отсутствие конфликтов с `NewArrisa`.
6. Совместимость MelonLoader 0.7.3 и собранного плагина с текущим buildid `25457783` проверить отдельным hello-world запуском после разрешения.

## Lab plan (не выполнять без следующей инструкции)

- Перед установкой loader: `um backup create "C:\Users\zer0puck\AppData\LocalLow\SenseGames\AILIMIT\Archive" --name ai-limit-saves`.
- Сохранить отдельную копию PlayerPrefs/тестового save; не изменять оригинальные bundles и `GameAssembly.dll`.
- Первый vertical slice без полного баланса: загрузить один clip + один DodgeFire prefab, доказать их появление на Arrisa, затем добавить hide/move/show и только после этого стоимость/cancel rules.
- Извлечённые ресурсы и disassembly держать вне mod repo; публиковать только собственный код/конфиги, не игровые файлы.
- Автоматический ввод, установка loader и запуск модифицированной игры — только после разрешения пользователя.

Полный журнал: `projects/ai-limit/MODLOG.md`.
