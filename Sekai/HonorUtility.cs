// Sekai.HonorUtility
namespace Sekai;

class HonorUtility
{
    static HonorUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public HonorUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static bool CanSelectHonorBackgroundAndWord(HonorUtility.HonorGroupData groupData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B9;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return Result();

    B10:
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        HonorUtility.FindMasterHonorBackgrounds(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B16;
        return Result();

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        HonorUtility.FindMasterHonorWords(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #0
        return Result();

    B20:
        UnresolvedCall();
    }

    public static UIPartsBondsHonorWordImage CreateBondsHonorWordImage(MasterBondsHonorWord master, int rarity, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.HonorUtility.Instantiate);
    }

    public static UIPartsHonorImage CreateHonorImage(MasterHonor master, int level, int missionProgress, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        HonorUtility.Instantiate(/* … */);
        if (x0 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.HS) goto B7;
        goto B11;

    B7:
        // cmp x9, x8

    B11:
        return Result();
    }

    public static UserProfileHonor FindEquippedProfileHonor(int honorGroupId)
    {
        // Generated implementations: 1, 204 bytes total.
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
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterHonorMap(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static MasterHonorBackground[] FindMasterHonorBackgrounds(int honorGroupId)
    {
        // Generated implementations: 2, 60 bytes total.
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
        if (x20 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = MasterDataManager.HonorBackgrounds;
        if (x0 == 0) goto B12;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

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
        return Result();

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

    public static MasterHonorWord[] FindMasterHonorWords(int honorGroupId)
    {
        // Generated implementations: 2, 60 bytes total.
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
        if (x20 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = MasterDataManager.HonorWords;
        if (x0 == 0) goto B12;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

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
        return Result();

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

    public static int GetBondsHonorLevel(int id, int level)
    {
        // Generated implementations: 2, 76 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x22 == 0) goto B79;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        _ = MasterDataManager.bondsHonors;
        if (x0 == 0) goto B79;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x22 == 0) goto B15;

    B8:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B79;

    B77:
        if (x9 == 0) goto B78;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B11;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B60;

    B21:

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
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x22 == 0) goto B56;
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
        if (x0 == 0) goto B55;
        _ = MasterBondsHonor.Rarity;
        if (x0 == 0) goto B57;
        _ = MasterBondsHonor.Rarity;
        // cmp w23, w0
        if (ArmCondition.GT) goto B43;
        _ = MasterBondsHonor.Rarity;
        if (x0 == 0) goto B58;
        _ = MasterBondsHonor.Rarity;
        // cmp w23, w0
        if (ArmCondition.EQ) goto B45;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B22;

    B42:
        UnresolvedCall();
        goto B59;

    B43:
        if (x19 != 0) goto B46;
        goto B53;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B77;

    B79:
        UnresolvedCall();

    B45:
        if (x19 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B80:
        CallIndirect(x9);
        if (x0 != 0) goto B21;

    B60:
        goto B42;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x21 != 0) goto B61;
        return Result();

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B61:
        UnresolvedCall();
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B46;
        goto B53;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetBondsHonorLevelStr(int id, int level)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        HonorUtility.GetBondsHonorLevel(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        HonorUtility.GetBondsHonorLevel(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return Result();
    }

    public static Nullable<int> GetFirstHonorMissionRequirement(MasterHonor masterHonor)
    {
        // Generated implementations: 2, 76 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UserDataManager.GetHonor(/* … */);
        if (x0 != 0) goto B25;
        if (x0 == 0) goto B20;
        MasterHonor.IsLiveMasterHonor(/* … */);
        if (w0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterHonorMissions(/* … */);
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B26;
        if (x1 != 0) goto B30;
        goto B27;

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B30;

    B27:
        if (w10 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public static string GetFrameSpriteName(HonorRarity rarity, HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w20, #1
        if (ArmCondition.GT) goto B15;
        if (w20 == 0) goto B6;
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        goto B8;

    B15:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w20, #3
        if (ArmCondition.NE) goto B9;
        goto B8;

    B6:
        goto B8;

    B7:

    B8:

    B9:
        // cmp w9, #2
        if (ArmCondition.HI) goto B11;
        TailCall(System.String.Format);

    B11:
        return Result();
    }

    public static int GetHonorLevel(int id, int level)
    {
        // Generated implementations: 2, 272 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x20 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        _ = MasterHonor.Rarity;
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B96;
        _ = MasterHonor.ExistsLevels;
        if (w0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        MasterDataManager.GetMasterHonorMap(/* … */);
        if (x0 == 0) goto B96;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B92;
        if (x1 == 0) goto B93;

    B89:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B96;

    B90:
        if (x9 == 0) goto B91;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B91:
        UnresolvedCall();
        goto B97;

    B17:
        goto B66;

    B92:
        UnresolvedCall();
        if (x1 != 0) goto B89;

    B93:
        if (w10 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B90;

    B96:
        UnresolvedCall();

    B28:

    B97:
        CallIndirect(x9);

    B30:
        if (x21 == 0) goto B67;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x21 == 0) goto B69;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B70;
        _ = MasterHonor.Rarity;
        if ((w9 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B98:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w24
        if (ArmCondition.GT) goto B55;
        if (ArmCondition.EQ) goto B57;
        _ = MasterHonor.ExistsLevels;
        if ((w0 & (1UL << 0)) == 0) goto B30;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        goto B30;

    B55:
        if (x19 != 0) goto B58;
        goto B65;

    B57:
        _ = MasterHonor.ExistsLevels;
        // cmp w0, #0
        if (x19 == 0) goto B65;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);

    B65:
        if (x21 != 0) goto B72;

    B66:
        return Result();

    B67:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B58;
        goto B65;

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetHonorLevelStr(int id, int level)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        HonorUtility.GetHonorLevel(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        HonorUtility.GetHonorLevel(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return Result();
    }

    public static int GetHonorMissionProgress(MasterHonor masterHonor)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UserDataManager.GetHonor(/* … */);
        if (x0 != 0) goto B13;
        if (x0 == 0) goto B21;
        MasterHonor.IsLiveMasterHonor(/* … */);
        if (w0 == 0) goto B13;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        HonorUtility.GetFirstHonorMissionRequirement(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        return Result();

    B17:
        return Result();

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();
    }

    public static MasterHonor GetMasterHonor(int honorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterHonor);

    B4:
        UnresolvedCall();
    }

    public static MasterHonorGroup GetMasterHonorGroup(int honorGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterHonorGroup);

    B4:
        UnresolvedCall();
    }

    public static float GetPositionFactorBondsValue(HonorSlot slotType)
    {
        // cmp w8, #2
        return Result();
    }

    public static float GetScaleFactorValue(UIPartsHonorImage.Size sizeType)
    {
        // cmp w0, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return Result();
    }

    public static float GetSceleFactorBondsValue(HonorSlot slotType)
    {
        // cmp w8, #2
        return Result();
    }

    public static Vector2 GetSlotSize(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w19, #1
        if (ArmCondition.NE) goto B13;
        goto B8;

    B13:
        // cmp w9, #2
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();
    }

    public static int GetTotalPowerBuff()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        UserDataManager.GetHonors(/* … */);
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B6;
        MasterHonor.GetBonus(/* … */);
        goto B6;

    B16:

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        goto B45;

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
        goto B45;

    B22:
        UnresolvedCall();
        goto B45;

    B23:
        UnresolvedCall();
        goto B45;

    B24:
        UnresolvedCall();
        goto B45;
        goto B36;
        goto B30;
        goto B30;
        goto B39;
        goto B30;

    B30:
        goto B39;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        goto B17;

    B38:
        UnresolvedCall();

    B39:
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogException(/* … */);
        goto B20;

    B44:
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetTotalPowerBuff(UserHonor[] userHonors)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B7;

    B5:
        if (w8 == 0) goto B21;

    B6:
        CP.LogUtility.LogError(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B23;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B12;
        MasterHonor.GetBonus(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;
        goto B23;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B21:
        UnresolvedCall();
        goto B6;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
        goto B39;

    B25:
        UnresolvedCall();
        goto B39;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogException(/* … */);
        goto B23;

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetUniqueLevelTextureName(HonorRarity rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #4
        return Result();
    }

    public static IUIPartsHonor Instantiate(MasterBondsHonor master, HonorViewType viewType, int level, int wordId, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x25 == 0) goto B5;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;
        UIPartsBondsHonorImage.Refresh(/* … */);
        goto B13;

    B5:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B18:
        UnresolvedCall();
    }

    public static IUIPartsHonor Instantiate(MasterHonor master, int level, int missionProgress, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true, HonorCustomize customize)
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

    B2:
        if (x21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B23;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        RankMatchUtility.GetMasterRankMatchTier(/* … */);
        if (x25 == 0) goto B23;
        RankLive.UIPartsRankLiveHonorImage.Refresh(/* … */);
        goto B18;

    B8:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B18;

    B16:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B23;
        UIPartsHonorImage.Refresh(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B23:
        UnresolvedCall();
    }

    public static IUIPartsHonor Instantiate(UserProfileHonor profileHonor, int missionProgress, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B20;
        _ = UserProfileHonor.Type;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #1
        if (ArmCondition.NE) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B17;
        HonorCustomize.FromProfileHonor(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        HonorUtility.Instantiate(/* … */);
        goto B28;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B17;
        _ = UserProfileHonor.BondsViewType;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        HonorUtility.Instantiate(/* … */);

    B28:
        return Result();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(Sekai.HonorUtility.InstantiateEmpty);

    B20:
        UnresolvedCall();
    }

    public static IUIPartsHonor Instantiate(UserProfileHonor userProfileHonor, UserHonorMission userHonorMission, Transform transform, HonorSlot slot, bool isTextIfEmpty = true, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B18;
        _ = UserProfileHonor.Type;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #1
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x23 == 0) goto B24;

    B24:
        HonorCustomize.FromProfileHonor(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        HonorUtility.Instantiate(/* … */);
        goto B28;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        _ = UserProfileHonor.BondsViewType;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        HonorUtility.Instantiate(/* … */);

    B28:
        return Result();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.HonorUtility.InstantiateEmpty);

    B18:
        UnresolvedCall();
    }

    public static UIPartsBondsHonorWordImage Instantiate(MasterBondsHonorWord master, int level, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UIPartsBondsHonorWordImage.Setup(/* … */);
        return Result();

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public static UIPartsBondsHonorWordImage Instantiate(MasterHonorBackground master, HonorSlot slot, Transform transform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UIPartsBondsHonorWordImage.Setup(/* … */);
        return Result();

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public static UIPartsBondsHonorWordImage Instantiate(MasterHonorWord master, int rarity, HonorSlot slot, Transform transform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UIPartsBondsHonorWordImage.Setup(/* … */);
        return Result();

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public static IUIPartsHonor InstantiateEmpty(bool isText, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UIPartsEmptyHonorImage.SetSlot(/* … */);
        UIPartsEmptyHonorImage.SetScale(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static IUIPartsHonor InstantiateEmpty(bool isText, string wordingKey, HonorSlot slot, Transform transform, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B10;

    B6:
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static UserHonorMission TryFindUserHonorMission(UserProfileHonor userProfileHonor, UserHonorMission[] userHonorMissions)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B9;
        _ = UserProfileHonor.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;

    B12:
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static int TryFindUserHonorMissionProgress(MasterHonor masterHonor, UserHonorMission[] userHonorMissions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static int TryFindUserHonorMissionProgress(UserProfileHonor userProfileHonor, UserHonorMission[] userHonorMissions)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        HonorUtility.TryFindUserHonorMission(/* … */);
        if (x0 == 0) goto B4;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        HonorUtility.TryFindUserHonorMission(/* … */);
        if (x0 != 0) goto B3;
        goto B4;
    }

    public static void UpdateRankView(ref CustomRawImage target, AssetBundleLoader loader, HonorSlot slot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B7;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B17;
        if (w21 != 0) goto B28;
        if (x0 == 0) goto B35;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        goto B28;

    B7:
        if (x20 == 0) goto B35;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B35;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        // fcmp s0, s2
        // fcmp s1, s0
        if (x0 == 0) goto B35;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B35;
        goto B27;

    B17:
        if (x20 == 0) goto B35;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B35;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        // fcmp s0, s2
        // fcmp s1, s0
        if (x0 == 0) goto B35;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B35;

    B27:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B28:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.gameObject;
        if (x8 == 0) goto B35;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x20 == 0) goto B35;
        TailCall(UnityEngine.GameObject.SetActive);

    B35:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
