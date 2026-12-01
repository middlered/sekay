// Sekai.StorySelectableUnitStory
namespace Sekai;

class StorySelectableUnitStory
{
    public StorySelectableUnitStory(MasterUnitStoryChapter masterUnitStoryChapter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<StorySelectableBase<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public override List<StorySelectCell.ViewData> CreateStoryList()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B11;
        if (x22 == 0) goto B12;

    B5:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B17;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B6;

    B15:
        UnresolvedCall();

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B111;
        goto B20;

    B19:
        if (x22 == 0) goto B112;

    B20:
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
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x22 == 0) goto B100;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B98;
        if (x0 == 0) goto B99;
        UserDataManager.GetUnitEpisodeStatus(/* … */);
        if (x0 == 0) goto B39;
        ReleaseConditionUtility.IsClear(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        _ = UserEpisodeStatus.Status;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B19;

    B39:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        // cmp w27, w8
        goto B19;

    B41:
        if (x22 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x0 != 0) goto B114;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B52;
        if (w23 != 0) goto B97;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if (x0 == 0) goto B101;
        goto B61;

    B60:
        if (x21 == 0) goto B101;

    B61:
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x21 == 0) goto B102;
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B103;
        if (x0 == 0) goto B104;
        UserDataManager.GetUnitEpisodeStatus(/* … */);
        if (x0 == 0) goto B60;
        // cmp w27, w8
        if (ArmCondition.LT) goto B60;
        UnresolvedCall();
        CallConstructor<StorySelectCell.ViewData>(/* … */);
        if (x8 == 0) goto B109;
        if (x22 == 0) goto B110;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B106;
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        AssetBundleNames.GetUnitStoryScenarioBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B107;
        UnresolvedCall();
        if (x8 == 0) goto B108;
        if (x19 == 0) goto B105;
        UnresolvedCall();
        goto B60;

    B88:
        if (x21 == 0) goto B96;

    B89:
        if (x9 == 0) goto B93;

    B91:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        goto B95;

    B94:

    B95:
        CallIndirect(x8);

    B96:
        if (x20 != 0) goto B115;

    B97:
        return Result();

    B98:
        UnresolvedCall();
        goto B113;

    B99:
        UnresolvedCall();
        goto B113;

    B100:
        UnresolvedCall();
        goto B113;

    B101:
        UnresolvedCall();
        goto B113;

    B102:
        UnresolvedCall();
        goto B113;

    B103:
        UnresolvedCall();
        goto B113;

    B104:
        UnresolvedCall();
        goto B113;

    B105:
        UnresolvedCall();
        goto B113;

    B106:
        UnresolvedCall();
        goto B113;

    B107:
        UnresolvedCall();
        goto B113;

    B108:
        UnresolvedCall();
        goto B113;

    B109:
        UnresolvedCall();
        goto B113;

    B110:
        UnresolvedCall();
        goto B113;

    B111:

    B112:
        UnresolvedCall();

    B113:

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B152;
        goto B147;
        goto B147;
        goto B147;
        goto B152;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B152;
        goto B152;
        goto B152;
        goto B152;
        goto B152;
        goto B152;
        goto B152;
        goto B147;

    B147:
        // cmp w1, #1
        if (ArmCondition.NE) goto B150;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B89;
        goto B96;

    B150:
        UnresolvedCall();
        goto B156;
        goto B152;

    B152:
        // cmp w1, #1
        if (ArmCondition.NE) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B42;
        goto B49;

    B155:
        UnresolvedCall();

    B156:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override List<StorySelectCell.ViewData> CreateStoryList(UnitEpisodeCategoryType episodeCategoryType)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B183;
        if (x1 == 0) goto B12;

    B182:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B17;

    B183:
        UnresolvedCall();
        if (x1 != 0) goto B182;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B6;

    B15:
        UnresolvedCall();

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B123;
        goto B20;

    B19:
        if (x23 == 0) goto B124;

    B20:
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
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x23 == 0) goto B109;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B107;
        if (x0 == 0) goto B106;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B108;
        _ = MasterUnitStoryEpisodeGroup.UnitEpisodeCategoryType;
        // cmp w0, w20
        if (ArmCondition.NE) goto B19;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B115;
        UserDataManager.GetUnitEpisodeStatus(/* … */);
        if (x0 == 0) goto B43;
        ReleaseConditionUtility.IsClear(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        _ = UserEpisodeStatus.Status;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B19;

    B43:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        // cmp w19, w8
        goto B19;

    B45:
        if (x23 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x0 != 0) goto B126;
        // cmp w24, #6
        if (ArmCondition.EQ) goto B56;
        if (w24 != 0) goto B105;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);
        if (x0 == 0) goto B110;
        goto B65;

    B64:
        if (x22 == 0) goto B110;

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B96;
        if (x22 == 0) goto B113;
        if (x9 == 0) goto B77;

    B75:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B75;

    B77:
        UnresolvedCall();
        goto B79;

    B78:

    B79:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B111;
        if (x0 == 0) goto B114;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B112;
        _ = MasterUnitStoryEpisodeGroup.UnitEpisodeCategoryType;
        // cmp w0, w20
        if (ArmCondition.NE) goto B64;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B64;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B116;
        UserDataManager.GetUnitEpisodeStatus(/* … */);
        if (x0 == 0) goto B64;
        // cmp w19, w8
        if (ArmCondition.LT) goto B64;
        UnresolvedCall();
        CallConstructor<StorySelectCell.ViewData>(/* … */);
        if (x8 == 0) goto B118;
        if (x23 == 0) goto B117;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B120;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        AssetBundleNames.GetUnitStoryScenarioBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B121;
        UnresolvedCall();
        if (x8 == 0) goto B119;
        if (x0 == 0) goto B122;
        UnresolvedCall();
        goto B64;

    B96:
        if (x21 == 0) goto B104;

    B97:
        if (x9 == 0) goto B101;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B99;

    B101:
        UnresolvedCall();
        goto B103;

    B102:

    B103:
        CallIndirect(x8);

    B104:
        if (x20 != 0) goto B127;

    B105:
        return Result();

    B106:
        UnresolvedCall();
        goto B125;

    B107:
        UnresolvedCall();
        goto B125;

    B108:
        UnresolvedCall();
        goto B125;

    B109:
        UnresolvedCall();
        goto B125;

    B110:
        UnresolvedCall();
        goto B125;

    B111:
        UnresolvedCall();
        goto B125;

    B112:
        UnresolvedCall();
        goto B125;

    B113:
        UnresolvedCall();
        goto B125;

    B114:
        UnresolvedCall();
        goto B125;

    B115:
        UnresolvedCall();
        goto B125;

    B116:
        UnresolvedCall();
        goto B125;

    B117:
        UnresolvedCall();
        goto B125;

    B118:
        UnresolvedCall();
        goto B125;

    B119:
        UnresolvedCall();
        goto B125;

    B120:
        UnresolvedCall();
        goto B125;

    B121:
        UnresolvedCall();
        goto B125;

    B122:
        UnresolvedCall();
        goto B125;

    B123:

    B124:
        UnresolvedCall();

    B125:

    B126:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B176;
        goto B171;
        goto B171;
        goto B171;
        goto B176;
        goto B171;
        goto B171;
        goto B171;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B171;
        goto B176;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B171;

    B171:
        // cmp w1, #1
        if (ArmCondition.NE) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B97;
        goto B104;

    B174:
        UnresolvedCall();
        goto B180;
        goto B176;

    B176:
        // cmp w1, #1
        if (ArmCondition.NE) goto B179;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B46;
        goto B53;

    B179:
        UnresolvedCall();

    B180:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        CallIndirect(x9);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetStoryTitleImageName(/* … */);
        if (x20 == 0) goto B3;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        CallIndirect(x9);
        AssetBundleNames.GetStoryBackgroundName(/* … */);
        if (x20 == 0) goto B3;
        TailCall(Sekai.AssetManager.Dispose);

    B3:
        UnresolvedCall();
    }

    public override string get_BackgroundImageBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId(/* … */);
        if (x20 == 0) goto B6;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public override Color get_ShadowColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B18;
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B18;
        goto B17;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B18;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public override ScreenLayerStorySelect.StorySelectType get_StorySelectType()
    {
        return Result();
    }

    public override string get_TitleImageBundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
