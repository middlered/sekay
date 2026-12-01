// Sekai.Mysekai.MysekaiBGMSelectUtility
namespace Sekai.Mysekai;

class MysekaiBGMSelectUtility
{
    private static CategoryTabType ConvertCategoryTabType(MysekaiBGMSelectTabType tabType)
    {
        // cmp w8, #7
        if (ArmCondition.HS) goto B2;
        return Result();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiMusicPlayFixtureSettingList ConvertMusicPlaySettingsToFixtureSettingList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiBGMSelectUtility.GetMusicPlayFixtureSettings(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        if (x19 == 0) goto B9;

    B6:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return Result();

    B9:

    B10:
        UnresolvedCall();
    }

    public static MysekaiBGMPlayerViewDataModel CreateBGMPlayerViewDataModel(MysekaiMusicRecordModel musicRecordModel, bool isSettingMusic, Action onSwitchPlayStatus, Action onChangeVocal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MusicInfoContent.ViewData>(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B9;
        _ = MasterMusicModel.MusicCollaborationId;
        goto B11;

    B6:

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBGMPlayerViewDataModel>(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private static MysekaiBGMSelectChangeVocalListCellData CreateBGMSelectChangeVocalListCellData(UserMusic userMusic, MasterMusicVocalModel vocalModel, int selectedVocalId, Action<int> onSelected)
    {
        // Generated implementations: 2, 140 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        if (x0 == 0) goto B13;
        _ = MasterMusicVocalModel.Caption;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicUtility.GetVocalOrHyphenText(/* … */);
        if (x0 == 0) goto B13;
        _ = MasterMusicVocalModel.Id;
        if (x0 == 0) goto B13;
        _ = MasterMusicVocalModel.ReleaseConditionId;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp w25, w19
        CallConstructor<Mysekai.MysekaiBGMSelectChangeVocalListCellData>(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public static MysekaiBGMSelectChangeVocalListCellData[] CreateBGMSelectChangeVocalListCellDataList(int musicId, int selectedVocalId, Action<int> onSelected)
    {
        // Generated implementations: 3, 124 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B82;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B12;

    B9:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x24 != 0) goto B13;
        goto B134;

    B11:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B9;

    B12:
        if (x24 == 0) goto B134;

    B13:
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B124;
        if (x1 == 0) goto B125;

    B123:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B127;
        goto B134;

    B124:
        UnresolvedCall();
        if (x1 != 0) goto B123;

    B125:
        if (w9 != 0) goto B126;
        UnresolvedCall();

    B126:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B134;

    B127:
        if (x9 == 0) goto B128;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B130;
        if (ArmCondition.NE) goto B23;

    B128:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B28;
        goto B83;

    B130:
        CallIndirect(x9);
        if (x0 == 0) goto B83;

    B28:
        goto B30;

    B29:
        if (x24 == 0) goto B83;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B85;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x25 == 0) goto B87;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x0 == 0) goto B84;
        // cmp w8, #6
        if (ArmCondition.NE) goto B51;
        if (x26 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B91;

    B51:
        _ = MasterMusicVocalModel.SpecialSeasonId;
        // cmp w0, #1
        if (ArmCondition.LT) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B131;
        UnresolvedCall();

    B131:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (x0 == 0) goto B90;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        if ((w9 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B59:
        Mysekai.MysekaiBGMSelectUtility.CreateBGMSelectChangeVocalListCellData(/* … */);
        if (x19 == 0) goto B88;
        UnresolvedCall();
        goto B29;

    B132:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        // cmp w26, w25
        if (ArmCondition.NE) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        Mysekai.MysekaiBGMSelectUtility.CreateBGMSelectChangeVocalListCellData(/* … */);
        if (x19 == 0) goto B92;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B29;

    B69:
        if (x21 == 0) goto B77;

    B70:
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x8);

    B77:
        if (x20 != 0) goto B94;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B80;
        if (w22 != 0) goto B82;

    B80:
        if (x19 == 0) goto B134;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B82:
        return Result();

    B83:
        UnresolvedCall();
        goto B93;

    B84:
        UnresolvedCall();
        goto B93;

    B85:
        UnresolvedCall();
        goto B93;

    B86:
        UnresolvedCall();
        goto B93;

    B87:
        UnresolvedCall();
        goto B93;

    B134:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B93;

    B90:
        UnresolvedCall();
        goto B93;

    B91:
        UnresolvedCall();
        goto B93;

    B92:
        UnresolvedCall();

    B93:

    B94:
        UnresolvedCall();
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;

    B117:
        // cmp w1, #1
        if (ArmCondition.NE) goto B147;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B70;
        goto B77;

    B147:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MysekaiBGMSelectTabListCellData CreateBGMSelectTabListCellData(MysekaiBGMSelectTabType tabType, MysekaiBGMSelectTabType selectedTabType, Action<MysekaiBGMSelectTabType> onSelected)
    {
        // Generated implementations: 1, 60 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        // cmp w22, #3
        if (ArmCondition.LE) goto B42;
        // cmp w22, #5
        if (ArmCondition.LE) goto B50;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B20;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B26;
        // cmp w22, #8
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B52;

    B42:
        // cmp w22, #1
        if (ArmCondition.GT) goto B45;
        if (w22 == 0) goto B14;
        // cmp w22, #1
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B52;

    B45:
        // cmp w22, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w22, #3
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        goto B53;

    B50:
        // cmp w22, #4
        if (ArmCondition.EQ) goto B23;
        // cmp w22, #5
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B53;

    B14:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:

    B52:
        WordingManager.Get(/* … */);
        goto B35;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B53;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B53;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B53;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B53:
        UnitUtility.GetImageRuleName(/* … */);
        System.String.Concat(/* … */);

    B35:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp w27, w19
        CallConstructor<Mysekai.MysekaiBGMSelectTabListCellData>(/* … */);
        return Result();

    B30:
        goto B35;

    B32:
        UnresolvedCall();
    }

    public static MysekaiBGMSelectTabListCellData[] CreateBGMSelectTabListCellDataList(MysekaiBGMSelectTabType selectedTabType, Action<MysekaiBGMSelectTabType> onSelected)
    {
        // Generated implementations: 1, 20 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Enum.GetValues(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x0 != 0) goto B11;
        UnresolvedCall();

    B10:

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    private static MysekaiBGMSelectGridCellDataGroup CreateGridCellData(IEnumerable<MysekaiMusicRecordModel> musicRecordModelList, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, Action<int> onSelected)
    {
        // Generated implementations: 1, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBGMSelectGridCellDataGroup>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static List<MysekaiBGMSelectGridCellDataGroup> CreateGridCellDataList(IEnumerable<MysekaiMusicRecordModel> filteredMusicRecordModelList, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, int gridSize, Action<int> onSelected)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.Chunk<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B56;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B5;

    B56:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B39;

    B58:
        CallIndirect(x9);
        if (x0 == 0) goto B39;

    B10:
        goto B12;

    B11:
        if (x23 == 0) goto B39;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x23 == 0) goto B40;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        Mysekai.MysekaiBGMSelectUtility.CreateGridCellData(/* … */);
        if (x1 == 0) goto B11;
        if (x19 == 0) goto B41;
        UnresolvedCall();
        goto B11;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B44;
        return Result();

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MysekaiBGMSelectListCellCommonData CreateListCellCommonData(MysekaiMusicRecordModel musicRecordModel, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, bool shouldShowJacket, Action<int> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B5;
        if (x23 == 0) goto B5;
        UnresolvedCall();
        // cmp w24, w28
        CallConstructor<Mysekai.MysekaiBGMSelectListCellCommonData>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private static MysekaiBGMSelectListCellData CreateListCellData(MysekaiMusicRecordModel musicRecordModel, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, Action<int> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        if (x22 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B6:
        UnresolvedCall();

    B10:
        // cmp w24, w25
        UnresolvedCall();
        // cmp w23, w28
        CallConstructor<Mysekai.MysekaiBGMSelectListCellCommonData>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBGMSelectListCellData>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static List<MysekaiBGMSelectListCellData> CreateListCellDataList(IEnumerable<MysekaiMusicRecordModel> filteredMusicRecordModelList, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, Action<int> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B43;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B39;
        goto B12;

    B11:
        if (x23 == 0) goto B39;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x23 == 0) goto B40;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        Mysekai.MysekaiBGMSelectUtility.CreateListCellData(/* … */);
        if (x1 == 0) goto B11;
        if (x19 == 0) goto B41;
        UnresolvedCall();
        goto B11;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B44;
        return Result();

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<MysekaiMusicRecordModel> CreateMusicRecordModelList(MysekaiBGMSelectSortFilterDataModel sortFilterDataModel)
    {
        // Generated implementations: 6, 144 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        _ = MasterDataManager.MasterMysekaiMusicRecords;
        if (x0 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B8;

    B6:
        CP.LogUtility.LogException(/* … */);

    B7:
        // cmp x26, x8
        if (ArmCondition.GE) goto B27;

    B8:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x24 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B76;
        _ = Mysekai.MysekaiBGMSelectSortFilterDataModel.IsSettingFreeWord;
        if (w0 == 0) goto B14;
        Mysekai.MysekaiMusicRecordModel.ContainsWord(/* … */);
        if (w0 == 0) goto B7;

    B14:
        if (w1 == 0) goto B19;
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B19;

    B18:
        Mysekai.MysekaiBGMSelectUtility.IsValidMusicRecordModel(/* … */);
        if (w0 == 0) goto B7;

    B19:
        if (x19 == 0) goto B76;
        UnresolvedCall();
        goto B7;

    B21:
        UnresolvedCall();
        goto B78;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B27:
        if (x20 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B33;
        if (w8 != 0) goto B36;
        if (w8 == 0) goto B37;
        if (x20 != 0) goto B41;
        goto B38;

    B33:
        if (w8 == 0) goto B56;
        if (x20 != 0) goto B60;
        goto B57;

    B36:
        return Result();

    B37:
        UnresolvedCall();
        if (x20 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B83;
        if (x19 != 0) goto B48;
        goto B84;

    B83:
        UnresolvedCall();
        if (x19 != 0) goto B48;

    B84:
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B87;
        if (x19 != 0) goto B90;
        goto B88;

    B87:
        UnresolvedCall();
        if (x19 != 0) goto B90;

    B88:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        goto B92;

    B56:
        UnresolvedCall();
        if (x20 != 0) goto B60;

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B63;
        if (x20 != 0) goto B67;
        goto B64;

    B63:
        UnresolvedCall();
        if (x20 != 0) goto B67;

    B64:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B70;
        if (x20 != 0) goto B91;
        goto B71;

    B70:
        UnresolvedCall();
        if (x20 != 0) goto B91;

    B71:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B91:

    B92:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();

    B78:
        goto B79;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask ExecuteMysekaiMusicPlayEjectApiIfNeeded(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId)
    {
        // Async MoveNext: 1448 bytes, 86 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.Service.MysekaiMusicPlayEjectService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiMusicPlayEjectService.Execute x1
        // Async call: Sekai.UserDataManager.GetMusicPlayFixtureSetting x1
        // Generated implementations: 2, 1460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ExecuteMysekaiMusicPlaySetApiIfNeeded(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId, MysekaiMusicRecordModel musicRecordModel)
    {
        // Async MoveNext: 2372 bytes, 139 blocks, 59 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiMusicRecordModel.get_IsSoundTrack x1
        // Async call: Sekai.Mysekai.Service.MysekaiMusicPlaySetService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiMusicPlaySetService.Execute x1
        // Async call: Sekai.UserDataManager.GetMusicPlayFixtureSetting x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x2
        // Generated implementations: 2, 2384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static ValueTuple<MysekaiMusicRecordModel, bool> GetDefaultSelectedData(int mysekaiSiteId, IEnumerable<MysekaiMusicRecordModel> musicRecordModelList)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.GetMusicPlayFixtureSetting(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B9;
        goto B10;

    B9:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B10:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UserDataManager.GetMusicPlayFixtureSetting);

    B4:
        UnresolvedCall();
    }

    private static UserMysekaiMusicPlayFixtureSetting[] GetMusicPlayFixtureSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        // cmp w8, #8
        if (ArmCondition.NE) goto B5;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B9;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;

    B7:

    B8:
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = Mysekai.MysekaiMultiplayController.UserMysekaiMusicPlayFixtureSettings;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 != 0) goto B8;

    B12:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        goto B7;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B22:
        UnresolvedCall();
    }

    private static bool IsValidMusicRecordModel(MysekaiMusicRecordModel musicRecordModel, MysekaiBGMSelectTabType tabType)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        Mysekai.MysekaiBGMSelectUtility.ConvertCategoryTabType(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetMusicTagByCategoryType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMusicTags(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogException(/* … */);
        goto B5;

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void MoveScreenLayerMysekaiBGMSelect(int mysekaiSiteId, FixtureController musicPlayFixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 == 0) goto B14;
        Mysekai.MysekaiFixtureUtility.IsMusicPlay(/* … */);
        if (w0 == 0) goto B10;

    B5:
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiBGMSelectBootData>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B14:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsMusicPlay(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
