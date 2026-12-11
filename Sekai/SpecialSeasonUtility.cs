// Sekai.SpecialSeasonUtility
namespace Sekai;

class SpecialSeasonUtility
{
    static SpecialSeasonUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AprilFoolCache>(/* … */);
        TailCall(Unresolved);
    }

    public static bool ExistsSpecialSeasonArea(int areaId, SpecialSeasonAreaUseType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSpecialSeasonArea(/* … */);
        // cmp x0, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public static Nullable<int> GetAprilFoolVocalId(int musicId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B6:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterSpecialSeason GetCurrentSpecialSeason()
    {
        // Generated implementations: 1, 24 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterSpecialSeasons(/* … */);
        if (x0 == 0) goto B51;
        if (w8 == 0) goto B94;
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w8 == 0) goto B95;

    B90:
        if (x21 == 0) goto B15;

    B91:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;

    B68:
        if (x9 == 0) goto B92;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B10;

    B92:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B97;
        goto B52;

    B94:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w8 != 0) goto B90;

    B95:
        UnresolvedCall();
        if (x21 != 0) goto B91;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B68;

    B18:
        UnresolvedCall();

    B96:
        CallIndirect(x9);
        if (x0 == 0) goto B52;

    B97:
        goto B22;

    B21:
        if (x20 == 0) goto B52;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x20 == 0) goto B54;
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
        if (x0 == 0) goto B53;
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B102;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        // cmp x8, x19
        if (ArmCondition.GT) goto B21;
        goto B40;

    B102:
        // cmp x24, x19
        if (ArmCondition.GT) goto B21;
        // cmp x8, x19
        if (ArmCondition.LE) goto B21;

    B40:
        if (x21 != 0) goto B43;
        goto B50;

    B42:
        if (x21 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x19 != 0) goto B56;

    B51:
        return Result();

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B43;
        goto B50;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterMusicVocal GetCurrentSpecialSeasonMusicVocal(MasterMusicAll musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static MasterMusicVocal GetCurrentSpecialSeasonMusicVocal(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (w9 == 0) goto B9;
        TailCall(Sekai.SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal);

    B9:
        UnresolvedCall();
        TailCall(Sekai.SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal);

    B6:
        UnresolvedCall();
    }

    public static SpecialSeasonType GetCurrentSpecialSeasonType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B4;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B3;
        goto B4;
    }

    public static List<MasterSpecialSeason> GetCurrentSpecialSeasons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterSpecialSeasons(/* … */);
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B47;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B6:
        goto B9;

    B7:
        UnresolvedCall();

    B40:
        // cmp w24, w8
        if (ArmCondition.GE) goto B48;

    B9:
        if (x22 == 0) goto B16;
        if (w8 == 0) goto B44;
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B45;

    B42:
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        // cmp x8, x20
        if (ArmCondition.GT) goto B40;
        goto B14;

    B44:
        UnresolvedCall();
        System.Int64.Equals(/* … */);
        if (w0 != 0) goto B42;

    B45:
        // cmp x26, x20
        if (ArmCondition.GT) goto B40;
        // cmp x8, x20
        if (ArmCondition.LE) goto B40;

    B14:
        if (x21 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B7;

    B16:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B6;

    B18:

    B48:
        return Result();
    }

    public static MasterSpecialSeasonArea GetSpecialSeasonArea(int areaId, SpecialSeasonAreaUseType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MasterDataManager.GetMasterSpecialSeasonArea);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsAprilFool()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B4;

    B3:
        // cmp w8, #1

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B3;
        goto B4;
    }

    public static bool IsOpen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        // cmp x0, #0
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        // cmp x0, #0
        return Result();
    }

    public static bool IsReadAprilFoolMusic(int musicId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsSpecialSeason(SpecialSeasonType specialSeasonType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B4;

    B3:
        // cmp w8, w19

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B3;
        goto B4;
    }

    public static void SetAprilFoolVocalId(int musicId, int vocalId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static void SetAsReadAprilFoolMusic(int musicId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B6:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
