# AI LIMIT MODLOG

## 2026-12-08 — общая разведка и Ursula dodge recon (read-only)

### Scope

Пользователь попросил только разведку: особый навык Thunder Step на слотах 1–4, аналог у Loskid, и недоступный игроку огненный dodge Ursula / Blader Huntress. Проверить возможность нативного переноса ресурсов Ursula на Arrisa. Ошибочно пришедший запрос про uncharged heavy attack отменён пользователю и в работу не принимался.

Ничего не устанавливалось, игра не запускалась, игровые файлы/saves/PlayerPrefs не изменялись. Временные read-only скрипты находятся в `%LOCALAPPDATA%\Temp\opencode\ailimit_ursula_*`; их вывод не содержит публикуемых игровых ресурсов.

### Команды и источники

- `um kb search "AI LIMIT"` — найдена существующая заметка `knowledge/games/ai-limit/ai-limit-config-bytes-sync-rate-weapon-sheathing-input-bindi.md`.
- `um kb search "unity-il2cpp"` — общие IL2CPP field notes.
- `um scan "AI LIMIT" --json` — Unity 2022.3.39f1 IL2CPP x64, нет anti-cheat/loaders; 3723 файла проиндексировано.
- Steam manifest: appid `2407270`, buildid `25457783`, depot manifest `3772203960994697774`.
- Steam appdetails API: только Single-player, Windows; Steam Workshop в категориях не указан.
- GitHub repository search `"AI LIMIT" mod`; найдены MelonLoader-примеры BossReforged и DifficultyScaling.
- DifficultyScaling `v1.2.7`: .NET 6, MelonLoader 0.7.3+, `Mods/`, Il2CppInterop references.
- BossReforged README: MelonLoader, `Mods/BossReforged.dll`; старый релиз 2025, текущая совместимость не доказана.
- Найденные web search запросы вернули HTTP 402. Nexus `https://www.nexusmods.com/ailimit/mods/` вернул HTTP 403. Это не доказательство отсутствия Nexus-модов.
- Screenshots не делались: проверялись бинарные данные и disassembly, а не визуальные утверждения. Live verification ещё не выполнялась.

### Source-of-truth hashes

- `GameAssembly.dll` SHA256: `7f970c7b79d2478e1f418c5f6ddb9df5c531a9b62893d62978026718193f2ac2`.
- `global-metadata.dat` SHA256: `6be243f3d24dac84bb2550ab71afc3060bab48b03fac0a1e33276f187a3b1332`.
- Метаданные типов: существующий `projects/ai-limit-in-elden-ring/tools/il2cpp_types.json` и Il2CppDumper `script.json`.
- Unity assets: read-only UnityPy против установленных Addressables bundles.

### Native identities

- Ursula phase 1: `1205` / `120500` / `120501`, resource `Boss1205Actor`, action group `Monster1205NormalActionGroup`.
- Ursula phase 2: `120502`, resource `Boss120502Actor`, action group `Monster120502NormalActionGroup`.
- Loskid: `1206` (phase 1) и `120602` (phase 2), `Monster120601NormalActionGroup` / `Monster120602NormalActionGroup`. Это подтверждено по BossReforged monster data и звуковым/BGM именам; его dodge отдельно пока не разбирался.
- Thunder Step: magic `1003`, `LightingDodge`; `DoAction` RVA `0x2BA8BC0`, `GetActionType` возвращает `0x478`.

### Ursula phase 1 assets

- `c_Boss1205@Dodge.FBX`: bundle `1a6da56458438cfe0a0fcd9d171a5725.bundle`, clip PathID `-170749585590527906`, 1.333333 s, 30 Hz.
- `c_Boss1205@DodgeLeft.FBX`: PathID `5996357666409790795`, 1.0 s.
- `c_Boss1205@DodgeRight.FBX`: PathID `4910184135946922528`, 1.0 s.
- Все три Humanoid, 200 muscle indices, Root.T curves присутствуют. Raw Root.T deltas: Dodge approx `(0.008, 0, -2.057)`, Left `(-4.622, 0, 0)`, Right `(4.650, 0, 0)`. Это raw muscle-space values, не финальные метры для Arrisa.
- Animation events: только `Foot1`/`Foot2`, не hide/show.
- `c_Boss1205_1Avatar`: PathID `-8673876807211764523`, 278 avatar nodes, 53 human nodes, 25 human bone indices, scale `1.0772857666`; находится в `dbaea2374f6dc8a8cd6bbb34444ea7eb.bundle`.
- `Ef_Boss1205_01DodgeFire.prefab`: bundle `7767d3ac7fdaa280f36f32613284b16d.bundle`, root PathID `-8434723749075846362`; 23 GameObjects/ParticleSystems, `TimeObjectRecovery`, нет AI/Animator/SkinnedMesh dependency.
- GUID: `def961e2ea0a3c64eb1983a366fd7ede`.

### Ursula phase 2 assets

- `DodgeBack` PathID `-314866891110897013`, `DodgeLeft` `-3588813594100679987`, `DodgeRight` `8326858399382732240`; bundle `1c6e49991a6588feb43147de7c7e978b.bundle`; по 1.333333 s, 30 Hz.
- Все Humanoid, 200 muscle indices, Root.T curves присутствуют, animation events отсутствуют.
- Raw Root.T deltas: Back approx `(0.021, 0.097, -5.752)`, Left `(-5.379, -0.146, -0.006)`, Right `(4.753, -0.408, -0.081)`; не финальные метры для Arrisa.
- `c_Boss1205_2Avatar`: PathID `-3111388206238769768`, 197 avatar nodes, 53 human nodes, 25 human bone indices, scale `1.0772505999`.
- `Ef_Boss1205_02DodgeFire.prefab`: root PathID `-1180745589815212506`; 15 GameObjects/ParticleSystems + `TimeObjectRecovery`.
- GUID: `39c0924ea44340742a9ed9135ce1b00c`.

### Arrisa compatibility

- `ArrisaActor2.prefab`: bundle `ceb50e3593db23b141f6761826a4c47c.bundle`; root Animator применяет root motion и использует `c_Arrisa_Skeleton_FlatAvatar` PathID `5466022883528589891`.
- Arrisa avatar: 152 avatar nodes, **53 human nodes**, 25 human bone indices, scale `0.9509282708`; bundle `ff42c00ea28e790ef1a982ef3d9992a9.bundle`.
- Обе Ursula тоже Humanoid с 53 human nodes. Следовательно, Unity Humanoid retarget на Arrisa технически допустим. Это статическая проверка совместимости, не визуальный live acceptance.
- `Player` metadata содержит `SetIsInvincibleTrue/False`, `Hide/Show`, `AddMoveIncrement`, `DealAllMoveIncrement`, `Rotate`, `SetPosition`, `GetAnimator`, `GetCharacterController`, `GetSkeleton`.

### Ursula native dodge logic

Phase 1:

- `R18` RVA `0x2AFC0B0`: удаляет attack actions, переходит в `MonsterAttackState`, выбирает action type `0x1E2`; отдельно планирует `SetDouble` через 0.7 s.
- `SkillFlash` RVA `0x2AFE190`: target-relative направление/угол и дистанция; перебор кандидатов, `Utility.Raycast`, `AddMoveIncrementDontFix`, `DealAllMoveIncrement`, `Rotate`.
- `SkillHide` RVA `0x2AFE960`: sound `0xA0B`, `Monster.SetIsInvincibleTrue`, `FlashEffect`, `Utility.ShaderDissolve` с параметром 0.1.
- `SkillShow` RVA `0x2AFEB30`: `Monster.SetIsInvincibleFalse`, повторный `FlashEffect`, dissolve с callback.
- `FlashEffect` RVA `0x2AFA5C0`: берёт position/rotation актора и вызывает `AddressGameObjectPool.GetGameObject` с GUID `def961...`.
- `M1205Define.R18_DodgeDistance = 14.0`.

Phase 2:

- `R18` RVA `0x2AF0AF0`: action type `0x242`.
- `SkillFlash` RVA `0x2AF16D0`, `SkillHide` `0x2AF1E90`, `SkillShow` `0x2AF2060`, `FlashEffect` `0x2AEFF10`.
- `FlashEffect` использует GUID `39c092...`; hide/show строятся на тех же invincible/dissolve вызовах.

Вывод: «исчезновение и появление в огне» — составная механика. Копирования клипа или prefab недостаточно; нужен adapter на Player. Но VFX и Humanoid clips можно использовать оригинальные, а алгоритм выбора позиции и player-side методы существуют.

### Thunder Step reference

- `LightingDodge.DoAction` получает `PlayerRollState`, выбирает roll type `5 + enoughSync`, меняет состояние игрока, планирует стоимость на `0.16 s` (базово 10 + additional), спавнит шесть эффектов на skeleton/root и завершает через `MagicBase.SetSuperArmor`.
- Направления реализуются через `MagicRoll` и `Magic13_1..4`, а не через boss action group.
- Это подходящий player-side template. Окончательный способ активации Ursula dodge пока не выбран: пользователь продолжит объяснение концепции.

### Оставшиеся вопросы / следующий read-only шаг

- Уточнить у пользователя фазу, активацию, дистанцию/направление и желаемые правила.
- После этого восстановить точную последовательность вызовов в `Attack_Ready` / `Attack_Attack` для выбранного action type и behavior asset; не назначать hide/show timings только по длительности клипа.
- Live вопросы: качество retarget, cloth/weapon layers, collision на узких участках, camera/lock-on, cancel/recovery и повторный ввод.
- Сначала hello-world MelonLoader на текущем buildid, затем один clip + один VFX, только потом полная механика. Все действия после recon — по отдельному разрешению.

## 2026-12-08 — разрешённый vertical slice

### Уточнённая концепция

- `5` выбирает новый навык, а не активирует его. Shield (`1002`) — временная иконка.
- `Ctrl` нужно **удерживать**: нажатие входит в форму, удержание сохраняет её, отпускание выходит. Это не toggle.
- В форме сохраняется обычное перемещение Arrisa, без target-relative teleport Ursula.
- Sync Rate и постоянные i-frames запланированы пользователем на следующий этап, но в базовый прототип явно не входят.
- Дополнительный scope: Envenomed Needle и Phosphorous Dart должны не расходоваться, не показывать численность и не блокироваться нулевым остатком. Анимации/боевые правила сохранить.
- Backup один перед первым modded launch, не перед каждым патчем. Проект должен иметь собственный GitHub-репозиторий и версии.

### Lab и loader

- Backup создан **один раз**: `C:\Users\zer0puck\.universal-modder\backups\ai-limit-saves\20261208-143135.zip` (22 files, 2.8 MB).
- MelonLoader `0.7.3` x64 zip SHA256 `5B2B2F3D1CD42B59EC886C5BDC2663EDAE87A0097A4F4A8F58C0965A99DDA416`, совпадает с GitHub release digest.
- Loader установлен в игру после backup; оригинальные `GameAssembly.dll` и bundles не изменялись.
- Первый loader launch успешно определил Unity `2022.3.39f1`, game version `_0_260514`, runtime net6 и сгенерировал `MelonLoader/Il2CppAssemblies` через Cpp2IL/Il2CppInterop. В логе `MelonLoader/Logs/26-12-8_14-34-2.log`: `Assembly Generation Successful!`, `0 Mods loaded`, без ошибок loader.
- .NET SDK `6.0.428` и ILSpy commandline распакованы только во временную build-папку `%LOCALAPPDATA%\Temp\opencode\ailimit-build`, не системно.

### Первый собранный прототип

- Собственный .NET 6 проект `UrsulaForm.csproj`, версия `0.1.0`; сборка Release успешна. Единственное предупреждение — стандартное MSB3270 (managed AnyCPU проект против AMD64 MelonLoader reference).
- Выбор `5` читается через Unity Input System; native special-skill down/up callbacks блокируются только когда выбрана новая форма.
- `MagicSystem.CurrentSpecialMagic` возвращает временный `MagicInfo(DefineId=1002)` только для выбранной формы. В сохранение Shield не добавляется.
- Native `MagicSystem.SetCurrentSpecialMagic` сбрасывает выбор формы, чтобы клавиши 1–4/штатная смена навыка возвращали обычное поведение.
- `Player.Hide(false)` используется для скрытия через родной hide layer; `Player.Show()` восстанавливает исходные layers. Метод не меняет state machine и поэтому подходит для сохранения обычного движения.
- Оригинальный VFX первой Ursula загружается через `AddressGameObjectPool` по GUID, прикрепляется к player transform; `TimeObjectRecovery.Self_Control=true` удерживает looping effect до выхода. На выходе loop возвращается в pool и создаётся обычный самовосстанавливающийся burst.
- Async generation token предотвращает прикрепление поздно загруженного VFX после выхода. Scene unload/deinit вызывают cleanup.
- DLL скопирована в `Mods/UrsulaForm.dll` для startup/loading проверки. Функциональная проверка кнопок, HUD, VFX, hide/show и throwables ещё не заявлена как пройденная.
- `um publish check projects/ai-limit --game <install>`: source-only lint `0 failures`; игровых ресурсов/декомпилов в проекте нет. Предупреждение только об абсолютном пути в документации recon.

### Ручной smoke test формы и новый референс

- Пользователь сам проверил форму в игре. `MelonLoader/Logs/26-12-8_15-21-17.log` подтверждает выбор через 5 и серию enter/exit циклов (`15:26:43–15:27:05`) без exception.
- С зажатым Ctrl Arrisa невидима; виден контур/след от VFX. На отпускании модель возвращается. Это первая **ручная функциональная** проверка, не автоматический input test.
- Новый reference `C:\Users\zer0puck\Videos\2026-12-08 15-28-29.mp4` (93.93 s, 1920x1080, 60 fps) показывает боевое использование Ursula. Контактные листы проверены покадрово с шагом 1 s.
- Принятое визуальное решение: не добавлять постоянное огненное тело и не оставлять модель видимой. У босса тело исчезает, а огонь обозначает исчезновение/появление; отличие формы игрока — свободное движение и выбор конечной точки.

### Infinite throwables implementation

- Точные ID: Envenomed Needle `11` (`ThrowPoisonDart`, type 18, action 1768), Phosphorous Dart `12` (`ThrowFireDart`, type 19, action 1769). Не использовать config section base=15/16 или unrelated ID 3.
- Найден родной `GameDef.ItemDefine.IsInfinite`: consumption path (включая inlined scheduled callback) его проверяет, а `ItemInfo.GetCountInfo*()` возвращает пустую строку.
- `ItemInfo.get_Define` postfix выставляет `IsInfinite=true` только для 11/12; shared definitions других предметов не меняются.
- `BackPackManager.GetItemInfo` postfix возвращает cached fallback с ItemCount=1 только для missing/depleted 11/12. Fallback не вставляется в ItemDic и не сохраняется; 1 нужна лишь для native zero-count gate и не отображается.
- `UI_UsePropTip.Show` prefix подставляет тот же fallback для menu-use при нуле; продажи, хранение, crafting и обычный `DeductItem` не патчатся.
- `Info_Item.ShowCount` postfix очищает Carrying/Storage numeric text только у 11/12; shared roots не выключаются.
- Release build с этими четырьмя узкими Harmony hooks успешен. Функциональная проверка предметов ещё не выполнялась.
- Попытка скопировать новую DLL во время пользовательского запуска не удалась из-за file lock; старая DLL в Mods не повреждена. Процесс не завершался. `deploy.ps1` теперь намеренно отказывается работать, пока AI-LIMIT запущен, и не убивает процесс.
