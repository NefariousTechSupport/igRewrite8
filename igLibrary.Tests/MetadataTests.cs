/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Tests;

using igLibrary.Core;
using igLibrary.Vfx;

public class MetadataTest
{
	/// <summary>
	/// Just load a game and ensure igNamedObject is good
	/// </summary>
	/// <param name="game">The game to load</param>
	/// <param name="basePlatform">The platform the metaobjects file was from</param>
	private void LoadingAGame(igArkCore.EGame game, IG_CORE_PLATFORM basePlatform)
	{
		// Ensure loading actually works
		igArkCore.ReadFromXmlFile(game);

		// Grabbing a type
		igMetaObject? namedObjectMeta = igArkCore.GetObjectMeta("igNamedObject");
		Assert.NotNull(namedObjectMeta);

		// Check fields
		Assert.Single(namedObjectMeta._metaFields);

		Assert.IsType<igStringMetaField>(namedObjectMeta._metaFields[0]);
		igStringMetaField nameField = (igStringMetaField)namedObjectMeta._metaFields[0];

		Assert.Equal("_name", nameField._fieldName);

		uint offset = igAlchemyCore.isPlatform64Bit(basePlatform) ? 0x0Cu : 0x08u;
		Assert.Equal(offset, nameField._offset);

		// Reset
		igArkCore.Reset();
	}



	/// <summary>
	/// Load superchargers and check igNamedObject
	/// </summary>
	[Fact]
	public void LoadingSuperchargers()
	{
		LoadingAGame(igArkCore.EGame.EV_SkylandersSuperchargers, IG_CORE_PLATFORM.IG_CORE_PLATFORM_PS3);
	}



	/// <summary>
	/// Load imaginators and check igNamedObject
	/// </summary>
	[Fact]
	public void LoadingImaginators()
	{
		LoadingAGame(igArkCore.EGame.EV_SkylandersImaginators,   IG_CORE_PLATFORM.IG_CORE_PLATFORM_PS3);
	}



	/// <summary>
	/// Ensure #75 does not regress, similar to ImaginatorsMaterialTypeBug
	/// </summary>
	public void igVfxDrawTexturedOperatorMaterialHandleBug(igArkCore.EGame game)
	{
		igArkCore.ReadFromXmlFile(game);

		// igVfxDrawTexturedOperator

		igMetaObject? drawTexturedOperator = igArkCore.GetObjectMeta("igVfxDrawTexturedOperator");
		Assert.NotNull(drawTexturedOperator);
		igMetaField? materialField = drawTexturedOperator.GetFieldByName("_material");
		Assert.NotNull(materialField);
		Assert.IsType<igHandleMetaField>(materialField);
		igHandleMetaField materialHandleField = (igHandleMetaField)materialField;
		Assert.NotNull(materialHandleField._metaObject);
		Assert.Equal("igMaterial", materialHandleField._metaObject._name);
	}



	/// <summary>
	/// Ensure #75 does not regress, similar to ImaginatorsMaterialTypeBug
	/// </summary>
	[Fact]
	public void SuperChargersigVfxDrawTexturedOperatorMaterialHandleBug() => igVfxDrawTexturedOperatorMaterialHandleBug(igArkCore.EGame.EV_SkylandersSuperchargers);



	/// <summary>
	/// Ensure #75 does not regress, similar to ImaginatorsMaterialTypeBug
	/// </summary>
	[Fact]
	public void ImaginatorsigVfxDrawTexturedOperatorMaterialHandleBug() => igVfxDrawTexturedOperatorMaterialHandleBug(igArkCore.EGame.EV_SkylandersImaginators);



	/// <summary>
	/// Ensure issues for imaginators #60, #61, and #62 are not regressed
	/// </summary>
	[Fact]
	public void ImaginatorsMaterialTypeBug()
	{
		igArkCore.ReadFromXmlFile(igArkCore.EGame.EV_SkylandersImaginators);

		// igFxMateriaList

		igMetaObject? fxMaterialList = igArkCore.GetObjectMeta("igFxMaterialList");
		Assert.NotNull(fxMaterialList);
		Assert.NotNull(fxMaterialList._parent);
		Assert.Equal("igObjectList", fxMaterialList._parent._name);
		Assert.Equal(3, fxMaterialList._metaFields.Count);
		Assert.IsType<igMemoryRefMetaField>(fxMaterialList._metaFields[2]);
		Assert.Equal("_data", fxMaterialList._metaFields[2]._fieldName);

		igMemoryRefMetaField dataField = (igMemoryRefMetaField)fxMaterialList._metaFields[2];
		Assert.IsType<igObjectRefMetaField>(dataField._memType);
		igObjectRefMetaField dataMemType = (igObjectRefMetaField)dataField._memType;
		Assert.Equal("igMaterial", dataMemType._metaObject._name);

		// CGuiBehaviorSkylanderCreate

		igMetaObject? skylanderCreateMeta = igArkCore.GetObjectMeta("CGuiBehaviorSkylanderCreate");
		Assert.NotNull(skylanderCreateMeta);
		igMetaField? tassetIconField = skylanderCreateMeta.GetFieldByName("_tassetIcon");
		Assert.NotNull(tassetIconField);
		Assert.IsType<igObjectRefMetaField>(tassetIconField);
		igMetaObject? tassetMetaobject = ((igObjectRefMetaField)tassetIconField)._metaObject;
		Assert.NotNull(tassetMetaobject);
		Assert.Equal("igMaterial", tassetMetaobject._name);

		// CCYOSClassData

		igMetaObject? cyosMetaobject = igArkCore.GetObjectMeta("CCYOSClassData");
		Assert.NotNull(cyosMetaobject);
		igMetaField? classImageField = cyosMetaobject.GetFieldByName("_classImage");
		Assert.NotNull(classImageField);
		Assert.IsType<igObjectRefMetaField>(classImageField);
		igMetaObject? classImageMetaobject = ((igObjectRefMetaField)classImageField)._metaObject;
		Assert.NotNull(classImageMetaobject);
		Assert.Equal("igMaterial", classImageMetaobject._name);

		igArkCore.Reset();
	}



	/// <summary>
	/// Ensure that the metadata for igVfxModulationHelper has been corrected
	/// The one from the metadata dump is actually incorrect, screw you vv
	/// </summary>
	private void VfxModulationHelperChecks(igArkCore.EGame game)
	{
		igArkCore.ReadFromXmlFile(game);

		igCompoundMetaFieldInfo? modulationHelperMeta = igArkCore.GetCompoundFieldInfo(nameof(igVfxModulationHelperMetaField));
		Assert.NotNull(modulationHelperMeta);

		igMetaField? noiseDataField = modulationHelperMeta.GetFieldByName("_noiseData");
		igMetaField? rngField       = modulationHelperMeta.GetFieldByName("_rng");

		Assert.NotNull(noiseDataField);
		Assert.NotNull(rngField);

		Assert.IsType<igStaticMetaField>(noiseDataField);
		Assert.IsType<igStaticMetaField>(rngField);
	}



	/// <summary>
	/// Ensure that the metadata for igVfxModulationHelper has been corrected
	/// </summary>
	[Fact]
	public void SwapForceVfxModulationHelper()   => VfxModulationHelperChecks(igArkCore.EGame.EV_SkylandersSwapForce);



	/// <summary>
	/// Ensure that the metadata for igVfxModulationHelper has been corrected
	/// </summary>
	[Fact]
	public void SuperChargersVfxModulationHelper() => VfxModulationHelperChecks(igArkCore.EGame.EV_SkylandersSuperchargers);



	/// <summary>
	/// Ensure that the metadata for igVfxModulationHelper has been corrected
	/// </summary>
	[Fact]
	public void ImaginatorsVfxModulationHelper()   => VfxModulationHelperChecks(igArkCore.EGame.EV_SkylandersImaginators);



	/// <summary>
	/// Ensure that the metadata for igSamplerStateBundleDescMetaField has been corrected
	/// The one from the metadata dump forgets to list the default for a non-persistent boolean
	/// </summary>
	private void SamplerStateBundleDescChecks(igArkCore.EGame game)
	{
		igArkCore.ReadFromXmlFile(game);

		igCompoundMetaFieldInfo? samplerStateBundleMeta = igArkCore.GetCompoundFieldInfo("igSamplerStateBundleDescMetaField");
		Assert.NotNull(samplerStateBundleMeta);

		igMetaField? hashDirtyField = samplerStateBundleMeta.GetFieldByName("_hashDirty");

		Assert.NotNull(hashDirtyField);

		Assert.IsType<igBoolMetaField>(hashDirtyField);

		Assert.NotNull(hashDirtyField._default);
		Assert.True((bool)hashDirtyField._default);
	}



	/// <summary>
	/// Ensure that the metadata for igVfxModulationHelper has been corrected
	/// </summary>
	[Fact]
	public void SuperChargersSamplerStateBundleDesc() => SamplerStateBundleDescChecks(igArkCore.EGame.EV_SkylandersSuperchargers);



	/// <summary>
	/// Ensure that the metadata for igVfxModulationHelper has been corrected
	/// </summary>
	[Fact]
	public void ImaginatorsSamplerStateBundleDesc()   => SamplerStateBundleDescChecks(igArkCore.EGame.EV_SkylandersImaginators);



	/// <summary>
	/// Checks that the correct enum is assigned to a specific field
	/// </summary>
	/// <param name="metaEnum">The expected metaenum</param>
	/// <param name="metaObject">The metaobject to query</param>
	/// <param name="fieldName">The name of the field to query</param>
	private void AssertCorrectEnum(igMetaEnum metaEnum, igMetaObject metaObject, string fieldName)
	{
		igMetaField? field = metaObject.GetFieldByName(fieldName);
		igEnumMetaField? enumField = field as igEnumMetaField;
		Assert.NotNull(field);
		Assert.NotNull(enumField);
		Assert.Same(metaEnum, enumField._metaEnum);
	}



	/// <summary>
	/// Checks that the correct enum is assigned to a specific field
	/// </summary>
	/// <param name="metaEnum">The expected metaenum</param>
	/// <param name="structInfo">The compound field info to query</param>
	/// <param name="fieldName">The name of the field to query</param>
	private void AssertCorrectEnum(igMetaEnum metaEnum, igCompoundMetaFieldInfo structInfo, string fieldName)
	{
		igMetaField? field = structInfo.GetFieldByName(fieldName);
		igEnumMetaField? enumField = field as igEnumMetaField;
		Assert.NotNull(field);
		Assert.NotNull(enumField);
		Assert.Same(metaEnum, enumField._metaEnum);
	}



	/// <summary>
	/// Checks that the correct enum is assigned to a specific field, where the field is a bitfield
	/// </summary>
	/// <param name="metaEnum">The expected metaenum</param>
	/// <param name="metaObject">The metaobject to query</param>
	/// <param name="fieldName">The name of the field to query</param>
	private void AssertCorrectEnumBitfield(igMetaEnum metaEnum, igMetaObject metaObject, string fieldName)
	{
		igMetaField? field = metaObject.GetFieldByName(fieldName);
		igBitFieldMetaField? bitfieldField = field as igBitFieldMetaField;
		Assert.NotNull(field);
		Assert.NotNull(bitfieldField);
		igEnumMetaField? enumField = bitfieldField._assignmentMetaField as igEnumMetaField;
		Assert.NotNull(enumField);
		Assert.Same(metaEnum, enumField._metaEnum);
	}



	/// <summary>
	/// Ensure that the duplicate Swap Force metadata enums have been renamed properly
	/// </summary>
	[Fact]
	public void SwapForceDuplicateEnumsTest()
	{
		igArkCore.ReadFromXmlFile(igArkCore.EGame.EV_SkylandersSwapForce);

		// Note: Some enums are identical duplicates (same name and members), these include:
		// - CapsMode
		// - FocusScrollMode
		// - TouchScrollMode
		// These aren't tested for, just delete one of the duplicates

		// ETutorialEvent
		{
			igMetaEnum? tutorialArenaMessageEnum        = igArkCore.GetMetaEnum("CTutorialArenaMessage_ETutorialEvent");
			igMetaEnum? tutorialItemShopMessageEnum     = igArkCore.GetMetaEnum("CTutorialItemShopMessage_ETutorialEvent");
			igMetaEnum? tutorialAbilityShopMessageEnum  = igArkCore.GetMetaEnum("CTutorialAbilityShopMessage_ETutorialEvent");
			igMetaEnum? tutorialPortalMasterMessageEnum = igArkCore.GetMetaEnum("CTutorialPortalMasterMessage_ETutorialEvent");
			igMetaObject? tutorialArenaMessageClass        = igArkCore.GetObjectMeta("CTutorialArenaMessage");
			igMetaObject? tutorialItemShopMessageClass     = igArkCore.GetObjectMeta("CTutorialItemShopMessage");
			igMetaObject? tutorialAbilityShopMessageClass  = igArkCore.GetObjectMeta("CTutorialAbilityShopMessage");
			igMetaObject? tutorialPortalMasterMessageClass = igArkCore.GetObjectMeta("CTutorialPortalMasterMessage");

			Assert.NotNull(tutorialArenaMessageEnum);
			Assert.NotNull(tutorialItemShopMessageEnum);
			Assert.NotNull(tutorialAbilityShopMessageEnum);
			Assert.NotNull(tutorialPortalMasterMessageEnum);
			Assert.NotNull(tutorialArenaMessageClass);
			Assert.NotNull(tutorialItemShopMessageClass);
			Assert.NotNull(tutorialAbilityShopMessageClass);
			Assert.NotNull(tutorialPortalMasterMessageClass);

			Assert.NotEmpty(tutorialArenaMessageEnum._names);
			Assert.NotEmpty(tutorialItemShopMessageEnum._names);
			Assert.NotEmpty(tutorialAbilityShopMessageEnum._names);
			Assert.NotEmpty(tutorialPortalMasterMessageEnum._names);

			Assert.Equal("eTE_TwoPlayerOnlyWarning",         tutorialArenaMessageEnum._names[0]);
			Assert.Equal("eTE_EnteredItemShopChooseType",    tutorialItemShopMessageEnum._names[0]);
			Assert.Equal("eTE_EnteredAbilityShopChoosePart", tutorialAbilityShopMessageEnum._names[0]);
			Assert.Equal("eTE_EnteredPortalMasterMenu",      tutorialPortalMasterMessageEnum._names[0]);

			AssertCorrectEnum(tutorialArenaMessageEnum,        tutorialArenaMessageClass,        "_event");
			AssertCorrectEnum(tutorialItemShopMessageEnum,     tutorialItemShopMessageClass,     "_event");
			AssertCorrectEnum(tutorialAbilityShopMessageEnum,  tutorialAbilityShopMessageClass,  "_event");
			AssertCorrectEnum(tutorialPortalMasterMessageEnum, tutorialPortalMasterMessageClass, "_event");
		}

		// ESkylanderMinionAIState

		{
			igMetaEnum? vampyPowerUpComponentEnum                   = igArkCore.GetMetaEnum("CVampyPowerUpComponent_ESkylanderMinionAIState");
			igMetaEnum? treeRexMinionAIComponentEnum                = igArkCore.GetMetaEnum("CTreeRexMinionAIComponent_ESkylanderMinionAIState");
			igMetaEnum? sonicBoomMinionAIComponentEnum              = igArkCore.GetMetaEnum("CSonicBoomMinionAIComponent_ESkylanderMinionAIState");
			igMetaEnum? hexMinionAIComponentEnum                    = igArkCore.GetMetaEnum("CHexMinionAIComponent_ESkylanderMinionAIState");
			igMetaEnum? cynderGhostAIComponentEnum                  = igArkCore.GetMetaEnum("CCynderGhostAIComponent_ESkylanderMinionAIState");
			igMetaEnum? ghostRoasterGhostAIComponentEnum            = igArkCore.GetMetaEnum("CGhostRoasterGhostAIComponent_ESkylanderMinionAIState");
			igMetaEnum? popFizzMinionAIComponentEnum                = igArkCore.GetMetaEnum("CPopFizzMinionAIComponent_ESkylanderMinionAIState");
			igMetaEnum? doubleTroubleExplodingDoubleAIComponentEnum = igArkCore.GetMetaEnum("CDoubleTroubleExplodingDoubleAIComponent_ESkylanderMinionAIState");
			igMetaObject? vampyPowerUpComponentClass                   = igArkCore.GetObjectMeta("CVampyPowerUpComponent");
			igMetaObject? treeRexMinionAIComponentClass                = igArkCore.GetObjectMeta("CTreeRexMinionAIComponent");
			igMetaObject? sonicBoomMinionAIComponentClass              = igArkCore.GetObjectMeta("CSonicBoomMinionAIComponent");
			igMetaObject? hexMinionAIComponentClass                    = igArkCore.GetObjectMeta("CHexMinionAIComponent");
			igMetaObject? cynderGhostAIComponentClass                  = igArkCore.GetObjectMeta("CCynderGhostAIComponent");
			igMetaObject? ghostRoasterGhostAIComponentClass            = igArkCore.GetObjectMeta("CGhostRoasterGhostAIComponent");
			igMetaObject? popFizzMinionAIComponentClass                = igArkCore.GetObjectMeta("CPopFizzMinionAIComponent");
			igMetaObject? doubleTroubleExplodingDoubleAIComponentClass = igArkCore.GetObjectMeta("CDoubleTroubleExplodingDoubleAIComponent");

			Assert.NotNull(vampyPowerUpComponentEnum);
			Assert.NotNull(treeRexMinionAIComponentEnum);
			Assert.NotNull(sonicBoomMinionAIComponentEnum);
			Assert.NotNull(hexMinionAIComponentEnum);
			Assert.NotNull(cynderGhostAIComponentEnum);
			Assert.NotNull(ghostRoasterGhostAIComponentEnum);
			Assert.NotNull(popFizzMinionAIComponentEnum);
			Assert.NotNull(doubleTroubleExplodingDoubleAIComponentEnum);
			Assert.NotNull(vampyPowerUpComponentClass);
			Assert.NotNull(treeRexMinionAIComponentClass);
			Assert.NotNull(sonicBoomMinionAIComponentClass);
			Assert.NotNull(hexMinionAIComponentClass);
			Assert.NotNull(cynderGhostAIComponentClass);
			Assert.NotNull(ghostRoasterGhostAIComponentClass);
			Assert.NotNull(popFizzMinionAIComponentClass);
			Assert.NotNull(doubleTroubleExplodingDoubleAIComponentClass);

			Assert.NotEmpty(vampyPowerUpComponentEnum._names);
			Assert.NotEmpty(treeRexMinionAIComponentEnum._names);
			Assert.NotEmpty(sonicBoomMinionAIComponentEnum._names);
			Assert.NotEmpty(hexMinionAIComponentEnum._names);
			Assert.NotEmpty(ghostRoasterGhostAIComponentEnum._names);
			Assert.NotEmpty(popFizzMinionAIComponentEnum._names);
			Assert.NotEmpty(doubleTroubleExplodingDoubleAIComponentEnum._names);

			Assert.Equal(6,                     vampyPowerUpComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Idle",         vampyPowerUpComponentEnum._names[0]);
			Assert.Equal("eSMAIS_TakeOff",      vampyPowerUpComponentEnum._names[1]);
			Assert.Equal("eSMAIS_MoveToTarget", vampyPowerUpComponentEnum._names[2]);
			Assert.Equal("eSMAIS_Attack",       vampyPowerUpComponentEnum._names[3]);
			Assert.Equal("eSMAIS_MoveToHero",   vampyPowerUpComponentEnum._names[4]);
			Assert.Equal("eSMAIS_Land",         vampyPowerUpComponentEnum._names[5]);

			AssertCorrectEnum(vampyPowerUpComponentEnum, vampyPowerUpComponentClass, "_currentState");

			Assert.Equal(7,                     treeRexMinionAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Idle",         treeRexMinionAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_IdleAction",   treeRexMinionAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_TakeOff",      treeRexMinionAIComponentEnum._names[2]);
			Assert.Equal("eSMAIS_MoveToTarget", treeRexMinionAIComponentEnum._names[3]);
			Assert.Equal("eSMAIS_Attack",       treeRexMinionAIComponentEnum._names[4]);
			Assert.Equal("eSMAIS_MoveToHero",   treeRexMinionAIComponentEnum._names[5]);
			Assert.Equal("eSMAIS_Land",         treeRexMinionAIComponentEnum._names[6]);

			AssertCorrectEnum(treeRexMinionAIComponentEnum, treeRexMinionAIComponentClass, "_currentState");

			Assert.Equal(7,                     sonicBoomMinionAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Idle",         sonicBoomMinionAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_InPlace",      sonicBoomMinionAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_FollowHero",   sonicBoomMinionAIComponentEnum._names[2]);
			Assert.Equal("eSMAIS_MoveToTarget", sonicBoomMinionAIComponentEnum._names[3]);
			Assert.Equal("eSMAIS_Attack",       sonicBoomMinionAIComponentEnum._names[4]);
			Assert.Equal("eSMAIS_Growing",      sonicBoomMinionAIComponentEnum._names[5]);
			Assert.Equal("eSMAIS_RunToEgg",     sonicBoomMinionAIComponentEnum._names[6]);

			AssertCorrectEnum(sonicBoomMinionAIComponentEnum, sonicBoomMinionAIComponentClass, "_currentState");

			Assert.Equal(3,                       hexMinionAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Idle",           hexMinionAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_RotateToTarget", hexMinionAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_Attack",         hexMinionAIComponentEnum._names[2]);

			AssertCorrectEnum(hexMinionAIComponentEnum, hexMinionAIComponentClass, "_currentState");

			Assert.Equal(6,                     cynderGhostAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Idle",         cynderGhostAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_MoveToAttack", cynderGhostAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_Attack",       cynderGhostAIComponentEnum._names[2]);
			Assert.Equal("eSMAIS_MoveToIdle",   cynderGhostAIComponentEnum._names[3]);
			Assert.Equal("eSMAIS_Explode",      cynderGhostAIComponentEnum._names[4]);
			Assert.Equal("eSMAIS_Death",        cynderGhostAIComponentEnum._names[5]);

			AssertCorrectEnum(cynderGhostAIComponentEnum, cynderGhostAIComponentClass, "_currentState");

			Assert.Equal(7,                     ghostRoasterGhostAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Spawning",     ghostRoasterGhostAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_Idle",         ghostRoasterGhostAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_MoveToAttack", ghostRoasterGhostAIComponentEnum._names[2]);
			Assert.Equal("eSMAIS_Attack",       ghostRoasterGhostAIComponentEnum._names[3]);
			Assert.Equal("eSMAIS_MoveToIdle",   ghostRoasterGhostAIComponentEnum._names[4]);
			Assert.Equal("eSMAIS_Explode",      ghostRoasterGhostAIComponentEnum._names[5]);
			Assert.Equal("eSMAIS_Death",        ghostRoasterGhostAIComponentEnum._names[6]);

			AssertCorrectEnum(ghostRoasterGhostAIComponentEnum, ghostRoasterGhostAIComponentClass, "_currentState");

			Assert.Equal(6,                       popFizzMinionAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Idle",           popFizzMinionAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_MoveAroundHero", popFizzMinionAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_FollowHero",     popFizzMinionAIComponentEnum._names[2]);
			Assert.Equal("eSMAIS_MoveToTarget",   popFizzMinionAIComponentEnum._names[3]);
			Assert.Equal("eSMAIS_Attack",         popFizzMinionAIComponentEnum._names[4]);
			Assert.Equal("eSMAIS_Death",          popFizzMinionAIComponentEnum._names[5]);

			AssertCorrectEnum(popFizzMinionAIComponentEnum, popFizzMinionAIComponentClass, "_currentState");

			Assert.Equal(6,                       doubleTroubleExplodingDoubleAIComponentEnum._names.Count);
			Assert.Equal("eSMAIS_Spawn",          doubleTroubleExplodingDoubleAIComponentEnum._names[0]);
			Assert.Equal("eSMAIS_Idle",           doubleTroubleExplodingDoubleAIComponentEnum._names[1]);
			Assert.Equal("eSMAIS_Follow",         doubleTroubleExplodingDoubleAIComponentEnum._names[2]);
			Assert.Equal("eSMAIS_ReachTarget",    doubleTroubleExplodingDoubleAIComponentEnum._names[3]);
			Assert.Equal("eSMAIS_LaunchAttack",   doubleTroubleExplodingDoubleAIComponentEnum._names[4]);
			Assert.Equal("eSMAIS_Death",          doubleTroubleExplodingDoubleAIComponentEnum._names[5]);

			AssertCorrectEnum(doubleTroubleExplodingDoubleAIComponentEnum, doubleTroubleExplodingDoubleAIComponentClass, "_currentState");
		}

		// Status

		{
			igMetaEnum? fileWorkItemStatusEnum    = igArkCore.GetMetaEnum("igFileWorkItem_Status");
			igMetaEnum? ps3SoftKeyboardStatusEnum = igArkCore.GetMetaEnum("igPS3SoftKeyboard_Status");
			igMetaObject? fileWorkItemClass        = igArkCore.GetObjectMeta("igFileWorkItem");
			igMetaObject? archiveFileWorkItemClass = igArkCore.GetObjectMeta("igArchiveFileWorkItem");
			igMetaObject? ps3SoftKeyboardClass     = igArkCore.GetObjectMeta("igPS3SoftKeyboard");

			Assert.NotNull(fileWorkItemStatusEnum);
			Assert.NotNull(ps3SoftKeyboardStatusEnum);
			Assert.NotNull(fileWorkItemClass);
			Assert.NotNull(archiveFileWorkItemClass);
			Assert.NotNull(ps3SoftKeyboardClass);

			Assert.Equal(0x15, fileWorkItemStatusEnum._names.Count);
			Assert.Equal(0x03, ps3SoftKeyboardStatusEnum._names.Count);

			Assert.Equal("kStatusInactive", fileWorkItemStatusEnum._names[0]);
			Assert.Equal("kActive",         ps3SoftKeyboardStatusEnum._names[0]);

			AssertCorrectEnumBitfield(fileWorkItemStatusEnum, fileWorkItemClass, "_status");
			AssertCorrectEnum(fileWorkItemStatusEnum, archiveFileWorkItemClass, "_userStatus");
			AssertCorrectEnum(ps3SoftKeyboardStatusEnum, ps3SoftKeyboardClass, "_status");
		}

		// EStatus

		{
			igMetaEnum? corruptionStatusEnum                  = igArkCore.GetMetaEnum("Corruption_EStatus");
			igMetaEnum? turboSpeedsterStatusMessageStatusEnum = igArkCore.GetMetaEnum("CTurboSpeedsterStatusMessage_EStatus");
			igMetaObject? corruptionMessageClass                 = igArkCore.GetObjectMeta("CCorruptionMessage");
			igMetaObject? corruptibleComponentClass              = igArkCore.GetObjectMeta("CCorruptibleComponent");
			igMetaObject? filterByCorruptibleStatusClass         = igArkCore.GetObjectMeta("CFilterByCorruptibleStatus");
			igMetaObject? turboSpeedsterStatusMessageStatusClass = igArkCore.GetObjectMeta("CTurboSpeedsterStatusMessage");

			Assert.NotNull(corruptionStatusEnum);
			Assert.NotNull(turboSpeedsterStatusMessageStatusEnum);
			Assert.NotNull(corruptionMessageClass);
			Assert.NotNull(corruptibleComponentClass);
			Assert.NotNull(filterByCorruptibleStatusClass);
			Assert.NotNull(turboSpeedsterStatusMessageStatusClass);

			Assert.Equal(0x06, corruptionStatusEnum._names.Count);
			Assert.Equal(0x02, turboSpeedsterStatusMessageStatusEnum._names.Count);

			Assert.Equal("eS_Pure",         corruptionStatusEnum._names[0]);
			Assert.Equal("eS_BoostStarted", turboSpeedsterStatusMessageStatusEnum._names[0]);

			AssertCorrectEnum(corruptionStatusEnum, corruptionMessageClass,         "_corruptionStatus");
			AssertCorrectEnum(corruptionStatusEnum, corruptibleComponentClass,      "_corruptionStatus");
			AssertCorrectEnum(corruptionStatusEnum, corruptibleComponentClass,      "_statusOnStart");
			AssertCorrectEnum(corruptionStatusEnum, filterByCorruptibleStatusClass, "_status");

			AssertCorrectEnum(turboSpeedsterStatusMessageStatusEnum, turboSpeedsterStatusMessageStatusClass, "_status");
		}

		// EState

		{
			igMetaEnum? guiListItemPopulatorLeaderboardStateEnum = igArkCore.GetMetaEnum("CGuiListItemPopulatorLeaderboard_EState");
			igMetaEnum? sliderStateEnum                          = igArkCore.GetMetaEnum("CSlider_EState");
			igMetaEnum? swarmerAIComponentStateEnum              = igArkCore.GetMetaEnum("CSwarmerAIComponent_EState");
			igMetaEnum? juiceBehaviorObjectivesStateEnum         = igArkCore.GetMetaEnum("CJuiceBehaviorObjectives_EState");
			igMetaEnum? juiceBehaviorPowerZoneHudStateEnum       = igArkCore.GetMetaEnum("CJuiceBehaviorPowerZoneHud_EState");
			igMetaEnum? playerRespawnPointFinderStateEnum        = igArkCore.GetMetaEnum("CPlayerRespawnPointFinder_EState");
			igMetaObject? juiceListItemPopulatorLeaderboardStateClass = igArkCore.GetObjectMeta("CJuiceListItemPopulatorLeaderboard");
			igMetaObject? sliderStateClass                            = igArkCore.GetObjectMeta("CSlider");
			igMetaObject? swarmerAIComponentStateClass                = igArkCore.GetObjectMeta("CSwarmerAIComponent");
			igMetaObject? juiceBehaviorObjectivesStateClass           = igArkCore.GetObjectMeta("CJuiceBehaviorObjectives");
			igMetaObject? juiceBehaviorPowerZoneHudStateClass         = igArkCore.GetObjectMeta("CJuiceBehaviorPowerZoneHud");
			igMetaObject? playerRespawnPointFinderStateClass          = igArkCore.GetObjectMeta("CPlayerRespawnPointFinder");

			Assert.NotNull(guiListItemPopulatorLeaderboardStateEnum);
			Assert.NotNull(sliderStateEnum);
			Assert.NotNull(swarmerAIComponentStateEnum);
			Assert.NotNull(juiceBehaviorObjectivesStateEnum);
			Assert.NotNull(juiceBehaviorPowerZoneHudStateEnum);
			Assert.NotNull(playerRespawnPointFinderStateEnum);
			Assert.NotNull(juiceListItemPopulatorLeaderboardStateClass);
			Assert.NotNull(sliderStateClass);
			Assert.NotNull(swarmerAIComponentStateClass);
			Assert.NotNull(juiceBehaviorObjectivesStateClass);
			Assert.NotNull(juiceBehaviorPowerZoneHudStateClass);
			Assert.NotNull(playerRespawnPointFinderStateClass);

			Assert.Equal(3,                 guiListItemPopulatorLeaderboardStateEnum._names.Count);
			Assert.Equal("eS_Idle",         guiListItemPopulatorLeaderboardStateEnum._names[0]);
			Assert.Equal("eS_ReadPending",  guiListItemPopulatorLeaderboardStateEnum._names[1]);
			Assert.Equal("eS_ReadComplete", guiListItemPopulatorLeaderboardStateEnum._names[2]);

			AssertCorrectEnum(guiListItemPopulatorLeaderboardStateEnum, juiceListItemPopulatorLeaderboardStateClass, "_state");

			Assert.Equal(5,              sliderStateEnum._names.Count);
			Assert.Equal("eSTT_Standby", sliderStateEnum._names[0]);
			Assert.Equal("eSTT_EaseIn",  sliderStateEnum._names[1]);
			Assert.Equal("eSTT_Sustain", sliderStateEnum._names[2]);
			Assert.Equal("eSTT_EaseOut", sliderStateEnum._names[3]);
			Assert.Equal("eSTT_Done",    sliderStateEnum._names[4]);

			AssertCorrectEnum(sliderStateEnum, sliderStateClass, "_currentState");

			Assert.Equal(5,                        swarmerAIComponentStateEnum._names.Count);
			Assert.Equal("eS_Unaware",             swarmerAIComponentStateEnum._names[0]);
			Assert.Equal("eS_ApproachDestination", swarmerAIComponentStateEnum._names[1]);
			Assert.Equal("eS_AttackTrigger",       swarmerAIComponentStateEnum._names[2]);
			Assert.Equal("eS_AttackFinish",        swarmerAIComponentStateEnum._names[3]);
			Assert.Equal("eS_AttackWait",          swarmerAIComponentStateEnum._names[4]);

			AssertCorrectEnum(swarmerAIComponentStateEnum, swarmerAIComponentStateClass, "_state");

			Assert.Equal(3,              juiceBehaviorObjectivesStateEnum._names.Count);
			Assert.Equal("eS_Queued",    juiceBehaviorObjectivesStateEnum._names[0]);
			Assert.Equal("eS_Active",    juiceBehaviorObjectivesStateEnum._names[1]);
			Assert.Equal("eS_FadingOut", juiceBehaviorObjectivesStateEnum._names[2]);

			AssertCorrectEnum(juiceBehaviorObjectivesStateEnum, juiceBehaviorObjectivesStateClass, "_state");

			Assert.Equal(4,          juiceBehaviorPowerZoneHudStateEnum._names.Count);
			Assert.Equal("eS_Intro", juiceBehaviorPowerZoneHudStateEnum._names[0]);
			Assert.Equal("eS_Idle",  juiceBehaviorPowerZoneHudStateEnum._names[1]);
			Assert.Equal("eS_Outro", juiceBehaviorPowerZoneHudStateEnum._names[2]);
			Assert.Equal("eS_Done",  juiceBehaviorPowerZoneHudStateEnum._names[3]);

			AssertCorrectEnum(juiceBehaviorPowerZoneHudStateEnum, juiceBehaviorPowerZoneHudStateClass, "_state");

			Assert.Equal(4,               playerRespawnPointFinderStateEnum._names.Count);
			Assert.Equal("eS_None",       playerRespawnPointFinderStateEnum._names[0]);
			Assert.Equal("eS_InProgress", playerRespawnPointFinderStateEnum._names[1]);
			Assert.Equal("eS_Success",    playerRespawnPointFinderStateEnum._names[2]);
			Assert.Equal("eS_Failure",    playerRespawnPointFinderStateEnum._names[3]);

			AssertCorrectEnum(playerRespawnPointFinderStateEnum, playerRespawnPointFinderStateClass, "_state");
		}

		// EResult

		{
			igMetaEnum? playerRespawnGroundCheckerEnum  = igArkCore.GetMetaEnum("CPlayerRespawnGroundChecker_EResult");
			igMetaEnum? playerRespawnBlockerCheckerEnum = igArkCore.GetMetaEnum("CPlayerRespawnBlockerChecker_EResult");
			igMetaObject? playerRespawnGroundCheckerClass  = igArkCore.GetObjectMeta("CPlayerRespawnGroundChecker");
			igMetaObject? playerRespawnBlockerCheckerClass = igArkCore.GetObjectMeta("CPlayerRespawnBlockerChecker");

			Assert.NotNull(playerRespawnGroundCheckerEnum);
			Assert.NotNull(playerRespawnBlockerCheckerEnum);
			Assert.NotNull(playerRespawnGroundCheckerClass);
			Assert.NotNull(playerRespawnBlockerCheckerClass);

			Assert.Equal(0x04, playerRespawnGroundCheckerEnum._names.Count);
			Assert.Equal(0x04, playerRespawnBlockerCheckerEnum._names.Count);

			Assert.Equal("eR_Failure", playerRespawnGroundCheckerEnum._names[3]);
			Assert.Equal("eR_Clear",   playerRespawnBlockerCheckerEnum._names[3]);

			AssertCorrectEnum(playerRespawnGroundCheckerEnum,  playerRespawnGroundCheckerClass,  "_result");
			AssertCorrectEnum(playerRespawnBlockerCheckerEnum, playerRespawnBlockerCheckerClass, "_result");
		}

		// EPriority

		{
			igMetaEnum? guiManagerPriorityEnum                 = igArkCore.GetMetaEnum("CGuiManager_EPriority");
			igMetaEnum? visualDataBoxComponentDataPriorityEnum = igArkCore.GetMetaEnum("CVisualDataBoxComponentData_EPriority");
			igMetaObject? juiceOpenMenuMessageClass            = igArkCore.GetObjectMeta("CJuiceOpenMenuMessage");
			igMetaObject? uiParamsClass                        = igArkCore.GetObjectMeta("CUIParams");
			igCompoundMetaFieldInfo? uiParamsStruct            = igArkCore.GetCompoundFieldInfo("UIParamsMetaField");
			igMetaObject? visualDataBoxClass                   = igArkCore.GetObjectMeta("CVisualDataBox");

			Assert.NotNull(guiManagerPriorityEnum);
			Assert.NotNull(visualDataBoxComponentDataPriorityEnum);
			Assert.NotNull(juiceOpenMenuMessageClass);
			Assert.NotNull(uiParamsClass);
			Assert.NotNull(uiParamsStruct);
			Assert.NotNull(visualDataBoxClass);

			Assert.Equal(0x09, guiManagerPriorityEnum._names.Count);
			Assert.Equal(0x03, visualDataBoxComponentDataPriorityEnum._names.Count);

			AssertCorrectEnum(guiManagerPriorityEnum, juiceOpenMenuMessageClass, "_priority");
			AssertCorrectEnum(guiManagerPriorityEnum, juiceOpenMenuMessageClass, "_disableUnder");
			AssertCorrectEnum(guiManagerPriorityEnum, uiParamsClass, "_priority");
			AssertCorrectEnum(guiManagerPriorityEnum, uiParamsClass, "_disableUnder");
			AssertCorrectEnum(guiManagerPriorityEnum, uiParamsStruct, "_priority");
			AssertCorrectEnum(guiManagerPriorityEnum, uiParamsStruct, "_disableUnder");

			AssertCorrectEnum(visualDataBoxComponentDataPriorityEnum, visualDataBoxClass, "_priority");
		}

		// Priority

		{
			igMetaEnum? fileWorkItemPriorityEnum = igArkCore.GetMetaEnum("igFileWorkItem_Priority");
			igMetaEnum? threadPriorityEnum       = igArkCore.GetMetaEnum("igThread_Priority");
			igMetaObject? fileWorkItemClass   = igArkCore.GetObjectMeta("igFileWorkItem");
			igMetaObject? archiveManagerClass = igArkCore.GetObjectMeta("igArchiveManager");
			igMetaObject? fileClass           = igArkCore.GetObjectMeta("igFile");
			igMetaObject? threadClass         = igArkCore.GetObjectMeta("igThread");

			Assert.NotNull(fileWorkItemPriorityEnum);
			Assert.NotNull(threadPriorityEnum);
			Assert.NotNull(fileWorkItemClass);
			Assert.NotNull(archiveManagerClass);
			Assert.NotNull(fileClass);
			Assert.NotNull(threadClass);

			Assert.Equal(0x03, fileWorkItemPriorityEnum._names.Count);
			Assert.Equal(0x04, threadPriorityEnum._names.Count);

			AssertCorrectEnumBitfield(fileWorkItemPriorityEnum, fileWorkItemClass,   "_priority");
			AssertCorrectEnum(fileWorkItemPriorityEnum,         archiveManagerClass, "_lastPriority");
			AssertCorrectEnum(fileWorkItemPriorityEnum,         fileClass,           "_priority");

			AssertCorrectEnum(threadPriorityEnum,       threadClass, "_priority");
		}

		// EJumpPolicy

		{
			igMetaEnum? grindRailJumpPointEnum       = igArkCore.GetMetaEnum("CGrindRailPoint_EJumpPolicy");
			igMetaEnum? turboSpeedsterSpinePointEnum = igArkCore.GetMetaEnum("CTurboSpeedsterSplinePoint_EJumpPolicy");
			igMetaObject? grindRailJumpPointClass       = igArkCore.GetObjectMeta("CGrindRailPoint");
			igMetaObject? turboSpeedsterSpinePointClass = igArkCore.GetObjectMeta("CTurboSpeedsterSplinePoint");

			Assert.NotNull(grindRailJumpPointEnum);
			Assert.NotNull(turboSpeedsterSpinePointEnum);
			Assert.NotNull(grindRailJumpPointClass);
			Assert.NotNull(turboSpeedsterSpinePointClass);

			Assert.Equal(0x05, grindRailJumpPointEnum._names.Count);
			Assert.Equal(0x02, turboSpeedsterSpinePointEnum._names.Count);

			AssertCorrectEnum(grindRailJumpPointEnum,       grindRailJumpPointClass,       "_jumpPolicy");
			AssertCorrectEnum(turboSpeedsterSpinePointEnum, turboSpeedsterSpinePointClass, "_jumpPolicy");
		}

		// EType

		{
			igMetaEnum? networkEventMapProgressEnum = igArkCore.GetMetaEnum("CNetworkEventMapProgress_EType");
			igMetaEnum? networkEventMenuEnum        = igArkCore.GetMetaEnum("CNetworkEventMenu_EType");
			igMetaObject? networkEventMapProgressClass = igArkCore.GetObjectMeta("CNetworkEventMapProgress");
			igMetaObject? networkEventMenuClass        = igArkCore.GetObjectMeta("CNetworkEventMenu");

			Assert.NotNull(networkEventMapProgressEnum);
			Assert.NotNull(networkEventMenuEnum);
			Assert.NotNull(networkEventMapProgressClass);
			Assert.NotNull(networkEventMenuClass);

			Assert.Equal(0x14, networkEventMapProgressEnum._names.Count);
			Assert.Equal(0x02, networkEventMenuEnum._names.Count);

			AssertCorrectEnum(networkEventMapProgressEnum, networkEventMapProgressClass, "_progressType");
			AssertCorrectEnum(networkEventMenuEnum,        networkEventMenuClass,        "_eventType");
		}
	}



	/// <summary>
	/// Define missing metadata that still gets referenced
	/// </summary>
	[Fact]
	public void SwapForcePeachesAliasTests()
	{
		// Peaches is related to debugging hence it was stripped, but IGZs still
		// can reference it

		igArkCore.ReadFromXmlFile(igArkCore.EGame.EV_SkylandersSwapForce);

		// igPeachesAlias

		igMetaObject? peachesAliasClass = igArkCore.GetObjectMeta("igPeachesAlias");
		Assert.NotNull(peachesAliasClass);
		Assert.NotNull(peachesAliasClass._parent);
		Assert.Equal(nameof(igObject), peachesAliasClass._parent._name);
		Assert.Equal(2, peachesAliasClass._metaFields.Count);
		Assert.Equal("_realName",  peachesAliasClass._metaFields[0]._fieldName);
		Assert.Equal("_aliasName", peachesAliasClass._metaFields[1]._fieldName);
		Assert.True(peachesAliasClass._metaFields[0]._offset < peachesAliasClass._metaFields[1]._offset);
		Assert.IsType<igStringMetaField>(peachesAliasClass._metaFields[0]);
		Assert.IsType<igStringMetaField>(peachesAliasClass._metaFields[1]);

		Assert.False(((igStringMetaField)peachesAliasClass._metaFields[0])._construct);
		Assert.True( ((igStringMetaField)peachesAliasClass._metaFields[0])._destruct);
		Assert.False(((igStringMetaField)peachesAliasClass._metaFields[0])._reconstruct);
		Assert.True(( (igStringMetaField)peachesAliasClass._metaFields[0])._refCounted);

		Assert.False(((igStringMetaField)peachesAliasClass._metaFields[1])._construct);
		Assert.True( ((igStringMetaField)peachesAliasClass._metaFields[1])._destruct);
		Assert.False(((igStringMetaField)peachesAliasClass._metaFields[1])._reconstruct);
		Assert.True(( (igStringMetaField)peachesAliasClass._metaFields[1])._refCounted);

		igMetaObject? peachesAliasList = igArkCore.GetObjectMeta("igPeachesAliasList");
		Assert.NotNull(peachesAliasList);
		Assert.NotNull(peachesAliasList._parent);
		Assert.Equal(nameof(igObjectList), peachesAliasList._parent._name);
		Assert.Equal(peachesAliasList._metaFields.Count, peachesAliasList._parent._metaFields.Count);

		igMetaField? dataField = peachesAliasList.GetFieldByName("_data");
		Assert.NotNull(dataField);

		Assert.IsType<igMemoryRefMetaField>(dataField);
		Assert.IsType<igObjectRefMetaField>(((igMemoryRefMetaField)dataField)._memType);
		Assert.Equal(peachesAliasClass, ((igObjectRefMetaField)((igMemoryRefMetaField)dataField)._memType)._metaObject);
	}
}