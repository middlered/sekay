// Sekai.PlayListWorldCell.Data
namespace Sekai;

class PlayListWorldCell.Data
{
    public Data(int index, MasterAreaPlaylist masterPlayList, MasterAreaModel masterAreaModel, UserArea userArea, MasterReleaseCondition masterReleaseConditionData, AreaTimeType areaTimeType)
    {
        // Generated implementations: 3, 220 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B70;
        _ = MasterAreaModel.ShouldShowLimitedView;
        if (w0 == 0) goto B25;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B76;
        _ = MasterAreaModel.EndAt;
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x23 == 0) goto B70;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B14:
        if (w8 == 0) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B71;
        goto B49;

    B25:
        goto B86;

    B76:
        _ = MasterAreaModel.StartAt;
        if (w9 != 0) goto B78;
        UnresolvedCall();

    B78:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = MasterAreaModel.EndAt;
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x23 == 0) goto B70;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B35:
        if (w8 == 0) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B38:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B41:
        // cmp w8, #2
        if (ArmCondition.LS) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B44:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B71;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B72;

    B47:
        // cmp w8, #4
        if (ArmCondition.LS) goto B71;

    B49:
        UnresolvedCall();
        System.String.Format(/* … */);

    B86:
        UnresolvedCall();
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        AreaUtility.GetAssetBundleName(/* … */);
        UnresolvedCall();
        _ = MasterAreaModel.Id;
        System.Int32.ToString(/* … */);
        _ = MasterAreaModel.IsAreaEvolved;
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x9 == 0) goto B55;
        if (x9 == 0) goto B55;
        goto B90;

    B55:

    B90:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B93;
        if (w23 == 0) goto B94;
        System.String.Format(/* … */);
        UnresolvedCall();
        goto B95;

    B93:
        // cmp w23, #0
        goto B95;

    B94:
        System.String.Format(/* … */);
        UnresolvedCall();

    B95:
        System.String.Format(/* … */);
        UnresolvedCall();
        _ = MasterAreaModel.IsLimitedArea;
        PlayListWorldCell.Data.SetupBalloonData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B100;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B101;
        if (x1 != 0) goto B105;
        goto B102;

    B100:
        goto B69;

    B101:
        UnresolvedCall();
        if (x1 != 0) goto B105;

    B102:
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B105:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        if (x1 != 0) goto B106;
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B106:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B69:
        UnresolvedCall();
        return Result();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsExistNewTalk()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    private void SetupBalloonData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B47;
        _ = MasterAreaModel.IsOutOfRing;
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x8 == 0) goto B47;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B10;

    B8:
        if (x8 == 0) goto B47;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B10:
        if (x0 == 0) goto B47;
        _ = MasterAreaModel.HasSubArea;
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B47;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        _ = MasterAreaModel.Id;
        if (x21 == 0) goto B47;
        AreaController.GetUserArea(/* … */);
        if (x0 == 0) goto B21;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;

    B21:
        if (x20 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B47;

    B23:
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B26;

    B48:
        UnresolvedCall();

    B25:
        // cmp w24, w8
        if (ArmCondition.GE) goto B39;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B35:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (w8 == 0) goto B54;
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B25;
        goto B49;

    B54:
        UnresolvedCall();
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B25;

    B49:
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x22 != 0) goto B48;
        goto B47;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B47;
        // cmp w9, w8
        // cmp w9, #0

    B44:
        return;

    B45:
        if (x20 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 != 0) goto B23;

    B47:
        UnresolvedCall();
    }

    public void SwitchBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp w8, #2
        if (ArmCondition.LT) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    public PlayListWorldCell.BalloonData get_CurrentBalloonData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w1, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_EnableSwitchBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_ExistsEffectImageFile()
    {
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        return Result();
    }

    public bool get_HasBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public bool get_IsAreaReleased()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B5;
        if (x9 == 0) goto B5;
        TailCall(System.String.op_Equality);

    B5:
        TailCall(System.String.op_Equality);
    }

    public bool get_IsCenterOfRing()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterAreaModel.get_IsCenterOfRing);

    B5:
        UnresolvedCall();
    }

    public bool get_IsCollaborationRealityWorld()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterAreaModel.get_IsCollaborationRealityWorld);

    B5:
        UnresolvedCall();
    }

    public bool get_IsOnRing()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterAreaModel.get_IsOnRing);

    B5:
        UnresolvedCall();
    }

    public bool get_IsOutOfRing()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterAreaModel.get_IsOutOfRing);

    B5:
        UnresolvedCall();
    }

    public List<MasterShop> get_MasterShopList()
    {
        return Result();
    }

}
