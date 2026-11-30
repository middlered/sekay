// Sekai.BootAssetUtility
namespace Sekai;

class BootAssetUtility
{
    public static bool Add3DCutinBundleName(MusicVideoData mvData, HashSet<string> bundleNameList, MusicVideoData[] cutinMvDataArray, bool isEpisodeMusicVideo)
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
        if ((w22 & (1UL << 0)) != 0) goto B43;
        if (x19 == 0) goto B51;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetLiveTimelinelName(/* … */);
        if (x21 == 0) goto B51;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B51;
        if (x20 == 0) goto B45;
        goto B14;

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        if (x8 == 0) goto B51;

    B14:
        // cmp x22, x9
        if (ArmCondition.GE) goto B53;
        if (w8 == 0) goto B18;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B13;
        goto B19;

    B18:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B13;

    B19:
        // cmp x22, x8
        if (ArmCondition.HS) goto B54;
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;

    B28:
        // cmp x22, x8
        if (ArmCondition.HS) goto B54;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.Get3DCutinBundleNames(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B54;
        if (x8 == 0) goto B51;
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetLiveMeshFlareParaTexDataFolderPath(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B13;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B38:
        if (w8 == 0) goto B25;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B43:

    B44:
        return Result();

    B45:

    B46:
        // cmp w20, w8
        if (ArmCondition.GE) goto B52;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (x8 != 0) goto B46;

    B51:
        UnresolvedCall();

    B52:

    B53:
        goto B44;

    B54:
        UnresolvedCall();
    }

    private static void AddMusicVideoPreDownloadAssetBundleNameList(BootDataBase bootData, HashSet<string> datas, int musicId)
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
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x19 == 0) goto B36;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B36;
        if (x1 == 0) goto B35;
        if (x8 == 0) goto B35;
        CutInControlUtility.CheckCutInSupported(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B36;
        if (x19 == 0) goto B34;
        goto B24;

    B23:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B36;

    B24:
        // cmp x22, x9
        if (ArmCondition.GE) goto B35;
        if (w8 != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B28:
        if (w8 == 0) goto B12;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return;

    B34:
        // cmp w9, #1
        if (ArmCondition.GE) goto B37;

    B35:
        return;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        UnresolvedCall();
    }

    private static LiveCharacterModelData[] CreateMembers(LiveBootDataBase liveBootData, CharacterInfo[] characterInfos, MasterMusicAll music, ApplicationLocalSettings localSettings)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B160;
        if (x20 == 0) goto B160;
        if (w8 == 0) goto B17;
        if (x21 == 0) goto B160;
        if (x1 == 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B9:
        if (x8 == 0) goto B160;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x28 == 0) goto B160;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B157;

    B13:
        // cmp x22, x8
        if (ArmCondition.HS) goto B156;
        UnresolvedCall();
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B9;

    B15:
        if (x8 != 0) goto B19;
        goto B119;

    B17:
        if (x21 == 0) goto B160;
        if (x8 == 0) goto B119;

    B19:
        if (x9 == 0) goto B160;
        if (x9 == 0) goto B160;
        // cmp w8, #1
        if (ArmCondition.LT) goto B119;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B25;
        if (x21 != 0) goto B29;
        goto B26;

    B25:
        UnresolvedCall();
        if (x21 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        if (x22 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x22 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B160;
        UnresolvedCall();
        if (x8 == 0) goto B160;
        if (x0 == 0) goto B160;
        System.Array.Copy(/* … */);
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B42;
        if (x8 == 0) goto B160;
        BootAssetUtility.CreateMembersMaxCharacter(/* … */);
        goto B117;

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B160;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (x8 == 0) goto B160;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B160;
        UnresolvedCall();
        if (x0 == 0) goto B160;
        goto B67;

    B49:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B67;
        goto B160;

    B51:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B160;
        CharacterUtility.ParseGameCharacterUnitIdOf(/* … */);
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B61;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B56:
        if (w8 == 0) goto B71;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B49;
        UnresolvedCall();
        goto B49;

    B61:
        if (x0 == 0) goto B160;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B160;
        if (x0 == 0) goto B160;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B160;
        if (x27 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B160;

    B67:
        // cmp w25, w8
        if (ArmCondition.LT) goto B51;
        goto B73;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B73:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B160;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B89;
        if (x24 == 0) goto B160;
        goto B79;

    B77:
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);

    B78:
        // cmp w25, w8
        if (ArmCondition.GE) goto B89;

    B79:
        // cmp w8, w9
        if (ArmCondition.GE) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CharacterUtility.ParseGameCharacterUnitIdOf(/* … */);
        if (x8 == 0) goto B160;
        if (x9 == 0) goto B160;
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;

    B84:
        if (x11 == 0) goto B160;
        if (x11 == 0) goto B160;
        // cmp w11, w0
        if (ArmCondition.NE) goto B84;
        if (w9 != 0) goto B77;
        goto B78;

    B89:
        if (x24 == 0) goto B160;

    B90:
        // cmp w8, #1
        if (x22 == 0) goto B100;
        if (ArmCondition.LT) goto B101;

    B93:
        if (x8 == 0) goto B160;
        if (x8 == 0) goto B160;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x25 == 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B157;

    B97:
        // cmp w8, w9
        if (ArmCondition.HS) goto B156;
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.GT) goto B93;
        goto B101;

    B100:
        if (ArmCondition.GE) goto B158;

    B101:
        if (x23 == 0) goto B160;
        // cmp w8, #1
        if (ArmCondition.LT) goto B117;
        goto B105;

    B104:
        // cmp w24, w8
        if (ArmCondition.GE) goto B117;

    B105:
        // cmp w8, #1
        if (ArmCondition.LT) goto B104;

    B107:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w27, w8
        if (ArmCondition.EQ) goto B110;
        // cmp w25, w8
        if (ArmCondition.LT) goto B107;
        goto B104;

    B110:
        if (x22 == 0) goto B160;
        // cmp w25, w8
        if (ArmCondition.HS) goto B156;
        if (x25 == 0) goto B115;
        UnresolvedCall();
        if (x0 == 0) goto B157;

    B115:
        // cmp w9, w8
        if (ArmCondition.HS) goto B156;
        UnresolvedCall();
        goto B104;

    B117:
        if (x0 == 0) goto B160;
        UnresolvedCall();

    B119:
        // cmp w8, #3
        if (ArmCondition.NE) goto B154;
        // cmp w11, w10
        if (ArmCondition.LO) goto B160;
        // cmp x9, x8
        if (ArmCondition.NE) goto B160;
        if (x8 == 0) goto B160;
        if (x9 == 0) goto B160;
        if (x9 == 0) goto B160;
        if (x24 == 0) goto B160;
        // cmp w8, w9
        if (ArmCondition.HS) goto B156;
        if (x9 == 0) goto B160;
        if (x9 == 0) goto B160;
        if (w10 == 0) goto B156;
        if (x9 == 0) goto B160;
        if (x9 == 0) goto B160;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B154;
        goto B136;

    B134:
        // cmp w23, w8
        if (ArmCondition.LO) goto B152;
        goto B156;

    B136:
        if (x8 == 0) goto B160;
        if (x8 == 0) goto B160;
        // cmp w8, w20
        if (ArmCondition.NE) goto B144;
        if (x8 == 0) goto B160;
        if (x26 == 0) goto B160;
        if (x21 == 0) goto B134;
        UnresolvedCall();
        if (x0 != 0) goto B134;
        goto B157;

    B144:
        if (x21 == 0) goto B160;
        if (x9 == 0) goto B160;
        // cmp w8, w9
        if (ArmCondition.NE) goto B153;
        if (x8 == 0) goto B160;
        if (x26 == 0) goto B160;
        if (x22 == 0) goto B151;
        UnresolvedCall();
        if (x0 == 0) goto B157;

    B151:
        // cmp w23, w8
        if (ArmCondition.HS) goto B156;

    B152:
        UnresolvedCall();

    B153:
        // cmp w23, w8
        if (ArmCondition.LT) goto B136;

    B154:
        if (x8 == 0) goto B160;
        return Result();

    B156:
        UnresolvedCall();

    B157:
        UnresolvedCall();
        UnresolvedCall();

    B158:
        if (x8 == 0) goto B160;
        if (x8 != 0) goto B161;

    B160:
        UnresolvedCall();

    B161:
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        UnresolvedCall();
    }

    private static void CreateMembersMaxCharacter(LiveCharacterModelData[] newMembers, LiveCharacterModelData[] deckMembers, List<CharacterInfo> originalCharacterInfos)
    {
        // Generated implementations: 7, 456 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B83;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        if (x23 != 0) goto B85;
        goto B7;

    B6:
        UnresolvedCall();
        if (x23 != 0) goto B85;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x24 != 0) goto B87;
        if (w9 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B83;
        if (x27 == 0) goto B63;
        if (x20 == 0) goto B70;
        goto B22;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B21:
        if (x8 == 0) goto B83;

    B22:
        // cmp w24, w8
        if (ArmCondition.GE) goto B54;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B83;
        // cmp w24, w9
        if (ArmCondition.HS) goto B79;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x25 == 0) goto B83;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B79;
        if (x8 != 0) goto B21;
        if (w8 == 0) goto B33;
        if (x25 != 0) goto B92;
        goto B34;

    B33:
        UnresolvedCall();
        if (x25 != 0) goto B92;

    B34:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B92:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B40;
        if (x26 != 0) goto B44;
        goto B41;

    B40:
        UnresolvedCall();
        if (x26 != 0) goto B44;

    B41:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B96;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x25 == 0) goto B95;
        UnresolvedCall();
        if (x0 == 0) goto B62;

    B95:
        // cmp w23, w8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        if (x0 != 0) goto B20;
        goto B83;

    B96:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x25 == 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B62;

    B97:
        // cmp w23, w8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        goto B21;

    B54:
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;
        goto B59;

    B56:
        // cmp x21, x8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();

    B58:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B69;

    B59:
        if (x9 != 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x23 == 0) goto B56;
        UnresolvedCall();
        if (x0 != 0) goto B56;

    B62:
        UnresolvedCall();
        UnresolvedCall();

    B63:
        // cmp w8, #1
        if (ArmCondition.GE) goto B77;
        if (x20 == 0) goto B83;
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;

    B67:
        if (x10 == 0) goto B83;
        if (ArmCondition.NE) goto B67;

    B69:
        return;

    B70:
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B83;
        if (w9 == 0) goto B79;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x20 == 0) goto B83;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B83;
        if (w9 != 0) goto B80;

    B79:
        UnresolvedCall();

    B80:
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x19 != 0) goto B84;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    private static List<string> GetDownloadAssetBundleNameList(LiveBootDataBase liveBootData)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B56;
        if (w8 == 0) goto B8;
        if (x8 == 0) goto B56;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B14;
        goto B11;

    B8:
        BootAssetUtility.GetMusicVideoDownloadAssetBundleNameList(/* … */);
        if (x8 != 0) goto B23;
        goto B32;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x22 == 0) goto B19;

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B22;
        goto B56;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B56;

    B22:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (x8 == 0) goto B32;

    B23:
        if (w8 == 0) goto B28;
        if (x22 == 0) goto B29;

    B25:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;

    B26:
        if (x19 != 0) goto B38;
        goto B56;

    B28:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B26;

    B32:
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B34:
        if (w8 == 0) goto B54;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (x19 == 0) goto B56;

    B38:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleNames.GetLiveMusicName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        AssetBundleNames.GetMusicJacketName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetLiveSEBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<Live.Model.LiveSEAssetBundleModel>(/* … */);
        if (x20 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = EventUtility.CheckPlayableInSession;
        if (w0 == 0) goto B51;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.GetEventIconAssetPath(/* … */);
        EventUtility.GetEventIconAssetPath(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 == 0) goto B56;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B51:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B56:
        UnresolvedCall();
    }

    private static List<string> GetDownloadAssetBundleNameList(VirtualLiveBootData virtualLiveBootData)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        if (x19 == 0) goto B7;
        TailCall(Sekai.VirtualLiveBootData.GetDownloadAssetNameListStreaming);

    B5:
        if (x19 == 0) goto B7;
        TailCall(Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameList);

    B7:
        UnresolvedCall();
    }

    public static List<string> GetDownloadAssetBundleNameList(BootDataBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B8;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B9;

    B7:
        return Result();

    B8:
        TailCall(Sekai.BootAssetUtility.GetDownloadAssetBundleNameList);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w8, #6
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.VirtualLiveBootData.GetDownloadAssetNameListStreaming);

    B13:
        TailCall(Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameList);
    }

    public static List<string> GetEpisodeMusicVideoDownloadAssetBundleNameList(LiveBootDataBase liveBootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B11;
        if (w8 == 0) goto B5;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        BootAssetUtility.GetMusicVideoDownloadAssetBundleNameList(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetLiveMusicName(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetLiveSEBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static HashSet<string> GetMusicVideoDownloadAssetBundleNameList(LiveBootDataBase liveBootData, bool isEpisodeMusicVideo = false)
    {
        // Generated implementations: 8, 1180 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B172;
        if (x8 == 0) goto B172;
        if (x8 == 0) goto B172;
        if (x21 == 0) goto B172;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B14:
        if (w8 == 0) goto B26;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        goto B171;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B21:
        if (x27 == 0) goto B172;
        if (x1 == 0) goto B28;
        goto B29;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B28:

    B29:
        CutInControlUtility.CheckCutInSupported(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        // cmp w26, #1
        if (ArmCondition.LT) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B44;

    B32:
        // cmp x28, x9
        if (ArmCondition.HS) goto B173;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B172;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B174;

    B40:
        // cmp x28, x8
        if (ArmCondition.HS) goto B173;
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.HS) goto B173;
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B47;

    B44:
        // cmp x24, x28
        if (ArmCondition.NE) goto B55;
        goto B61;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B44;

    B47:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B57;
        if ((w8 & (1UL << 0)) == 0) goto B58;

    B49:
        if (w8 == 0) goto B59;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);
        // cmp x24, x28
        if (ArmCondition.EQ) goto B61;

    B55:
        if (x8 != 0) goto B32;
        goto B44;

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B61:
        BootAssetUtility.Add3DCutinBundleName(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B172;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B172;
        if (x8 == 0) goto B172;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        MusicUtility.GetMasterMusicAllAt(/* … */);
        BootAssetUtility.CreateMembers(/* … */);
        if (x26 == 0) goto B172;
        UnresolvedCall();
        if ((w24 & (1UL << 0)) != 0) goto B71;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B83;

    B71:
        if (x8 == 0) goto B77;
        if ((w8 & (1UL << 0)) == 0) goto B78;

    B73:
        if (w8 == 0) goto B79;

    B74:
        if ((w8 & (1UL << 0)) == 0) goto B80;

    B75:
        if (x24 != 0) goto B81;
        goto B172;

    B77:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B73;

    B78:
        UnresolvedCall();
        if (w8 != 0) goto B74;

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B80:
        UnresolvedCall();
        if (x24 == 0) goto B172;

    B81:
        UnresolvedCall();
        if (x8 != 0) goto B92;
        goto B172;

    B83:
        if (x21 == 0) goto B172;
        if (w8 == 0) goto B173;
        if (x8 == 0) goto B172;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B172;
        System.String.StartsWith(/* … */);
        if (w0 == 0) goto B90;
        Core.CutInMemberFactory.CreateNormalCutInMembers(/* … */);
        if (x24 != 0) goto B91;
        goto B172;

    B90:
        Core.CutInMemberFactory.CreateAnotherCutInMembers(/* … */);
        if (x24 == 0) goto B172;

    B91:
        UnresolvedCall();
        if (x8 == 0) goto B172;

    B92:
        if (w8 == 0) goto B95;
        if (x25 != 0) goto B99;
        goto B96;

    B95:
        UnresolvedCall();
        if (x25 != 0) goto B99;

    B96:
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B99:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B102;
        if (x25 != 0) goto B106;
        goto B103;

    B102:
        UnresolvedCall();
        if (x25 != 0) goto B106;

    B103:
        if (w9 != 0) goto B105;
        UnresolvedCall();

    B105:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B106:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (x8 == 0) goto B172;
        goto B109;

    B108:
        if (x8 == 0) goto B172;

    B109:
        if (x8 == 0) goto B172;
        // cmp x24, x8
        if (ArmCondition.GE) goto B120;
        if (w8 == 0) goto B114;
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B108;
        goto B115;

    B114:
        UnresolvedCall();
        Core.Live.CutInFlags.IsCutInActive(/* … */);
        if (w0 == 0) goto B108;

    B115:
        if (x8 == 0) goto B172;
        if (x9 == 0) goto B172;
        // cmp x24, x10
        if (ArmCondition.HS) goto B173;
        if (x0 == 0) goto B108;
        LiveCharacterModelData.GetAssetBundleNames(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        goto B108;

    B120:
        if (w8 != 0) goto B122;
        UnresolvedCall();

    B122:
        AssetBundleNames.GetLiveCharacterWaterEyePresetTableName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetWaterCausticsProjectorBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Int32.ToString(/* … */);
        AssetBundleNames.GetLiveStageModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 == 0) goto B126;
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        AssetBundleNames.GetLiveStageOverrideTextureName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B126:
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        AssetBundleNames.GetLivePenlightModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 == 0) goto B131;
        if (x24 != 0) goto B135;
        goto B132;

    B131:
        UnresolvedCall();
        if (x24 != 0) goto B135;

    B132:
        if (w9 != 0) goto B134;
        UnresolvedCall();

    B134:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B135:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 == 0) goto B139;
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        AssetBundleNames.GetLiveMeshFlareParaTexDataFolderPath(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B139:
        if (w8 == 0) goto B143;
        if (w8 != 0) goto B142;
        UnresolvedCall();

    B142:
        AssetBundleNames.GetLiveHeightFogPath(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B143:
        if (w23 != 0) goto B147;
        if (w8 == 0) goto B150;

    B145:
        if (x23 != 0) goto B154;
        goto B151;

    B147:
        if (w8 != 0) goto B149;
        UnresolvedCall();

    B149:
        AssetBundleNames.GetLiveMeshFlareParaControllerFolderPath(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B145;

    B150:
        UnresolvedCall();
        if (x23 != 0) goto B154;

    B151:
        if (w9 != 0) goto B153;
        UnresolvedCall();

    B153:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B154:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (x21 == 0) goto B172;
        if (x8 == 0) goto B167;
        // cmp w8, #1
        if (ArmCondition.LT) goto B167;
        goto B160;

    B158:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B159:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        // cmp w26, w8
        if (ArmCondition.GE) goto B167;

    B160:
        if (x8 == 0) goto B172;
        if (w8 == 0) goto B164;
        if (x23 != 0) goto B159;
        goto B165;

    B164:
        UnresolvedCall();
        if (x23 != 0) goto B159;

    B165:
        if (w9 != 0) goto B158;
        UnresolvedCall();
        goto B158;

    B167:
        if (w8 == 0) goto B171;
        if (w8 != 0) goto B170;
        UnresolvedCall();

    B170:
        AssetBundleNames.GetLiveCameraDecorationModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B171:
        return Result();

    B172:
        UnresolvedCall();

    B173:
        UnresolvedCall();

    B174:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<string> GetPreDownloadAssetBundleNameList(BootDataBase bootData)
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
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B11;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B34;
        // cmp x8, x10
        if (ArmCondition.NE) goto B34;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetStreamingLiveDataName(/* … */);
        if (x19 == 0) goto B35;

    B10:
        goto B33;

    B11:
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        // cmp w8, #4
        if (ArmCondition.HI) goto B24;
        TailJumpIndirect(x10);
        BootAssetUtility.AddMusicVideoPreDownloadAssetBundleNameList(/* … */);
        goto B34;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetLive2dModeBackGroundAssetBundleName(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.Get2DModeSekaiMVAssetBundleNameByMusicData(/* … */);
        goto B33;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetLive2dModeBackGroundAssetBundleName(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Int32.ToString(/* … */);
        AssetBundleNames.Get2DModeImageAssetBundleName(/* … */);
        goto B32;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleNames.GetLive2dModeBackGroundAssetBundleName(/* … */);
        if (x19 != 0) goto B10;
        goto B35;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        AssetBundleNames.GetLive2dModeBackGroundAssetBundleName(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Int32.ToString(/* … */);
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);

    B32:

    B33:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B34:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B35:
        UnresolvedCall();
    }

    public static List<string> GetPrePreDownloadAssetBundleNameList(BootDataBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return Result();

    B6:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w9 != 0) goto B5;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
