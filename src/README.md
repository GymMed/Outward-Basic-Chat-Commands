<h1 align="center">
    Outward Basic Chat Commands
</h1>
<br/>
<div align="center">
  <img src="https://raw.githubusercontent.com/GymMed/Outward-Basic-Chat-Commands/refs/heads/main/preview/images/Logo.png" alt="Logo"/>
</div>

<div align="center">
	<a href="https://thunderstore.io/c/outward/p/GymMed/Basic_Chat_Commands/">
		<img src="https://img.shields.io/thunderstore/dt/GymMed/Basic_Chat_Commands" alt="Thunderstore Downloads">
	</a>
	<a href="https://github.com/GymMed/Outward-Basic-Chat-Commands/releases/latest">
		<img src="https://img.shields.io/thunderstore/v/GymMed/Basic_Chat_Commands" alt="Thunderstore Version">
	</a>
	<a href="https://github.com/GymMed/Outward-Mods-Communicator/releases/latest">
		<img src="https://img.shields.io/badge/Mods_Communicator-v1.2.0-D4BD00" alt="Mods Communicator Version">
	</a>
	<a href="https://github.com/GymMed/Outward-Chat-Commands-Manager/releases/latest">
		<img src="https://img.shields.io/badge/Chat_Commands_Manager-+v0.1.0-66ff66" alt="Chat Commands Manager Version">
	</a>
</div>

<div align="center">
	Provides basic user chat commands
</div>

## How to use it

Firstly, install [Chat Commands
Manager](https://github.com/GymMed/Outward-Chat-Commands-Manager).
After that, you can use the commands provided by this mod directly in chat.

### Built-in Commands

Some commands require **debug mode**. Type <code>/toggleDebug on</code> in chat to
enable it and <code>/toggleDebug off</code> to disable it again. Debug mode is
already included when starting a game in cheats mode.

If a value contains spaces, wrap it in quotes — otherwise it is split at the
first space: <code>/learnSkill "Fire Ball"</code>, not
<code>/learnSkill Fire Ball</code>.

### Command Reference

| Command | Purpose | Debug mode |
|---|---|---|
| `/follow` | Follow a nearby or named character. | — |
| `/maxChatMessages` | Show or change the chat panel message limit. | — |
| `/setVisuals` | Change the current character's appearance. | Required |
| `/noclip` | Toggle free-flight camera; land at the camera position on disable. | Required |
| `/sceneEnemies` | List enemies in the current area with boss categories. | — |
| `/seasons` | List available seasons and their indices. | Required |
| `/setSeason` | Set the current season by index or name shown by `/seasons`. | Required |
| `/skills` | Show skill information. | — |
| `/learnSkill` | Learn a skill by name or ItemID, or all with `*`. | Required |
| `/forgetSkill` | Forget a learned skill by name or ItemID, or all with `*`. | Required |
| `/useSkill` | Use a learned skill by name or ItemID. | Required |
| `/recipes` | Show crafting recipe information. | Required |
| `/learnRecipe` | Learn a recipe by name or ID, or all with `*`. | Required |
| `/forgetRecipe` | Forget recipes by name/ID, `all`, or `absoluteAll`. | Required |
| `/statusEffects` | List active status effects. | Required |
| `/statusEffectsAll` | List the full in-game status effect catalogue. | Required |
| `/addStatus` | Apply status effects by name, level, or list. | Required |
| `/removeStatus` | Remove active status effects by name, `*`, or list. | Required |
| `/cleanse` | Cleanse negative or all purgeable status effects. | Required |
| `/setTime` | Set the game clock, e.g. `15:55`. | Required |
| `/setMinutes` | Set the current hour's minutes. | Required |
| `/enchantments` | Show enchantment information. | — |
| `/enchantmentRecipes` | Show enchantment recipe information. | — |
| `/enchantmentRecipeItems` | Show enchantment recipe item information. | — |
| `/brokenEnchantments` | Show incorrectly added enchantments. | — |
| `/cfgToXml` | Export ModsCommunicator configuration to XML. | — |

Every command is described in detail below.

<details>
    <summary>Follow</summary>
Uses Unity’s <code>NavMeshPath</code> to calculate a path and simulates character
movement input to begin following another character. Following is automatically
canceled when the follower starts moving manually.<br>

**Usage:**
- Type <code>/follow</code> to follow a random nearby character (starting from
  the local player).
- Type <code>/follow characterName</code> to follow a specific character.
</details>

<details>
    <summary>Max Chat Messages</summary>
Changes the amount of messages chat panel can contain.<br>

**Usage:**
- Type <code>/maxChatMessages</code> to show chat panel messages limit.
- Type <code>/maxChatMessages --amount=90</code> to set max amount of how many messages chat panel can contain.
</details>

<details>
    <summary>Set Character Visuals</summary>
Changes how your current character looks. Requires debug mode.<br>

**Usage:**
- Type <code>/setVisuals 1 15 11 5 2</code> To change race = 1, hairStyle = 15, hairColor = 11, headVariation = 5 and gender = 2.
</details>

<details>
    <summary>Noclip</summary>
Fly freely through the world using the game's own camera. Requires debug mode.<br>
Your character's body is hidden while active, movement and interaction are locked,
and you land exactly where the camera is when you finish.<br>
Chat and menus keep working, so you can type or open the map while flying.

**Usage:**
- Type <code>/noclip</code> to toggle noclip on or off.
- Type <code>/noclip --mode="on"</code> to force-enable. WASD to move, E/Q for vertical, hold Shift to boost.
- Type <code>/noclip --mode="off"</code> to force-disable. The character lands at the camera position and the camera is fully restored to its pre-noclip state (<code>NoClipCameraState.Restore</code>): the rig is reset behind the character using the game's own scene-load reset (<code>ResetCameraToPlayer</code> + <code>LinkCamera</code>), while view mode, camera locks, offset and the dialogue shift are reverted and residual look-input smoothing is zeroed. The shaker is never touched.
</details>

<details>
    <summary>Scene Enemies</summary>
Lists every AI-controlled enemy in the current area.<br>
Boss identification uses the same enemy tables as the Outward Loot Manager mod,
so arena and dungeon bosses are tagged with their category.

**Usage:**
- Type <code>/sceneEnemies</code> to list every enemy as <code>Nr. | UID | Name | Health | IsBoss</code> (<code>IsBoss</code> shows <code>Story</code>, <code>Arena</code>, <code>Pawn</code> or <code>No</code>).
- Type <code>/sceneEnemies --select=2</code> to copy the 2nd entry's row to your clipboard.
- Type <code>/sceneEnemies --short="true"</code> to print only the total enemy count.
</details>

<details>
    <summary>🧩<strong>【 Seasons 】</strong></summary>

<details>
    <summary>Seasons data</summary>
Lists every season available in the game with its zero-based index, name and
month range. Requires debug mode.<br>

**Usage:**
- Type <code>/seasons</code> to list every available season as <code>Nr. | Season | Months | Status</code>.
- The <code>Status</code> column marks the active season with <code>current</code>.
</details>

<details>
    <summary>Set Season</summary>
Sets the current season by index or by a name shown by <code>/seasons</code>.
Requires debug mode.<br>
When Outward Game Settings is installed, the selection is saved to its per-area
season state so it survives scene changes.

**Usage:**
- Type <code>/setSeason 2</code> (or <code>--season=2</code>) to activate the season at index 2.
- Type <code>/setSeason Winter</code> (or any name shown in the list) to activate a season by name.
- Invalid indices, unknown names and unavailable game state are reported in chat.
</details>
</details>

<details>
    <summary>🧩<strong>【 Skills 】</strong></summary>

<details>
    <summary>Skills data</summary>
Shows skills information. Skills already learned are marked with
<code>[learned]</code>.<br>

**Usage:**
- Type <code>/skills</code> to show the count of all available skills in the game.
- Type <code>/skills --short="false"</code> to print every skill in detailed way.
- Type <code>/skills --type="1"</code> to show specific type. Available: 0 - All, 1 - Active, 2 - Passive, 3 - Cosmetic.
</details>

<details>
    <summary>Learn Skill</summary>
Learns a skill. Requires debug mode.<br>
Learned skills are <strong>not</strong> saved with the game, so this resets when
you load a save.<br>

**Usage:**
- Type <code>/learnSkill skillName</code> to learn a specific skill.
- Type <code>/learnSkill 8205150</code> to learn a specific skill by ItemID.
- Type <code>/learnSkill *</code> to learn every skill that is not learned yet.
</details>

<details>
    <summary>Forget Skill</summary>
Forgets learned skills. Requires debug mode.<br>
Forgotten skills are restored on load, the same way as
<a href="#skills-data">learned</a> skills are.<br>

**Usage:**
- Type <code>/forgetSkill skillName</code> to forget a specific learned skill.
- Type <code>/forgetSkill 8205150</code> to forget a specific learned skill by ItemID.
- Type <code>/forgetSkill *</code> to forget every learned skill.
</details>

<details>
    <summary>Use Skill</summary>
Uses a learned skill. Requires debug mode.<br>

**Usage:**
- Type <code>/useSkill skillName</code> to use a specific learned skill.
- Type <code>/useSkill 8205150</code> to use a specific learned skill by ItemID.
</details>
</details>

<details>
    <summary>🧩<strong>【 Recipes 】</strong></summary>

<details>
    <summary>Recipes Data</summary>
Provides information about all crafting recipes. Requires debug mode.<br>

**Usage:**
- Type <code>/recipes</code> to print the count of all recipes.
- Type <code>/recipes --short="false"</code> to print all recipes in detailed way.
- Type <code>/recipes --type="1"</code> to filter. Available: 0 - All, 1 - Alchemy, 2 - Cooking, 3 - Survival, 4 - Forge.
</details>

<details>
    <summary>Learn Recipe</summary>
Learns a specific recipe. Requires debug mode.<br>

**Usage:**
- Type <code>/learnRecipe recipeName</code> to learn a specific recipe.
- Type <code>/learnRecipe 20000</code> to learn a specific recipe by RecipeID.
- Type <code>/learnRecipe *</code> to learn every available recipe.
</details>

<details>
    <summary>Forget Recipe</summary>
Forgets recipes. Requires debug mode.<br>

**Usage:**
- Type <code>/forgetRecipe recipeName</code> to forget a specific recipe.
- Type <code>/forgetRecipe 20000</code> to forget a specific recipe by RecipeID.
- Type <code>/forgetRecipe all</code> to forget only the recipes learned by <code>/learnRecipe</code>.
- Type <code>/forgetRecipe absoluteAll</code> to forget every learned recipe.
</details>
</details>

<details>
    <summary>🧩<strong>【 Status Effects 】</strong></summary>

<details>
    <summary>Status Effects Data</summary>
Lists the status effects currently active on your character, or the whole in-game catalogue. Requires debug mode.<br>

**Usage:**
- Type <code>/statusEffects</code> to list every active status effect with its level or stack count.
- Type <code>/statusEffects --short="true"</code> to print only the total count.
- Type <code>/statusEffects --filter="burn"</code> to search active effects by identifier, name or description.
- Type <code>/statusEffectsAll</code> to list every status effect in the game with levels.
- Type <code>/statusEffectsAll --short="true"</code> to print only the total count.
- Type <code>/statusEffectsAll --filter="burn"</code> to search the catalogue by identifier, name or description.
- Rows are shown as <code>Name | Identifier | Negative | Level/Stacks</code>; the catalogue uses <code>Identifier | Name | Negative | Family | Level/Stack type | Purgeable</code>.
</details>

<details>
    <summary>Add Status Effect</summary>
Applies status effect(s) to your character. Requires debug mode.<br>
The name is matched case-insensitively against both the identifier and the displayed name.<br>
<code>--level</code> is an absolute level for level-based effects; <code>0</code> removes it again.

**Usage:**
- Type <code>/addStatus statusName</code> to apply a status effect.
- Type <code>/addStatus statusName --level="5"</code> to apply it at a specific level.
- Type <code>/addStatus *</code> to apply every status effect in the game.
- Type <code>/addStatus --list="poison bleeding|2"</code> to apply several at once; levels are optional per entry.
- Type <code>/addStatus --list="poison bleeding" --level="3"</code> to give list entries without their own level the default level.
</details>

<details>
    <summary>Remove Status Effect</summary>
Removes active status effect(s). Requires debug mode.<br>
Status effects have no numeric ID in the game, so the name is matched case-insensitively against both the identifier and the displayed name.<br>

**Usage:**
- Type <code>/removeStatus statusName</code> to remove an active status effect by its identifier or displayed name.
- Type <code>/removeStatus *</code> to remove every active status effect.
- Type <code>/removeStatus --list="poison bleeding"</code> to remove several at once; <code>|level</code> suffixes are ignored for removal.
- Type <code>/removeStatus</code> to list your active status effects.
</details>

<details>
    <summary>Cleanse Status Effects</summary>
Cleanses status effects from the character. Requires debug mode.<br>

**Usage:**
- Type <code>/cleanse</code> to remove all negative status effects.
- Type <code>/cleanse --type="all"</code> to remove all purgeable status effects.
</details>
</details>

<details>
    <summary>🧩<strong>【 Time 】</strong></summary>

<details>
    <summary>Set Time</summary>
Sets current time. Requires debug mode.<br>

**Usage:**
- Type <code>/setTime 15:55</code> to set game time to 15 hours and 55 minutes.
</details>

<details>
    <summary>Set Minutes</summary>
Sets current hour minutes. Requires debug mode.<br>

**Usage:**
- Type <code>/setMinutes 55</code> to set game current hour minutes 55 minutes.
</details>
</details>


<details>
    <summary>🧩<strong>【 Enchantments 】</strong></summary>

<details>
    <summary>Enchantments Data</summary>
Provides information about all enchantments.<br>

**Usage:**
- Type <code>/enchantments</code> to print all enchantments in detailed way.
- Type <code>/enchantments --short="true"</code> to print all enchantments count.
</details>

<details>
    <summary>Enchantments Recipes Data</summary>
Provides information about all enchantments recipes.<br>

**Usage:**
- Type <code>/enchantmentRecipes</code> to print all enchantments recipes in detailed way.
- Type <code>/enchantmentRecipes --short="true"</code> to print all enchantments recipes count.
</details>

<details>
    <summary>Enchantments Recipes Items Data</summary>
Provides information about all enchantments recipes items.<br>

**Usage:**
- Type <code>/enchantmentRecipeItems</code> to print all enchantments recipes items in detailed way.
- Type <code>/enchantmentRecipeItems --short="true"</code> to print all enchantments recipes items count.
</details>

<details>
    <summary>Broken Enchantments Data</summary>
Provides information about all incorrectly added enchantments by modders.<br>

**Usage:**
- Type <code>/brokenEnchantments</code> to print all incorrectly added enchantments in detailed way.
- Type <code>/brokenEnchantments --short="true"</code> to print all incorrectly added enchantments count.
</details>
</details>

<details>
    <summary>🧩<strong>【 ModsCommunicator 】</strong></summary>

<details>
    <summary>Config to Xml</summary>
Saves your current configuration as an XML file for the ModsCommunicator mod.
Intended mainly for mod developers. Regular users should only lock the values
they need, as locking everything may lead to unintended gameplay changes.<br>

**Usage:**
- Type <code>/cfgToXml</code> to store configs to default location:
  <code>"BepInEx\config\gymmed.Mods_Communicator\Basic_Chat_Commands\PlayerConfigs.xml"</code>.
- Type <code>/cfgToXml --filePath="yourPath"</code> to store configs to your provided path.
</details>

</details>

## How to set up

To manually set up, do the following

1. Create the directory: `Outward\BepInEx\plugins\OutwardBasicChatCommands\`.
2. Extract the archive into any directory(recommend empty).
3. Move the contents of the plugins\ directory from the archive into the `BepInEx\plugins\OutwardBasicChatCommands\` directory you created.
4. It should look like `Outward\BepInEx\plugins\OutwardBasicChatCommands\OutwardBasicChatCommands.dll`
   Launch the game.

### If you liked the mod leave a star on [GitHub](https://github.com/GymMed/Outward-Basic-Chat-Commands) it's free
