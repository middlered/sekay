// Sekai.Live2dViewerUtility
namespace Sekai;

class Live2dViewerUtility
{
    static Live2dViewerUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public Live2dViewerUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static List<Live2DViewData> GenerateLive2DViewData(int characterId, UnitType unitType, BondsUtility.SetupType setupType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        // cmp w21, #1
        if (ArmCondition.GT) goto B22;
        if (w21 == 0) goto B5;
        // cmp w21, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B15;
        TailCall(Sekai.Live2dViewerUtility.MasterLoginBonusLive2DToLive2DViewData);

    B22:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w21, #3
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B17;
        TailCall(Sekai.Live2dViewerUtility.MasterBondRankUpLive2DToLive2DViewData);

    B7:
        return Result();

    B5:
        if (w8 == 0) goto B14;
        TailCall(Sekai.Live2dViewerUtility.MasterSystemLive2DToLive2DViewData);

    B10:
        if (w8 == 0) goto B16;
        TailCall(Sekai.Live2dViewerUtility.MasterBondLive2DToLive2DViewData);

    B15:
        UnresolvedCall();
        TailCall(Sekai.Live2dViewerUtility.MasterLoginBonusLive2DToLive2DViewData);

    B17:
        UnresolvedCall();
        TailCall(Sekai.Live2dViewerUtility.MasterBondRankUpLive2DToLive2DViewData);

    B14:
        UnresolvedCall();
        TailCall(Sekai.Live2dViewerUtility.MasterSystemLive2DToLive2DViewData);

    B16:
        UnresolvedCall();
        TailCall(Sekai.Live2dViewerUtility.MasterBondLive2DToLive2DViewData);
    }

    public static float GetViewPosition(MenuScreenType screenType, int index = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0xc9
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #0xa2
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #0x38
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        return Result();

    B8:
        if (w19 == 0) goto B18;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();

    B12:
        if (w19 == 0) goto B21;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        if (w8 == 0) goto B24;
        return Result();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        return Result();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        return Result();

    B24:
        UnresolvedCall();
        return Result();
    }

    public static bool IsUsedScreenType(MenuScreenType screenType)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Live2dViewerUtility.<>c__DisplayClass9_0>(/* … */);
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    private static List<Live2DViewData> MasterBondLive2DToLive2DViewData(int characterId, UnitType unitType)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterBondLive2D(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B6:
        if (w8 == 0) goto B24;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        goto B28;

    B12:
        if (x22 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B26;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B30;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<Live2DViewData> MasterBondRankUpLive2DToLive2DViewData(int characterId, UnitType unitType)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterBondRankUpLive2D(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B6:
        if (w8 == 0) goto B24;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        goto B28;

    B12:
        if (x22 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B26;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B30;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<Live2DViewData> MasterLoginBonusLive2DToLive2DViewData(int characterId, UnitType unitType)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetLoginBonusSystemLive2Ds(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B6:
        if (w8 == 0) goto B24;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        goto B28;

    B12:
        if (x22 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B26;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B30;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<Live2DViewData> MasterSystemLive2DToLive2DViewData(int characterId, UnitType unitType)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterSystemLive2D(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        goto B66;

    B12:
        if (w8 == 0) goto B19;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B20;
        goto B54;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B19:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B54;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x20 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B35;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B43;
        // cmp w8, w9
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        if (x19 == 0) goto B38;
        UnresolvedCall();
        goto B25;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B74;

    B39:

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B44;

    B43:
        UnresolvedCall();
        goto B74;

    B44:
        UnresolvedCall();
        goto B74;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B75;

    B54:
        if (x20 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B64;

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B89:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();
        goto B57;

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B68;

    B65:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B66:
        return Result();

    B67:
        UnresolvedCall();

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B87;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B66;
        UnresolvedCall();

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
    }

}
