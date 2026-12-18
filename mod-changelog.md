[SPT 4.1.6] Plugin version `1.0.4` 

---

[Refactoring] Merging Taskbar patches
- All 10 separate patches of the lower menu buttons (MainMenu, Hideout, Character,
  Merchants, FleaMarket, EditBuild, Handbook, Chat, Settings, Background)
  combined into one PatchUITaskBarHunter class.
- Now on the MenuTaskBar.Awake uses one general patch instead of ten:
  fewer Harmony operations at the start, uniform order of application,
  one log source instead of ten.
- Added a general search for FindTaskBarButton buttons — adding a new button
  now there are 15 lines according to the template instead of a copy paste of the whole file.

[Refactoring] Combining Fika Patches
- DownloadProfile, GroupBorder, PveMainText, FikaDescription patches
  combined into one PatchUIFikaHunter class.
- Fixed copy paste in subscriptions: PveMainText and FikaDescription checkboxes
  previously, we switched the patch borders of the group instead of our own patches.
- Polling Tick() now waits for all three elements (Border, MainText, Description),
  and not just Border — previously, the labels could remain uncovered at launch.,
  if the Border was located before them.

[Correction] Critical download error
- NullReferenceException in LogSpamSuppressor.Enable() terminated Plugin.Awake,
which is why all the patches lower down the chain were not installed, and the buttons were not
hidden when loading the menu until the first checkmark switch.
- Reason: the log source (_log) was not created, but was used without verification.
- Now the logs of the silencer go through the common logger of the plugin, protection has been added
  from repeated patching.

[Stability] SafeEnable
- The inclusion of each patch in Awake is wrapped in a try/catch: a single patch error
  It no longer breaks the initialization of the others; the cause of the error is visible in the log.

[Refactoring] Combining other UI patches into PatchUIOtherHunter
- The DisableToggleGameModeGlow and DisableUpperPartAlphaLabel patches are combined into a single PatchUIOtherHunter class.
- Now both elements are managed from a single ApplyNow(): less duplication of logic, one common object search, and a single source of logs.
- For GlowBackground (the glow of the game mode button) and AlphaLabel (the label at the top of the panel), GameObject caching is used during the first search — repeated calls do not perform unnecessary Find operations.
- A potential issue with frequent logging has been fixed: the “not found” warning is now displayed only at the time of the search (in Find methods), and not with every checkbox toggle.
- Two separate patch files have been removed — the project structure has been simplified, and the risk of subscription desynchronization has been reduced.

[Fix] Bug in toggling checkboxes in Stash Panel
- Removed early exit from Tick based on checkbox state: previously, when the last checkbox was unchecked, the elements would not return, which made it seem like “what the previous checkbox hid” was being enabled. Now ApplyNow applies all settings instantly upon any change.
- Added handling for DisableStashBottomLeftPanel: previously, this setting had no effect on the UI.
- Caching of elements (TopPanel, Border, Filter Panel, BottomLeft, MoneyCount) with single warnings: Find is executed only on the first search, and “not found” messages are displayed once, rather than every 0.3 sec.
- Naming style has been fixed: the private static field has been renamed in accordance with the naming rule (Warned instead of _warned).


`I don’t plan to update the mod to 4.1.7 anytime soon.`

---

[SPT 4.1.6] Plugin version `1.0.3` 

---

New script functions:
- add Patch: Disable Notifier
- add Patch: Hide Quick Use Panel
- add Patch: Hide Stash Panel Elements

New configuration Disable\Enable:
- add button: Disable Notifier
- add button: Disable Quick Use Panel
- add button: Disable Quick Use Header 
- add button: Disable Fast Access Slots
- add button: Disable Numerical Slots
- add button: Disable Stash Top Panel
- add button: Disable Stash Border
- add button: Disable StashFilterPanel
- add button: Disable Stash Bottom Left Panel
- add button: Disable Stash Money Count

Other:  
- Rename all configuration
- fix hide Location Template (test mod)
  
---

[SPT 4.1.6] Plugin version `1.0.2` 

---

New script functions:
- add Patch: Disable Handbook Button
- add Patch: Hide Matchmaker Elements
- add Patch: Disable Fika Group Border (FIKA ONLY)
- add Patch: Disable Raid Loading Elements

New configuration Disable\Enable:
- add button: Disable Handbook Button
- add button: Disable Location Description
- add button: Disable Icons Panel
- add button: Disable Main Caption
- add button: Disable Sub Caption
- add button: Disable Location Template (test)
- add button: Disable Group Menu Border (FIKA ONLY)
- add button: Disable Pve Main Text (FIKA ONLY)
- add button: Disable Fika Description (FIKA ONLY)
- add button: Disable Loading Logo
- add button: Disable Loading Banner Panel
- add button: Disable Loading Location Name Panel
- add button: Disable Loading Loader
- add button: Disable Loading Captions Holder

Other:  
- Rename all configuration
- Fix hide Background (change metod)
  
---

[SPT 4.1.6] Plugin version `1.0.1` 

---

New script functions:
- add Patch: Disable MainMenu Button
- add Patch: Disable Hideout Button
- add Patch: Disable Character Button
- add Patch: Disable Flea Market Button
- add Patch: Disable Merchants Button
- add Patch: Disable Edit Build Button
- add Patch: Disable Chat Button
- add Patch: Disable Settings Button
- add Patch: Disable Bottom Panel Background (test)
- add Patch: Disable Toggle Game Mode Glow
- add Patch: Disable Upper Part Alpha Label
  
New configuration Disable\Enable:
- add button: Disable MainMenu Button
- add button: Disable Hideout Button
- add button: Disable Character Button
- add button: Disable Flea Market Button
- add button: Disable Merchants Button
- add button: Disable Edit Build Button
- add button: Disable Chat Button
- add button: Disable Settings Button
- add button: Disable Bottom Panel Background (test)
- add button: Disable Toggle Game Mode Glow
- add button: Disable Upper Part Alpha Label

Other:  
- Minor code fixes
- A check for the presence of FIKA has been added (now, in theory, everyone can use the plugin).
- Now you can turn the buttons on and off on the fly without restarting.
- Checks have been added that should prevent game crashes in rare cases.

New in Log Spam Suppressor:  
- Add hide error` "RainCondensator"`

`This is all in test mode; if any problems or errors arise, please let me know.`

---


[SPT 4.1.6] Plugin version `1.0.0` 

---

- add button: DownloadProfileButton Disable\Enable 
- add button: LogSpamSuppressor Disable\Enable 
- add Patch: Disable Download Profile Button
- add Plugin: LogSpamSuppressor

---

(Log Spam Suppressor It catches errors in plugins from the list and prevents them from being spammed; in my case, this eliminates freezes during gameplay.)

---

` 1 - "ItemPositionSyncer",`

` 2 - "SkillsExtended",`   

` 3 - "EnvironmentUISceneFactory",`

` 4 - "does not have any of these BaseBrains",`

` 5 - "Init SAIN ERROR",`

` 6 - "Http response status code",`  

` 7 - "Head_BOSS_Birdeye_hair",`  

` 8 - "CameraLightSwitcher",`          

` 9 - "RenderTexture.Create failed",`  

` 10 - "BeltSlot"`

---
