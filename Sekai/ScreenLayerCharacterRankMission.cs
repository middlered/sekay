// Sekai.ScreenLayerCharacterRankMission
namespace Sekai;

class ScreenLayerCharacterRankMission
{
    public ScreenLayerCharacterRankMission()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private ValueTuple<int, int>[] CollectReceivableItemCount(int characterId, HashSet<CharacterMissionType> missionTypes)
    {
        // Generated implementations: 3, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B109;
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

    B109:
        UnresolvedCall();
        CallConstructor<ScreenLayerCharacterRankMission.<>c__DisplayClass36_0>(/* … */);
        if (x21 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        UserDataManager.GetCharacterMissionStatusAllEnumerable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B67;
        if (x9 == 0) goto B101;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B103;
        if (ArmCondition.NE) goto B7;

    B101:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B59;

    B103:
        CallIndirect(x9);
        if (x0 == 0) goto B59;

    B12:
        goto B14;

    B13:
        if (x21 == 0) goto B59;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        UnresolvedCall();
        CallConstructor<ScreenLayerCharacterRankMission.<>c__DisplayClass36_1>(/* … */);
        if (x22 == 0) goto B62;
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
        if (x21 == 0) goto B61;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B60;
        MasterDataManager.GetCharacterMissionV2(/* … */);
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B64;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        if (x8 == 0) goto B65;
        CharacterArchiveMissionUtility.GetNearestParameterGroupIfExMission(/* … */);
        if (x0 == 0) goto B13;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B69;
        UnresolvedCall();
        goto B13;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B105;
        if (x0 == 0) goto B66;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B70;
        UnresolvedCall();
        goto B13;

    B45:
        if (x20 == 0) goto B53;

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
        if (x0 != 0) goto B72;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B56;
        if (w21 != 0) goto B58;

    B56:
        if (x19 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B58:
        return Result();

    B59:
        UnresolvedCall();
        goto B71;

    B60:
        UnresolvedCall();
        goto B71;

    B61:
        UnresolvedCall();
        goto B71;

    B62:
        UnresolvedCall();
        goto B71;

    B63:
        UnresolvedCall();
        goto B71;

    B64:
        UnresolvedCall();
        goto B71;

    B65:
        UnresolvedCall();
        goto B71;

    B66:
        UnresolvedCall();
        goto B71;

    B105:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;

    B106:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B46;
        goto B53;

    B108:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CharacterMissionCell.ViewData CreateAchieveCellData()
    {
        // Generated implementations: 2, 16 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<CharacterMissionCell.ViewData>(/* … */);
        CharacterArchiveMissionUtility.GetCharacterMissionsEnumerable(/* … */);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B92;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B92:
        UnresolvedCall();
        goto B93;

    B8:

    B93:
        CallIndirect(x9);

    B10:
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B62;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        ScreenLayerCharacterRankMission.CollectReceivableItemCount(/* … */);
        if (x19 == 0) goto B63;
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B39;
        if (x21 != 0) goto B43;
        goto B40;

    B39:
        UnresolvedCall();
        if (x21 != 0) goto B43;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B64;
        goto B10;

    B45:
        if (x21 == 0) goto B53;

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
        if (x20 != 0) goto B67;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B56;
        if (w22 != 0) goto B58;

    B56:
        if (x19 == 0) goto B66;

    B58:
        return Result();

    B59:
        UnresolvedCall();
        goto B65;

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B53;

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CharacterMissionCell.ViewData CreateCellData(MasterCharacterMissionV2 master)
    {
        // Generated implementations: 3, 40 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<CharacterMissionCell.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        if (x22 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        ScreenLayerCharacterRankMission.CollectReceivableItemCount(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x19 == 0) goto B35;
        if (w8 == 0) goto B9;
        if (x23 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x23 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x23 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x23 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B35;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        if (w8 == 0) goto B31;
        if (x23 == 0) goto B32;

    B25:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;

    B125:
        if (x9 == 0) goto B126;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B128;
        if (ArmCondition.NE) goto B28;

    B126:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B38;
        goto B82;

    B31:
        UnresolvedCall();
        if (x23 != 0) goto B25;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B125;

    B35:
        UnresolvedCall();

    B128:
        CallIndirect(x9);
        if (x0 == 0) goto B82;

    B38:
        goto B40;

    B39:
        if (x23 == 0) goto B82;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x23 == 0) goto B83;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B84;
        if (x0 == 0) goto B85;
        UserDataManager.GetCharacterMissionStatus(/* … */);
        if (x0 == 0) goto B66;
        if (x22 == 0) goto B86;
        // cmp w25, w8
        if (ArmCondition.NE) goto B60;
        _ = UserCharacterMissionV2Status.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B66;

    B60:
        _ = UserCharacterMissionV2Status.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B39;
        _ = UserCharacterMissionV2Status.MissionStatus;
        if (w0 == 0) goto B63;
        _ = UserCharacterMissionV2Status.MissionStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B39;

    B63:
        if (x19 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        UserDataManager.GetCharacterMission(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        goto B70;

    B66:
        if (x19 == 0) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B89;
        UserDataManager.GetCharacterMission(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B90;
        // cmp w25, w8
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B70:
        if (x21 != 0) goto B73;
        goto B80;

    B72:
        if (x21 == 0) goto B80;

    B73:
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

    B80:
        if (x20 != 0) goto B87;
        return Result();

    B82:
        UnresolvedCall();
        goto B93;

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

    B88:
        UnresolvedCall();
        goto B93;

    B89:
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
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;

    B120:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B73;
        goto B80;

    B124:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CharacterMissionCell.ViewData CreateCellViewData(CharacterMissionType characterMissionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #9
        if (ArmCondition.LE) goto B6;
        // cmp w20, #0x12
        if (ArmCondition.GT) goto B37;
        // cmp w20, #0xd
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #0x12
        if (ArmCondition.NE) goto B18;
        TailCall(Sekai.ScreenLayerCharacterRankMission.CreateAchieveCellData);

    B6:
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.EQ) goto B18;

    B8:
        CharacterArchiveMissionUtility.GetCharacterMission(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenLayerCharacterRankMission.CreateCellData);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B12:
        if (w8 == 0) goto B28;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B37:
        // cmp w20, #0x16
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #0x13
        if (ArmCondition.EQ) goto B8;

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B20:
        if (w8 == 0) goto B32;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        ScreenLayerCharacterRankMission.CreateAchieveCellData(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;
    }

    private UniTask CreateViewDataList(bool isAsync = true)
    {
        // Async MoveNext: 1160 bytes, 69 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CharacterMissionCell.Setup x1
        // Async call: Sekai.ScreenLayerCharacterRankMission.CreateCellViewData x1
        // Async call: Sekai.ScreenLayerCharacterRankMission.UpdateReceiveAllButton x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 2, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteApi(Nullable<CharacterMissionType> missionType)
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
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

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        CallConstructor<PutUserCharacterMissionReceiveAPI>(/* … */);
        goto B24;

    B23:
        UnresolvedCall();
        CallConstructor<PutUserCharacterMissionReceiveAPI>(/* … */);

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetCharacterMissionStatusAllEnumerable(/* … */);
        if (w8 == 0) goto B13;
        if (x22 != 0) goto B25;
        goto B14;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B19;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B3:
        return;

    B19:
        UnresolvedCall();
    }

    private ScreenLayerCharacterArchive.PageType GetCharacterArchivePageType(CharacterMissionType missionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0x13
        if (ArmCondition.HS) goto B4;
        if ((w9 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    private void InitCharacterInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsCharacterRankBadge.Setup(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetCharacterRankRate(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CharacterRankExpLayout.Setup(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void InitList(bool isAsync)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp x8, x9
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();

    B18:
        ScreenLayer.ScreenBootDone(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<ScreenLayerCharacterRankMission.<SetupLive2DAsync>d__46>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void OnClickCell(CharacterMissionCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CharacterArchive.ScreenLayerCharacterArchive.BootData>(/* … */);
        if (x20 == 0) goto B13;
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w9, #0
        if (ArmCondition.GT) goto B7;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;

    B7:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        ScreenLayerCharacterRankMission.ExecuteApi(/* … */);
        return;

    B8:
        ScreenLayerCharacterRankMission.GetCharacterArchivePageType(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B13:
        UnresolvedCall();
    }

    private void OnClickProfile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        UnresolvedCall();
    }

    private void OnClickReceiveAll()
    {
        TailCall(Sekai.ScreenLayerCharacterRankMission.ExecuteApi);
    }

    public void OnClickRewardButton()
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
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CommonPhaseRewardDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnExecutedMissionReceiveAPICallBackResponce(APICore<EmptyRequest, UserCharacterMissionV2Response> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        ScreenLayerCharacterRankMission.UpdateCachedCharacterData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.DisableTapScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B31;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B11;

    B31:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B33;
        goto B27;

    B32:
        CallIndirect(x9);
        if (x0 == 0) goto B27;

    B33:
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B35;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B35:
        UnresolvedCall();
        goto B36;

    B25:

    B36:
        TailJumpIndirect(x3);

    B27:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B2:
        Extensions.Mixin.CharacterRankExtentions.LoadReadHistory(/* … */);
        TailCall(Sekai.Extensions.Mixin.CharacterRankExtentions.AlreadyReadHistory);
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B31;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B11;

    B31:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B27;

    B32:
        CallIndirect(x9);
        if (x0 == 0) goto B27;

    B16:
        _ = UnityEngine.Component.gameObject;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B35;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B35:
        UnresolvedCall();
        goto B36;

    B25:

    B36:
        TailJumpIndirect(x3);

    B27:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerCharacterRankMission.UpdateCachedCharacterData(/* … */);
        ScreenLayerCharacterRankMission.InitCharacterInfo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B17;
        _ = MasterGameCharacter.FullName;
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        ScreenLayerCharacterRankMission.SetupUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetCharacterNameAlphabetAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        AssetManager.LoadAssetBundleAsync(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private UniTask ReceivedProcess()
    {
        // Async MoveNext: 2828 bytes, 194 blocks, 81 conditional branches.
        // Async call: CP.SystemUtility.WaitForSeconds x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CharacterRankExpRewardDialog.ShowCharacterRankExpRewardDialog x1
        // Async call: Sekai.DialogUtility.CheckRankUp x1
        // Async call: Sekai.DialogUtility.ShowRewardDialogs x1
        // Async call: Sekai.ScreenLayerCharacterRankMission.RefreshScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 2840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshCharacterInfo()
    {
        TailCall(Sekai.ScreenLayerCharacterRankMission.InitCharacterInfo);
    }

    private void RefreshList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void RefreshScreen()
    {
        ScreenLayerCharacterRankMission.UpdateCachedCharacterData(/* … */);
        ScreenLayerCharacterRankMission.InitCharacterInfo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private IEnumerator SetupLive2DAsync()
    {
        // Generated implementations: 7, 844 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ScreenLayerCharacterRankMission.<SetupLive2DAsync>d__46>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void SetupUnit(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x21 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x21 == 0) goto B8;

    B6:
        AtlasImage.set_SpriteName(/* … */);
        UnitUtility.GetName(/* … */);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    private void UpdateCachedCharacterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetCharacter(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCharacterRank(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void UpdateReceiveAllButton()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
