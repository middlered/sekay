// Sekai.LiveModelData
namespace Sekai;

class LiveModelData
{
    public LiveModelData(LiveCharacterModelData[] modelDatas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B11;

    B5:
        // cmp x25, x8
        if (ArmCondition.HS) goto B12;
        if (x26 == 0) goto B13;
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B9:
        // cmp x25, x8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        // cmp x25, x24
        if (ArmCondition.NE) goto B5;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        goto B28;

    B13:
        UnresolvedCall();
        goto B28;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        goto B28;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B11;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x24, x20
        if (ArmCondition.NE) goto B23;
        goto B11;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public LiveModelData(LiveDeckData deckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B44;
        if (x20 == 0) goto B44;
        if (x22 == 0) goto B44;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Min(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B19;

    B9:
        if (x8 == 0) goto B20;
        // cmp w26, w9
        if (ArmCondition.HS) goto B25;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x19 == 0) goto B24;
        if (x23 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        // cmp w26, w8
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();
        // cmp w20, w26
        if (ArmCondition.NE) goto B9;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B46;

    B21:
        UnresolvedCall();
        goto B46;

    B22:
        UnresolvedCall();
        goto B46;

    B23:
        UnresolvedCall();
        goto B46;

    B24:
        UnresolvedCall();
        goto B46;

    B25:
        UnresolvedCall();
        goto B46;

    B26:
        UnresolvedCall();
        goto B46;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        goto B46;
        goto B35;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B19;

    B41:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x22 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x19, x21
        if (ArmCondition.NE) goto B41;
        goto B19;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public LiveModelData(MultiLiveFormationData[] formations)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B33;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B7:
        // cmp w19, w8
        if (ArmCondition.HS) goto B17;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x22 == 0) goto B16;
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        // cmp w19, w8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.NE) goto B7;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        goto B35;

    B16:
        UnresolvedCall();
        goto B35;

    B17:
        UnresolvedCall();
        goto B35;

    B18:
        UnresolvedCall();
        goto B35;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        goto B35;
        goto B24;
        goto B23;
        goto B23;

    B23:

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B14;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x19, x21
        if (ArmCondition.NE) goto B30;
        goto B14;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    public LiveModelData(bool isOriginalMember)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public LiveModelData(int[] charaIds, UnitType[] unitTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Math.Min(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B8:
        // cmp x19, x8
        if (ArmCondition.HS) goto B24;
        // cmp x19, x8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        LiveCharacterModelData.SetCostumeParts(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        // cmp x19, x8
        if (ArmCondition.HS) goto B22;
        UnresolvedCall();
        // cmp x21, x19
        if (ArmCondition.NE) goto B8;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B40;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        goto B40;

    B22:
        UnresolvedCall();
        goto B40;

    B23:
        UnresolvedCall();
        goto B40;

    B24:
        UnresolvedCall();
        goto B40;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B19;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x22 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x19, x21
        if (ArmCondition.NE) goto B35;
        goto B19;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public HashSet<string> get_AssetBundleNameLists()
    {
        // Generated implementations: 2, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B11:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;

    B12:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B12;

    B17:
        UnresolvedCall();
    }

    public LiveCharacterModelData[] get_CutInMembers()
    {
        return Result();
    }

    public LiveCharacterModelData[] get_Members()
    {
        return Result();
    }

    public bool get_OriginalMember()
    {
        return Result();
    }

    public void set_CutInMembers(LiveCharacterModelData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Members(LiveCharacterModelData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_OriginalMember(bool value)
    {
        return;
    }

}
