/**
* <description>KhaMod: objects, recipes and tuning of the [DE] Khasandria server, on top of the standard LiFx mods. Loads last.</description>
*/
if (!isObject(KhasandriaCompat))
{
    new ScriptObject(KhasandriaCompat)
    {
    };
}

package KhasandriaCompat
{
    function KhasandriaCompat::setup() {
      LiFx::registerCallback($LiFx::hooks::onInitServerDBChangesCallbacks, Tuning, KhasandriaCompat);
      LiFx::registerObjectsTypes(KhasandriaCompat::ObjectsTypes3000(), KhasandriaCompat);
      LiFx::registerObjectsTypes(KhasandriaCompat::ObjectsTypes3001(), KhasandriaCompat);
      KhasandriaCompat::seedGuard(); // after our own types, so it is the last thing the seed runs
    }

    // --- restart guard -------------------------------------------------------------------------------------
    // The game validates foreign keys right after loading sql/dump.sql, BEFORE any mod's DB hook runs. Mods that
    // create recipes from hooks (the catalogue Jorvik does) therefore have no recipe_requirement rows at that
    // moment, and a single building under construction that still waits for one of their materials stops the
    // server with "Can't init local world". The first three seed statements park such rows in a
    // side table. restoreParked() puts them back after every mod's hook has run (requirement ids are a pure
    // function of the mod set and its order, so they are the same ids again).
    function KhasandriaCompat::seedGuard() {
      %l[0] = "-- KhasandriaCompat seed 2.0.0";
      %l[1] = "CREATE TABLE IF NOT EXISTS `rampart_parked_requirements` LIKE `unmovable_objects_requirements`;";
      %l[2] = "REPLACE INTO `rampart_parked_requirements` SELECT r.* FROM `unmovable_objects_requirements` r LEFT JOIN `recipe_requirement` q ON q.ID = r.RecipeRequirementID WHERE q.ID IS NULL;";
      %l[3] = "DELETE r FROM `unmovable_objects_requirements` r LEFT JOIN `recipe_requirement` q ON q.ID = r.RecipeRequirementID WHERE q.ID IS NULL;";
      %l[4] = "UPDATE `objects_types` SET `ParentID` = 69, `Name` = 'Small Wooden Shed', `IsContainer` = 1, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 10000000, `MaxStackSize` = 0, `UnitWeight` = 10000 WHERE `ID` = 2403;";
      %l[5] = "UPDATE `objects_types` SET `ParentID` = 60, `Name` = 'Flag PvP', `IsContainer` = 0, `IsMovableObject` = 0, `IsUnmovableobject` = 1, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 1000 WHERE `ID` = 2452;";
      %l[6] = "UPDATE `objects_types` SET `ParentID` = 60, `Name` = 'Flag PvE', `IsContainer` = 0, `IsMovableObject` = 0, `IsUnmovableobject` = 1, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 1000 WHERE `ID` = 2453;";
      %l[7] = "UPDATE `objects_types` SET `ParentID` = 72, `Name` = 'Long house', `IsContainer` = 0, `IsMovableObject` = 0, `IsUnmovableobject` = 1, `MaxContSize` = 0, `MaxStackSize` = 12, `UnitWeight` = 1000000 WHERE `ID` = 2543;";
      %l[8] = "UPDATE `objects_types` SET `ParentID` = 172, `Name` = 'Stone Gate', `IsContainer` = 0, `IsMovableObject` = 0, `IsUnmovableobject` = 1, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 600000 WHERE `ID` = 2554;";
      %l[9] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2476;";
      %l[10] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Right End', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2477;";
      %l[11] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Left End', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2478;";
      %l[12] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Outer Corner', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 10000 WHERE `ID` = 2479;";
      %l[13] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Top', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2550;";
      %l[14] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Outer Corner Top', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2551;";
      %l[15] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Top Left End', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2493;";
      %l[16] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Top Right End', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2494;";
      %l[17] = "UPDATE `objects_types` SET `ParentID` = 2480, `Name` = 'Small Thatch Roof', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 5000 WHERE `ID` = 2495;";
      %l[18] = "UPDATE `objects_types` SET `ParentID` = 2480, `Name` = 'Small Thatch Roof Outer Corner', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 10000 WHERE `ID` = 2496;";
      %l[19] = "UPDATE `objects_types` SET `ParentID` = 2480, `Name` = 'Small Thatch Roof Outer Corner', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 10000 WHERE `ID` = 2499;";
      %l[20] = "UPDATE `objects_types` SET `ParentID` = 1902, `Name` = 'Small Candle', `IsContainer` = 0, `IsMovableObject` = 0, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 1, `UnitWeight` = 1000 WHERE `ID` = 2503;";
      %l[21] = "UPDATE `objects_types` SET `ParentID` = 2473, `Name` = 'Small Thatch Roof Inner Corner', `IsContainer` = 0, `IsMovableObject` = 1, `IsUnmovableobject` = 0, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 10000 WHERE `ID` = 2518;";
      %l[22] = "UPDATE `objects_types` SET `ParentID` = 72, `Name` = 'Wooden Church', `IsContainer` = 0, `IsMovableObject` = 0, `IsUnmovableobject` = 1, `MaxContSize` = 0, `MaxStackSize` = 0, `UnitWeight` = 2000000 WHERE `ID` = 2410;";
      %l[23] = "UPDATE `objects_types` SET `MaxContSize` = 6000000 WHERE `ID` = 3017;";
      %file = new FileObject();
      %found = 0;
      if (%file.openForRead("sql/dump.sql")) {
        while (!%file.isEOF()) { if (%file.readLine() $= %l[0]) { %found = 1; break; } }
        %file.close();
      }
      if (!%found) {
        %file.openForAppend("sql/dump.sql");
        for (%i = 0; %i < 24; %i++) { %file.writeLine(""); %file.writeLine(%l[%i]); }
        %file.close();
      }
      %file.delete();
    }
    function KhasandriaCompat::version() {
        return "2.1.0";
    }

    function KhasandriaCompat::Tuning() {
      dbi.Update("UPDATE `objects_types` SET `MaxStackSize` = 1 WHERE `ID` = 84");
      dbi.Update("UPDATE `objects_types` SET `MaxStackSize` = 2 WHERE `ID` = 85");
      dbi.Update("UPDATE `objects_types` SET `MaxContSize` = 30000000 WHERE `ID` = 131");
      dbi.Update("UPDATE `objects_types` SET `MaxContSize` = 100000000 WHERE `ID` = 132");
      dbi.Update("UPDATE `objects_types` SET `MaxContSize` = 30000000 WHERE `ID` = 516");
      dbi.Update("UPDATE `objects_types` SET `MaxContSize` = 50000000, `Length` = 7 WHERE `ID` = 682");
      dbi.Update("UPDATE `objects_types` SET `MaxContSize` = 6000000 WHERE `ID` = 1497");
      dbi.Update("UPDATE `objects_types` SET `IsContainer` = 1, `IsDevice` = 0, `MaxStackSize` = 250000 WHERE `ID` = 1548");
      dbi.Update("UPDATE `objects_types` SET `OwnerTimeout` = 3000 WHERE `ID` = 1684");
      dbi.Update("UPDATE `objects_types` SET `OwnerTimeout` = 3000 WHERE `ID` = 1685");
      dbi.Update("UPDATE `objects_types` SET `OwnerTimeout` = 3000 WHERE `ID` = 1686");
      dbi.Update("UPDATE `objects_types` SET `ParentID` = 130, `Name` = 'Hexen Wall 3', `IsMovableObject` = 0, `IsUnmovableobject` = 1, `FaceImage` = 'art\\\\2D\\\\Objects\\\\sign.png', `BasePrice` = 20, `OwnerTimeout` = NULL WHERE `ID` = 1692");
      dbi.Update("UPDATE `recipe` SET `SkillTypeID` = 18 WHERE `ID` = 341");
      dbi.Update("UPDATE `recipe` SET `SkillTypeID` = 8 WHERE `ID` = 660");
      dbi.Update("UPDATE `recipe` SET `SkillTypeID` = 8 WHERE `ID` = 661");
      dbi.Update("UPDATE `recipe_requirement` SET `MaterialObjectTypeID` = 415 WHERE `ID` = 576");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Hexen Wall 3','Object Kha Mod',36,8,100,1692,100,1,0,0,'art\\\\2D\\\\Objects\\\\sign.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),233,100,50,10,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),262,100,25,20,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),1489,100,25,10,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Holzschuppen','Object Kha Mod',32,18,60,3001,30,1,1,0,'art\\\\2D\\\\Objects\\\\woodshed.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),233,0,20,4,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),281,0,20,40,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),326,0,30,40,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),1356,0,30,10,0)");
      dbi.Update("DELETE q FROM `recipe_requirement` q JOIN `recipe` r ON r.`ID` = q.`RecipeID` WHERE r.`ID` > 1086 AND r.`ResultObjectTypeID` IN (1059,1060,1061,2403,2410,2456,2564)");
      dbi.Update("DELETE FROM `recipe` WHERE `ID` > 1086 AND `ResultObjectTypeID` IN (1059,1060,1061,2403,2410,2456,2564)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Small Wooden Shed','Object from Jorvik MOD',32,18,60,2403,25,1,0,0,'yolauncher/modpack/mods/Jorvik/art/2D/recipes/small_wooden_shed.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),233,0,20,4,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),281,0,20,40,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),235,0,20,40,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),1356,0,20,10,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Small Stone Bridge','Object from Jorvik MOD',32,19,60,2456,35,1,0,0,'yolauncher/modpack/mods/Jorvik2/art/2D/recipes/small_wooden_bridge.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),269,0,40,100,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),244,0,10,600,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Small Log Wall With Window','Object from Jorvik MOD',32,18,30,2564,35,1,0,0,'yolauncher/modpack/mods/Jorvik2/art/2D/recipes/small_log_wall_with_window.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),233,0,10,2,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),234,0,10,12,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),327,0,10,4,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Wooden Church','Object from Jorvik MOD pack',32,20,60,2410,35,1,0,0,'yolauncher/modpack/mods/Jorvik/art/2D/recipes/wooden_church.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),233,0,30,150,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),268,0,10,250,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),286,0,10,1,1)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),288,0,5,7,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),326,0,5,250,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Gold Coins','Object from Jorvik MOD',453,4,100,1061,101,5,1,0,'art/2D/Items/gold_coins.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),2538,0,50,5,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),2537,0,10,1,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),453,0,10,15,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Silver Coins','Object from Jorvik MOD',453,4,100,1060,101,5,1,0,'art/2D/Items/silver_coins.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),2541,0,50,5,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),2537,0,10,1,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),453,0,10,15,0)");
      dbi.Update("INSERT INTO `recipe` VALUES (NULL,'Copper Coins','Object from Jorvik MOD',453,4,100,1059,101,5,1,0,'art/2D/Items/copper_coins.png')");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),2542,0,50,5,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),2537,0,10,1,0)");
      dbi.Update("INSERT INTO `recipe_requirement` VALUES (NULL,(SELECT MAX(ID) FROM recipe),453,0,10,15,0)");
      // Pins run from a select callback: the DB queue is first-in first-out, and the catalogue Jorvik adds its
      // recipe requirements from callbacks of its own, so anything issued here directly would run before them.
      dbi.Select(KhasandriaCompat, "Pins", "SELECT 1 AS ID");
    }
    function KhasandriaCompat::Pins(%this, %resultSet) {
      if(%resultSet.ok()) {
        // Statues (Jorvik's 15 "Premium Decorations" recipes) need one Health Book (2517), as on the old server.
        // Before the restore below, so a statue site still waiting for its book keeps its requirement row.
        dbi.Update("INSERT INTO `recipe_requirement` (`RecipeID`,`MaterialObjectTypeID`,`Quality`,`Influence`,`Quantity`,`IsRegionItemRequired`) SELECT r.`ID`,2517,0,10,1,0 FROM `recipe` r WHERE r.`ResultObjectTypeID` IN (2504,2505,2506,2508,2509,2510,2511,2512,2513,2514,2515,2521,2522,2523,2534) AND NOT EXISTS (SELECT 1 FROM `recipe_requirement` q WHERE q.`RecipeID` = r.`ID` AND q.`MaterialObjectTypeID` = 2517) ORDER BY r.`ID`");
        // One Wooden Church: keep 2410 (built on this server, recipe in Tuning), hide Jorvik's second model 2529.
        dbi.Update("DELETE q FROM `recipe_requirement` q JOIN `recipe` r ON r.`ID` = q.`RecipeID` WHERE r.`ResultObjectTypeID` = 2529");
        dbi.Update("DELETE FROM `recipe` WHERE `ResultObjectTypeID` = 2529");
        // restart guard, second half: runs after every other mod's queued inserts (first-in first-out)
        dbi.Update("CREATE TABLE IF NOT EXISTS `rampart_parked_requirements` LIKE `unmovable_objects_requirements`");
        dbi.Update("INSERT IGNORE INTO `unmovable_objects_requirements` SELECT s.* FROM `rampart_parked_requirements` s JOIN `recipe_requirement` q ON q.ID = s.RecipeRequirementID JOIN `unmovable_objects` u ON u.ID = s.UnmovableObjectID");
        dbi.Update("DELETE FROM `rampart_parked_requirements`");
      }
      dbi.remove(%resultSet);
      %resultSet.delete();
    }
  function KhasandriaCompat::ObjectsTypes3000() { // was id 3000
    return new ScriptObject(ObjectsTypes3000 : ObjectsTypes)
    {
        id = 3000;
        ParentID = 1457;
        ObjectName = "Faehrmann";
        IsContainer = 0;
        IsMovableObject = 1;
        IsUnmovableobject = 0;
        IsTool = 0;
        IsDevice = 0;
        IsDoor = 0;
        IsPremium = 0;
        MaxContSize = 0;
        Length = 0;
        MaxStackSize = 0;
        UnitWeight = 1000;
        BackgrndImage = "";
        WorkAreaTop = 0;
        WorkAreaLeft = 0;
        WorkAreaWidth = 0;
        WorkAreaHeight = 0;
        BtnCloseTop = 0;
        BtnCloseLeft = 0;
        FaceImage = "";
        Description = "";
        BasePrice = 0;
        OwnerTimeout = 0;
        AllowExportFromRed = 0;
        AllowExportFromGreen = 0;
    };
  }
  function KhasandriaCompat::ObjectsTypes3001() { // was id 3001
    return new ScriptObject(ObjectsTypes3001 : ObjectsTypes)
    {
        id = 3001;
        ParentID = 69;
        ObjectName = "Holzschuppen";
        IsContainer = 1;
        IsMovableObject = 0;
        IsUnmovableobject = 1;
        IsTool = 0;
        IsDevice = 0;
        IsDoor = 0;
        IsPremium = 0;
        MaxContSize = 10000000;
        Length = 8;
        MaxStackSize = 1;
        UnitWeight = 20000;
        BackgrndImage = "art\\\\images\\\\warehouse";
        WorkAreaTop = 0;
        WorkAreaLeft = 0;
        WorkAreaWidth = 0;
        WorkAreaHeight = 0;
        BtnCloseTop = 0;
        BtnCloseLeft = 0;
        FaceImage = "art\\\\2D\\\\Objects\\\\woodshed.png";
        Description = "Object from Kha Mod";
        BasePrice = NULL;
        OwnerTimeout = NULL;
        AllowExportFromRed = 0;
        AllowExportFromGreen = 0;
    };
  }
};
activatePackage(KhasandriaCompat);
