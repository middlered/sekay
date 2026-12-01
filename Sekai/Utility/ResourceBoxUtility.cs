// Sekai.Utility.ResourceBoxUtility
namespace Sekai.Utility;

class ResourceBoxUtility
{
    public static void CreateCostumeThumbnail(int costume3dID, RectTransform createRoot, UserResourceFactory.ResourceSetting.Setting setting, Vector2 thumbnailSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UserResourceFactory.CreateThumbnail(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsThumbnail.SetSizeDelta);

    B4:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateThumbnail(MasterResourceBox box, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4)
    {
        TailCall(Sekai.UserResourceFactory.CreateThumbnail);
    }

    public static UIPartsThumbnail CreateThumbnail(ResourceBoxDetail detail, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4)
    {
        TailCall(Sekai.UserResourceFactory.CreateThumbnail);
    }

    public static UIPartsThumbnail CreateThumbnail(UserResource resource, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4, UserResourceFactory.ResourceSetting.Setting resourceSetting)
    {
        TailCall(Sekai.UserResourceFactory.CreateThumbnail);
    }

    public static UIPartsThumbnail CreateThumbnail(string assetBundleName, string fileName, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4)
    {
        TailCall(Sekai.UserResourceFactory.CreateThumbnail);
    }

    public static string GetResourceDescription(UserResource resource)
    {
        if (x0 == 0) goto B2;
        _ = UserResource.ResourceType;
        TailCall(Sekai.Utility.ResourceBoxUtility.GetResourceDescription);

    B2:
        UnresolvedCall();
    }

    public static string GetResourceDescription(int resourceId, ResourceType resourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        // cmp w21, #0xa
        if (ArmCondition.LE) goto B88;
        // cmp w21, #0x28
        if (ArmCondition.LE) goto B96;
        // cmp w21, #0x29
        if (ArmCondition.EQ) goto B13;
        // cmp w21, #0x2a
        if (ArmCondition.EQ) goto B31;
        // cmp w21, #0x2b
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B42;

    B7:
        return Result();

    B88:
        // cmp w21, #1
        if (ArmCondition.GT) goto B92;
        if (w21 == 0) goto B100;
        // cmp w21, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        WordingManager.Get(/* … */);
        return Result();

    B92:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w21, #0xa
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterPracticeTicket(/* … */);
        if (x0 != 0) goto B30;
        UnresolvedCall();
        goto B79;

    B96:
        // cmp w21, #0xb
        if (ArmCondition.EQ) goto B28;
        // cmp w21, #0xd
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterBoostItem(/* … */);
        if (x0 == 0) goto B41;
        return Result();

    B100:
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        WordingManager.Get(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<MasterMaterialModel>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B46;
        MasterMaterialModel.IsPassChangeTextTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        _ = MasterMaterialModel.FlavorText2;
        return Result();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B43;
        return Result();

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterSkillPracticeTicket(/* … */);
        if (x0 == 0) goto B44;

    B30:
        return Result();

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 == 0) goto B45;
        return Result();

    B34:
        _ = MasterMaterialModel.FlavorText;
        return Result();

    B35:
        UnresolvedCall();
        goto B79;

    B36:
        UnresolvedCall();
        goto B79;

    B37:
        UnresolvedCall();
        goto B79;

    B38:
        UnresolvedCall();
        goto B79;

    B39:
        UnresolvedCall();
        goto B79;

    B40:
        UnresolvedCall();
        goto B79;

    B41:
        UnresolvedCall();
        goto B79;

    B42:
        UnresolvedCall();
        goto B79;

    B43:
        UnresolvedCall();
        goto B79;

    B44:
        UnresolvedCall();
        goto B79;

    B45:
        UnresolvedCall();
        goto B79;

    B46:
        UnresolvedCall();
        goto B79;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B78:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetResourceName(UserResource resource, bool useFreeJewelText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterHonorBackground(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B26;
        goto B12;

    B21:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterHonorWord(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B12;

    B26:
        TailCall(System.String.Format);

    B27:
        _ = UserResource.ResourceType;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B28;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        HonorUtility.GetHonorLevelStr(/* … */);
        System.String.Concat(/* … */);

    B28:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B30;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        HonorUtility.GetBondsHonorLevelStr(/* … */);
        TailCall(System.String.Concat);

    B30:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static string GetResourceName(int resourceId, ResourceType resourceType, bool useFreeJewelText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B360;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B360:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B153;
        // cmp w23, #0x3e4
        if (ArmCondition.GT) goto B9;
        // cmp w23, #0x32
        if (ArmCondition.HI) goto B152;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        goto B151;

    B9:
        // cmp w23, #0x3e5
        if (ArmCondition.EQ) goto B25;
        // cmp w23, #0x3e7
        if (ArmCondition.EQ) goto B145;
        // cmp w23, #0x3e9
        if (ArmCondition.NE) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B187;
        MasterDataManager.GetAnother3DMVCutIn(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B193;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B194;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B195;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B152;
        UnresolvedCall();
        if (x0 == 0) goto B196;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B197;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.GetFormat(/* … */);
        goto B151;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B423;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B152;
        _ = MasterMaterial.MaterialType;
        // cmp w8, #6
        if (ArmCondition.NE) goto B151;
        if (x0 == 0) goto B191;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B192;
        System.String.Replace(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B154;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B185;
        goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B155;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B186;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B377;
        goto B144;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B156;
        MasterDataManager.GetMasterEventItem(/* … */);
        goto B372;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B157;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B152;
        goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B158;
        MasterDataManager.GetStreamingLiveTicket(/* … */);

    B372:
        if (x0 != 0) goto B408;
        goto B144;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B159;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        goto B407;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B160;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B152;
        if (x8 == 0) goto B188;

    B377:
        goto B152;
        if (w8 != 0) goto B378;
        UnresolvedCall();

    B378:
        WordingManager.Get(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B161;
        MasterDataManager.GetMasterAreaItem(/* … */);
        goto B420;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B162;
        MasterDataManager.GetMasterStamp(/* … */);
        if (x0 == 0) goto B116;
        if (x19 != 0) goto B152;
        goto B116;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B163;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B152;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B164;
        MasterDataManager.GetMasterBoostItem(/* … */);
        goto B384;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B165;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);

    B384:
        if (x0 == 0) goto B116;
        if (x19 != 0) goto B152;

    B116:
        goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B166;
        MasterDataManager.GetMasterPenlight(/* … */);
        goto B407;
        Mysekai.MysekaiResourceUtility.GetMysekaiBlueprintName(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B167;
        MasterDataManager.GetMasterPracticeTicket(/* … */);
        goto B420;
        if (w8 != 0) goto B389;
        UnresolvedCall();

    B389:
        WordingManager.Get(/* … */);
        goto B151;
        if ((w22 & (1UL << 0)) == 0) goto B148;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        WordingManager.Get(/* … */);
        goto B151;
        if (w8 != 0) goto B390;
        UnresolvedCall();

    B390:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B168;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 != 0) goto B108;
        UnresolvedCall();
        goto B357;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B189;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B152;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B170;
        MasterDataManager.GetMasterVirtualLivePamphlet(/* … */);
        goto B114;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        WordingManager.Get(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B171;
        MasterDataManager.GetMasterBondsHonorWord(/* … */);
        if (x0 == 0) goto B152;
        if (w8 != 0) goto B402;
        UnresolvedCall();

    B402:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B172;
        MasterDataManager.GetMasterVirtualLiveTransitionItem(/* … */);
        goto B420;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);

    B407:
        if (x0 == 0) goto B152;

    B408:
        goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B174;
        MasterDataManager.GetMasterCostume3D(/* … */);
        goto B107;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B175;
        MasterDataManager.GetMasterSkillPracticeTicket(/* … */);
        goto B420;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B176;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 != 0) goto B108;
        UnresolvedCall();
        goto B357;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B177;
        MasterDataManager.GetMasterPlayerFrame(/* … */);
        if (x0 == 0) goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B190;
        MasterDataManager.GetMasterPlayerFrameGroup(/* … */);
        goto B420;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B178;
        MasterDataManager.GetGachaTicket(/* … */);
        goto B420;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x20 == 0) goto B184;
        _ = Mysekai.MysekaiMusicRecordModel.RecordTitle;
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B179;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        goto B420;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B180;
        MasterDataManager.GetMasterAvatarCostume(/* … */);

    B420:
        if (x0 != 0) goto B127;
        goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B181;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B152;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        goto B151;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B182;
        MasterDataManager.GetMasterVirtualItem(/* … */);

    B107:
        if (x0 == 0) goto B152;

    B108:
        goto B152;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B183;
        MasterDataManager.GetSerialCodeItem(/* … */);

    B114:
        if (x0 == 0) goto B144;

    B127:
        goto B152;

    B144:
        goto B152;

    B145:
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B151;

    B148:
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        WordingManager.Get(/* … */);

    B151:

    B152:
        return Result();

    B153:
        UnresolvedCall();

    B423:
        UnresolvedCall();
        goto B357;

    B154:
        UnresolvedCall();
        goto B357;

    B155:
        UnresolvedCall();
        goto B357;

    B156:
        UnresolvedCall();
        goto B357;

    B157:
        UnresolvedCall();
        goto B357;

    B158:
        UnresolvedCall();
        goto B357;

    B159:
        UnresolvedCall();
        goto B357;

    B160:
        UnresolvedCall();
        goto B357;

    B161:
        UnresolvedCall();
        goto B357;

    B162:
        UnresolvedCall();
        goto B357;

    B163:
        UnresolvedCall();
        goto B357;

    B164:
        UnresolvedCall();
        goto B357;

    B165:
        UnresolvedCall();
        goto B357;

    B166:
        UnresolvedCall();
        goto B357;

    B167:
        UnresolvedCall();
        goto B357;

    B168:
        UnresolvedCall();
        goto B357;

    B169:
        UnresolvedCall();
        goto B357;

    B170:
        UnresolvedCall();
        goto B357;

    B171:
        UnresolvedCall();
        goto B357;

    B172:
        UnresolvedCall();
        goto B357;

    B173:
        UnresolvedCall();
        goto B357;

    B174:
        UnresolvedCall();
        goto B357;

    B175:
        UnresolvedCall();
        goto B357;

    B176:
        UnresolvedCall();
        goto B357;

    B177:
        UnresolvedCall();
        goto B357;

    B178:
        UnresolvedCall();
        goto B357;

    B179:
        UnresolvedCall();
        goto B357;

    B180:
        UnresolvedCall();
        goto B357;

    B181:
        UnresolvedCall();
        goto B357;

    B182:
        UnresolvedCall();
        goto B357;

    B183:
        UnresolvedCall();
        goto B357;

    B184:
        UnresolvedCall();
        goto B357;

    B185:
        UnresolvedCall();
        goto B357;

    B186:
        UnresolvedCall();
        goto B357;

    B187:
        UnresolvedCall();
        goto B357;

    B188:
        UnresolvedCall();
        goto B357;

    B189:
        UnresolvedCall();
        goto B357;

    B190:
        UnresolvedCall();
        goto B357;

    B191:
        UnresolvedCall();
        goto B357;

    B192:
        UnresolvedCall();
        goto B357;

    B193:
        UnresolvedCall();
        goto B357;

    B194:
        UnresolvedCall();
        goto B357;

    B195:
        UnresolvedCall();
        goto B357;

    B196:
        UnresolvedCall();
        goto B357;

    B197:
        UnresolvedCall();
        goto B357;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B340;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;
        goto B350;

    B340:
        // cmp w20, #1
        if (ArmCondition.NE) goto B351;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B345;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B344;
        UnresolvedCall();

    B344:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        goto B152;

    B345:
        UnresolvedCall();
        UnresolvedCall();
        goto B357;
        goto B350;
        goto B350;
        goto B350;
        UnresolvedCall();
        goto B351;

    B350:

    B351:
        // cmp w20, #1
        if (ArmCondition.NE) goto B358;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B356;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B355;
        UnresolvedCall();

    B355:
        CP.LogUtility.LogException(/* … */);
        goto B152;

    B356:
        UnresolvedCall();
        UnresolvedCall();

    B357:
        UnresolvedCall();

    B358:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<UserResource> GetResources(MasterResourceBox box, int exchangeCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B11;
        if (x24 == 0) goto B12;
        // cmp w8, #1
        if (x20 == 0) goto B10;
        if (ArmCondition.LT) goto B11;

    B17:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B17;
        goto B11;

    B10:
        if (ArmCondition.GE) goto B13;

    B11:
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
    }

    public static List<UserResource> GetResources(int resourceBoxId, string purpose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B12;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B12;
        if (x23 == 0) goto B13;
        // cmp w8, #1
        if (x19 == 0) goto B11;
        if (ArmCondition.LT) goto B12;

    B18:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B18;
        goto B12;

    B11:
        if (ArmCondition.GE) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
    }

    public static List<UserResource> GetResources(int resourceBoxId, string purpose, int exchangeCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterResourceBox(/* … */);
        TailCall(Sekai.Utility.ResourceBoxUtility.GetResources);

    B4:
        UnresolvedCall();
    }

    public static List<UserResource> GetResourcesByViewType(int resourceBoxId, string purpose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B15;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B15;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (x23 == 0) goto B16;
        // cmp w8, #1
        if (x19 == 0) goto B14;
        if (ArmCondition.LT) goto B15;

    B10:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B10;
        goto B15;

    B12:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        goto B15;

    B14:
        if (ArmCondition.GE) goto B17;

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
