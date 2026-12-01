// Sekai.ApiData.MasterMysekaiCharacterTalk
namespace Sekai.ApiData;

class MasterMysekaiCharacterTalk
{
    public MasterMysekaiCharacterTalk()
    {
        TailCall(System.Object..ctor);
    }

    private int[] CreateAppearanceCharacterUnitIds()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;

    B6:
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        if (w8 == 0) goto B10;
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B13;
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B13:
        if (w8 == 0) goto B16;
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B16:
        if (w8 == 0) goto B19;
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B19:
        if (w8 == 0) goto B22;
        if (x19 == 0) goto B24;
        UnresolvedCall();
        goto B23;

    B22:
        if (x19 == 0) goto B24;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B24:
        UnresolvedCall();
    }

    private bool DecideIsCommonSomeCharacterTalk()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ApiData.MasterMysekaiCharacterTalk.IsFixtureActionTalk;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B11;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B12;
        // cmp w8, #3
        if (ArmCondition.HI) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public bool ExistsCharacter(int character2DId)
    {
        if (x20 != 0) goto B2;
        ApiData.MasterMysekaiCharacterTalk.CreateAppearanceCharacterUnitIds(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        CharacterUtility.ConvertGameCharacterUnitToCharacter2D(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B8;
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public MasterMysekaiCharacterTalkTerm GetMasterMysekaiCharacterTalkTerm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTerm);

    B4:
        UnresolvedCall();
    }

    public MasterMysekaiCharacterTalkTweet GetMasterMysekaiCharacterTalkTweet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreAction(/* … */);
        if (x0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTweet);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public MasterMysekaiSiteGroup[] GetMasterMysekaiSiteGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMysekaiSiteGroup);

    B4:
        UnresolvedCall();
    }

    public IEnumerable<MasterMysekaiCharacterTalkConditionGroup> GetMysekaiCharacterTalkConditionGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMysekaiCharacterTalkConditionGroup);

    B4:
        UnresolvedCall();
    }

    public IEnumerable<MasterMysekaiCharacterTalkCondition> GetMysekaiCharacterTalkConditions()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;

    B3:
        MasterDataManager.GetMysekaiCharacterTalkConditionGroup(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B21;

    B9:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B61;
        if ((w8 & (1UL << 0)) == 0) goto B62;

    B14:
        if (w8 == 0) goto B63;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        CP.LogUtility.LogError(/* … */);
        goto B68;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B69;
        goto B26;

    B23:
        if (w8 == 0) goto B54;

    B24:
        CP.LogUtility.LogError(/* … */);

    B25:
        if (x20 == 0) goto B69;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x20 == 0) goto B71;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B70;
        if (x0 == 0) goto B72;
        MasterDataManager.GetMysekaiCharacterTalkCondition(/* … */);
        if (x1 == 0) goto B45;
        if (x19 == 0) goto B73;
        UnresolvedCall();
        goto B25;

    B45:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B54:
        UnresolvedCall();
        goto B24;

    B55:
        if (x21 == 0) goto B67;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B66;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B65:

    B66:
        CallIndirect(x8);

    B67:
        if (x20 != 0) goto B75;

    B68:
        return Result();

    B69:
        UnresolvedCall();
        goto B74;

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B56;
        goto B67;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterMysekaiGameCharacterUnitGroup GetMysekaiGameCharacterUnitGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMysekaiGameCharacterUnitGroup);

    B4:
        UnresolvedCall();
    }

    public MasterMysekaiFixture[] GetReactiveFixtureList()
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B18;
        if (w9 == 0) goto B24;
        if (x19 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x19 != 0) goto B28;

    B25:
        if (w10 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        return Result();

    B18:
        TailCall(Unresolved);
    }

    public void OnAfterDeserialize()
    {
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public int[] get_AppearanceCharacterUnitIds()
    {
        if (x21 == 0) goto B2;
        return Result();

    B2:
        ApiData.MasterMysekaiCharacterTalk.CreateAppearanceCharacterUnitIds(/* … */);
        UnresolvedCall();
        return Result();
    }

    public string get_CharacterNames()
    {
        // Generated implementations: 5, 340 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B40;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if (x20 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x20 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x20 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Aggregate<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B40:
        UnresolvedCall();
    }

    public bool get_IsCommonSomeCharacterTalk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        ApiData.MasterMysekaiCharacterTalk.DecideIsCommonSomeCharacterTalk(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B8:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;
    }

    public bool get_IsFixtureActionTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B9;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;

    B5:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w20, w0
        if (ArmCondition.LT) goto B5;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public string get_TargetFixtureName()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        if (x19 == 0) goto B13;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B13;
        return Result();

    B13:
        UnresolvedCall();
    }

}
