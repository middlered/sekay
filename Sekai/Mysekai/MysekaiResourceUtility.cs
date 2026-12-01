// Sekai.Mysekai.MysekaiResourceUtility
namespace Sekai.Mysekai;

class MysekaiResourceUtility
{
    public static MysekaiPlayerStatusUpdateDialog CreateChainPlayerStatusUpdateDialog(ChainDialogPlayer chainDialogPlayer, MysekaiNormalMissionRewardType playerStatusType, string before, string after)
    {
        Mysekai.MysekaiResourceUtility.CreatePlayerStatusUpdateDialogViewData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.MysekaiPlayerStatusUpdateDialog.Setup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static MysekaiPlayerStatusUpdateDialog CreateChainPlayerStatusUpdateDialog(ChainDialogPlayer chainDialogPlayer, MysekaiPlayerStatusUpdateDialog.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B5;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.MysekaiPlayerStatusUpdateDialog.Setup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreatePlayerStatusThumbnail(MasterMysekaiNormalMissionReward reward, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        Mysekai.MysekaiResourceUtility.CreatePlayerStatusThumbnail(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMysekaiNormalMissionRewardMysekaiRankObtainedExp(/* … */);
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B9;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsThumbnail.SetQuantity(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreatePlayerStatusThumbnail(MysekaiNormalMissionRewardType playerStatusType, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #4
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        TailCall(Sekai.Mysekai.MysekaiResourceUtility.CreatePlayerStatusThumbnail);
    }

    public static UIPartsThumbnail CreatePlayerStatusThumbnail(string assetbundleName, string fileName, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B4;
        UIPartsItemThumbnail.Setup(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private static MysekaiPlayerStatusUpdateDialog.ViewData CreatePlayerStatusUpdateDialogViewData(MysekaiNormalMissionRewardType playerStatusType, string before, string after)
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

    B2:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w22, #3
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        if (w8 != 0) goto B9;
        goto B8;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        CallConstructor<Mysekai.MysekaiPlayerStatusUpdateDialog.ViewData>(/* … */);

    B10:
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        if (w8 != 0) goto B9;
        goto B8;
    }

    public static string GetMysekaiBlueprintName(int blueprintId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B12;
        if (w0 != 0) goto B17;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B17;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        TailCall(System.String.Format);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        TailCall(System.String.Format);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static string GetPlayerStatusWord(MysekaiNormalMissionRewardType playerStatusType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w19, #2
        if (ArmCondition.GT) goto B23;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w19, #2
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.WordingManager.Get);

    B23:
        // cmp w19, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w19, #3
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.WordingManager.Get);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.WordingManager.Get);
    }

    public static void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public static void NoticeCollectItem(string resourceType, int resourceId, int quantity)
    {
        // Generated implementations: 2, 160 bytes total.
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

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B94;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiMaterialPreview(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B140;
        Mysekai.HarvestUserDataManager.CanCollectMaterial(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B140;
        Mysekai.HarvestUserDataManager.IsNewGetMaterial(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B140;
        Mysekai.HarvestUserDataManager.GetMaterialCount(/* … */);
        if (w24 == 0) goto B13;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B140;
        Mysekai.HarvestUserDataManager.MarkEarnedMaterial(/* … */);

    B13:
        Mysekai.MysekaiResourceUtility.PlayDropItemSound(/* … */);
        // cmp w8, #3
        if (w8 != 0) goto B142;

    B141:
        UnresolvedCall();

    B142:
        Mysekai.MysekaiUtility.NoticeCollectItem(/* … */);

    B94:
        return;

    B15:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x0 == 0) goto B94;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B51;
        if (w0 != 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 != 0) goto B53;
        goto B94;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B94;
        // cmp w8, #2
        if (ArmCondition.NE) goto B88;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        AssetBundleNames.GetMysekaiFixturePlantPreviewImage(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B91;
        goto B140;

    B31:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 == 0) goto B94;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetMysekaiItemPreview(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        SoundManager.PlaySEOneShot(/* … */);
        if (w8 != 0) goto B142;
        goto B141;

    B39:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        if (x0 == 0) goto B94;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B104;
        if (w8 != 0) goto B165;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B140;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x8 != 0) goto B165;
        goto B140;

    B51:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B94;

    B53:
        if (w8 != 0) goto B143;
        UnresolvedCall();

    B143:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x8 != 0) goto B64;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B140;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();

    B145:
        UnresolvedCall();

    B64:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        UserDataManager.HasMysekaiBlueprint(/* … */);
        if (w0 == 0) goto B147;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMysekaiItem(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B140;
        if (x23 == 0) goto B140;
        goto B149;

    B147:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B140;

    B149:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B140;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B140;
        Mysekai.MysekaiGetResourceSubWindowDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x19 == 0) goto B140;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B94;
        if ((w8 & (1UL << 0)) == 0) goto B156;
        if (w8 == 0) goto B157;

    B82:
        if (x20 != 0) goto B177;
        goto B158;

    B88:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        AssetBundleNames.GetMysekaiFixtureThumbnail(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;

    B91:
        SoundManager.PlaySEOneShot(/* … */);
        if (w8 != 0) goto B142;
        goto B141;

    B95:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B102;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B94;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        AssetBundleNames.GetMysekaiMaterialPreview(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B91;
        goto B140;

    B156:
        UnresolvedCall();
        if (w8 != 0) goto B82;

    B157:
        UnresolvedCall();
        if (x20 != 0) goto B177;

    B158:
        if (w9 != 0) goto B160;
        UnresolvedCall();

    B160:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B87;
        goto B140;

    B102:
        if (w8 != 0) goto B142;
        goto B141;

    B104:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMusicSoundTrack(/* … */);
        if (x0 == 0) goto B94;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMusicSoundTrackCategory(/* … */);
        if (x0 == 0) goto B165;
        if (w9 != 0) goto B164;
        UnresolvedCall();

    B164:
        AssetBundleNames.GetMysekaiMusicRecordSoundtrackJacketName(/* … */);

    B165:
        if ((w8 & (1UL << 0)) != 0) goto B166;
        UnresolvedCall();

    B166:
        if (x8 != 0) goto B118;
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B140;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        UnresolvedCall();

    B118:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        UserDataManager.HasMysekaiMusicRecord(/* … */);
        if (w0 == 0) goto B169;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMysekaiItem(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B140;
        if (x23 == 0) goto B140;
        goto B171;

    B169:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B140;

    B171:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();

    B128:
        if (x0 == 0) goto B140;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B140;
        Mysekai.MysekaiGetResourceSubWindowDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();

    B132:
        if (x19 == 0) goto B140;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B94;
        if ((w8 & (1UL << 0)) == 0) goto B178;
        if (w8 == 0) goto B179;

    B176:
        if (x20 == 0) goto B137;

    B177:
        if (x19 == 0) goto B140;

    B87:
        TailCall(Sekai.ChainDialogPlayer.Play);

    B178:
        UnresolvedCall();
        if (w8 != 0) goto B176;

    B179:
        UnresolvedCall();
        if (x20 != 0) goto B177;

    B137:
        if (w9 != 0) goto B180;
        UnresolvedCall();

    B180:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B87;

    B140:
        UnresolvedCall();
    }

    private static void PlayDropItemSound(MasterMysekaiMaterial mysekaiMaterial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #6
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B11;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, #1
        if (ArmCondition.LT) goto B9;
        if (x0 == 0) goto B11;

    B8:
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B11:
        UnresolvedCall();
    }

    public static MysekaiPlayerStatusUpdateDialog ShowPlayerStatusUpdateDialog(MysekaiNormalMissionRewardType playerStatusType, string before, string after)
    {
        Mysekai.MysekaiResourceUtility.CreatePlayerStatusUpdateDialogViewData(/* … */);
        Mysekai.MysekaiResourceUtility.ShowPlayerStatusUpdateDialog(/* … */);
        return Result();
    }

    public static MysekaiPlayerStatusUpdateDialog ShowPlayerStatusUpdateDialog(MysekaiPlayerStatusUpdateDialog.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiPlayerStatusUpdateDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private static ChainDialogPlayer get__chainDialogPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set__chainDialogPlayer(ChainDialogPlayer value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}
