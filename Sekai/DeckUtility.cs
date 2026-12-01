// Sekai.DeckUtility
namespace Sekai;

class DeckUtility
{
    static DeckUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public DeckUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static bool CheckAllMemberAttributeMatch(string attr, MasterCard[] deckMembers)
    {
        if (x1 == 0) goto B16;
        // cmp w8, #4
        if (ArmCondition.LE) goto B16;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x9, #3
        if (ArmCondition.LO) goto B17;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x8, #5
        if (ArmCondition.LO) goto B17;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool CheckAllMemberUnitMatch(string unit, MasterCard[] deckMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B53;
        // cmp w8, #4
        if (ArmCondition.LE) goto B53;
        if (x8 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B56;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        if (w8 == 0) goto B56;
        if (x8 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        if (x8 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B23;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        if (x8 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B23:
        // cmp x8, #3
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x8, #3
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B33;
        // cmp x8, #3
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B33:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B56;
        if (x8 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B56;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B43;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B56;
        if (x8 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B43:
        // cmp x8, #5
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x8, #5
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B54;
        // cmp x8, #5
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B55;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;

    B53:
        return Result();

    B54:
        return Result();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
    }

    private static AnotherCutInCollectResult CollectCutInSinglePlay(int musicId, LiveDeckMember[] members, MusicVideoData[] cutInMusicVideoDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        if (x22 == 0) goto B20;

    B6:
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DeckUtility.GetCardMasterRank(/* … */);
        DeckUtility.GetCutInSlotIndex(/* … */);
        UnresolvedCall();
        CallConstructor<AnotherCutIn.SoloLiveAnotherCutInCardData>(/* … */);
        if (x24 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B28:
        // cmp w28, w8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B6;

    B30:
        UnresolvedCall();
        CallConstructor<AnotherCutIn.SoloLiveFormationData>(/* … */);
        _ = ClientConfig.Live.AnotherCutInUnlockMasterRank;
        UnresolvedCall();
        CallConstructor<AnotherCutIn.AnotherCutInCollector>(/* … */);
        if (x21 == 0) goto B22;
        AnotherCutIn.AnotherCutInCollector.CollectSinglePlay(/* … */);
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B22;
        if (x9 != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        DeckUtility.GetCardMasterRank(/* … */);
        DeckUtility.GetCutInSlotIndex(/* … */);
        UnresolvedCall();
        CallConstructor<AnotherCutIn.SoloLiveAnotherCutInCardData>(/* … */);
        UnresolvedCall();
    }

    public static bool[] CollectValidAnotherCutInSettingsDeck(LiveDeckData deck, int musicId, PlayMode playMode)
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
        UnresolvedCall();
        if (w8 == 0) goto B52;
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B31;

    B52:
        UnresolvedCall();
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;

    B6:
        if (x22 == 0) goto B18;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        DeckUtility.CollectCutInSinglePlay(/* … */);
        if (x0 == 0) goto B17;
        if (x19 == 0) goto B26;
        if (x8 == 0) goto B17;

    B13:
        // cmp x22, x8
        if (ArmCondition.GE) goto B28;
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B32;
        AnotherCutIn.AnotherCutInCollectResult.IsUnlockCutIn(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B50;
        if (x8 != 0) goto B13;

    B17:
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B20:
        if (w8 == 0) goto B44;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B26:
        if (x8 == 0) goto B17;
        // cmp w8, #0
        if (ArmCondition.GT) goto B17;

    B28:
        if (w8 != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        DeckUtility.OverrideCutInFlag(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B35:
        if (w8 == 0) goto B48;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B30;
        goto B29;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B50:
        UnresolvedCall();
    }

    public static bool[] CollectValidAnotherCutInSettingsMulti(int musicId, MultiLiveFormationData[] multiLiveFormationDatas, LiveDeckData deck, PlayMode playMode)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B78;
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

    B78:
        UnresolvedCall();
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B69;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B84;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B9:
        if (w8 == 0) goto B37;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        CP.LogUtility.LogError(/* … */);
        goto B69;

    B84:
        _ = ClientConfig.Live.AnotherCutInUnlockMasterRank;
        UnresolvedCall();
        CallConstructor<AnotherCutIn.AnotherCutInCollector>(/* … */);
        if (x21 == 0) goto B72;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        DeckUtility.CreateSlots(/* … */);
        if (x26 == 0) goto B72;
        // cmp w8, #1
        if (x9 == 0) goto B39;
        if (ArmCondition.LT) goto B40;

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w19, w8
        if (ArmCondition.HS) goto B59;
        if (x8 == 0) goto B72;
        if (x28 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B29;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        DeckUtility.GetCutInSlotIndex(/* … */);
        goto B91;

    B29:

    B91:
        UnresolvedCall();
        CallConstructor<AnotherCutIn.MultiLiveFormationData>(/* … */);
        if (x20 == 0) goto B92;
        UnresolvedCall();
        if (x0 == 0) goto B70;

    B92:
        // cmp w23, w8
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B22;
        goto B40;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B39:
        if (ArmCondition.GE) goto B74;

    B40:
        if (x0 == 0) goto B72;
        AnotherCutIn.AnotherCutInCollector.CollectMultiPlay(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;
        if (x0 == 0) goto B100;
        if (x23 == 0) goto B61;
        goto B52;

    B97:

    B51:
        // cmp w25, w8
        if (ArmCondition.GE) goto B66;

    B52:
        if (x8 == 0) goto B72;
        if (w8 == 0) goto B56;
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B57;
        goto B51;

    B56:
        UnresolvedCall();
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B51;

    B57:
        AnotherCutIn.MultiLiveAnotherCutInCollectResultCollection.GetResult(/* … */);
        if (x0 == 0) goto B72;
        AnotherCutIn.AnotherCutInCollectResult.IsUnlockCutIn(/* … */);
        // cmp w20, w8
        if (ArmCondition.LO) goto B97;

    B59:
        UnresolvedCall();

    B61:
        if (x8 == 0) goto B72;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B71;
        // cmp w25, w8
        if (ArmCondition.LT) goto B61;
        goto B66;

    B100:

    B101:
        if (x8 == 0) goto B72;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B72;
        // cmp w19, w8
        if (ArmCondition.LT) goto B101;

    B66:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        DeckUtility.OverrideCutInFlag(/* … */);

    B69:
        return Result();

    B70:
        UnresolvedCall();
        UnresolvedCall();

    B71:
        AnotherCutIn.MultiLiveAnotherCutInCollectResultCollection.GetResult(/* … */);
        if (x0 != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        AnotherCutIn.AnotherCutInCollectResult.IsUnlockCutIn(/* … */);
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B59;
        if (x8 == 0) goto B72;
        if (x19 == 0) goto B72;
        UnresolvedCall();
    }

    private static MultiLiveAnotherCutInSlot[] CreateSlots(int musicId, MultiLiveFormationData[] formations, MusicVideoData[] cutInMusicVideoDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x22 == 0) goto B37;
        // cmp w8, #1
        if (x0 == 0) goto B20;
        if (ArmCondition.LT) goto B27;
        goto B10;

    B7:
        // cmp w24, w8
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();

    B46:
        // cmp w27, w8
        if (ArmCondition.GE) goto B27;

    B10:
        if (x26 == 0) goto B37;
        if (w8 == 0) goto B14;
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B15;
        goto B46;

    B14:
        UnresolvedCall();
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B46;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        DeckUtility.GetCardMasterRank(/* … */);
        UnresolvedCall();
        CallConstructor<AnotherCutIn.MultiLiveAnotherCutInSlot>(/* … */);
        if (x25 == 0) goto B7;
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (ArmCondition.LT) goto B37;

    B48:
        if (x26 == 0) goto B37;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B54;
        // cmp w25, w8
        if (ArmCondition.LT) goto B48;

    B27:
        if (x19 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B31;

    B30:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B53;

    B31:
        if (x9 != 0) goto B30;
        UnresolvedCall();
        CallConstructor<AnotherCutIn.MultiLiveAnotherCutInSlot>(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B34:
        // cmp x22, x8
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        goto B30;

    B53:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        DeckUtility.GetCardMasterRank(/* … */);
        UnresolvedCall();
        CallConstructor<AnotherCutIn.MultiLiveAnotherCutInSlot>(/* … */);
        UnresolvedCall();
    }

    public static List<MasterAreaItemLevel> GetAreaItemBuffList()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x19 == 0) goto B47;
        goto B27;

    B7:

    B37:
        // cmp w23, w8
        if (ArmCondition.GE) goto B21;

    B27:
        if (x9 == 0) goto B22;
        if (x26 == 0) goto B37;
        // cmp w9, #1
        if (ArmCondition.LT) goto B37;
        goto B39;

    B38:
        // cmp w27, w8
        if (ArmCondition.GE) goto B7;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterAreaItemLevel(/* … */);
        if (x0 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B44;

    B43:
        // cmp w22, w8
        if (ArmCondition.GE) goto B38;

    B44:
        if (x1 == 0) goto B22;
        // cmp w9, w10
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        goto B43;

    B47:
        goto B50;

    B48:

    B49:
        // cmp w20, w8
        if (ArmCondition.GE) goto B21;

    B50:
        if (x9 == 0) goto B22;
        if (x24 == 0) goto B49;
        // cmp w9, #1
        if (ArmCondition.LT) goto B49;
        goto B55;

    B54:
        // cmp w21, w8
        if (ArmCondition.GE) goto B48;

    B55:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterAreaItemLevel(/* … */);
        if (x0 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B54;

    B60:
        if (x11 == 0) goto B22;
        // cmp w11, w12
        if (ArmCondition.EQ) goto B22;
        // cmp w9, w8
        if (ArmCondition.LT) goto B60;
        goto B54;

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    public static int GetCardIdByGameCharacter(int deckId, int characterId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x21 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B21;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B21;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B21;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B21;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, w19
        if (ArmCondition.NE) goto B22;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B55;

    B25:
        UnresolvedCall();
        goto B55;

    B26:
        UnresolvedCall();
        goto B55;

    B27:
        UnresolvedCall();
        goto B55;

    B28:
        UnresolvedCall();
        goto B55;

    B29:
        UnresolvedCall();
        goto B55;

    B30:
        UnresolvedCall();
        goto B55;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B54:
        UnresolvedCall();
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetCardMasterRank(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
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

    public static int GetCutInSlotIndex(int cardId, int musicId, int characterId, MusicVideoData[] cutInMusicVideoDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetAnother3DMVCutInByCardIdAndMusicId(/* … */);
        if (x0 == 0) goto B29;
        if (x19 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B9;

    B7:

    B8:
        // cmp x23, x8
        if (ArmCondition.GE) goto B30;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B13:
        if (x22 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        // cmp x23, x8
        if (ArmCondition.HS) goto B32;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B32;
        // cmp w0, w20
        if (ArmCondition.EQ) goto B7;
        if (w9 == 0) goto B36;
        DeckUtility.IsMikuCharacterId(/* … */);
        if (w0 == 0) goto B8;
        goto B24;

    B36:
        UnresolvedCall();
        DeckUtility.IsMikuCharacterId(/* … */);
        if (w0 == 0) goto B8;

    B24:
        if (w8 == 0) goto B27;
        DeckUtility.IsMikuCharacterId(/* … */);
        if (w0 != 0) goto B7;
        goto B8;

    B27:
        UnresolvedCall();
        DeckUtility.IsMikuCharacterId(/* … */);
        if (w0 == 0) goto B8;
        goto B7;

    B29:

    B30:
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public static float GetDeckEventBonus(MasterEvent masterEvent, DeckView.DeckData deckData)
    {
        // Generated implementations: 5, 504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B50;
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

    B50:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterEventCardBonusLimit(/* … */);
        if (x0 == 0) goto B8;
        if (x8 != 0) goto B51;
        goto B37;

    B8:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;

    B51:
        if (x8 == 0) goto B37;
        if (w8 == 0) goto B54;
        goto B38;

    B54:
        UnresolvedCall();

    B38:
        if (x1 != 0) goto B40;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x1 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        EventUtility.GetEventBonusCardIds(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B37;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B63;
        if (w8 == 0) goto B45;
        if (x1 != 0) goto B55;
        goto B32;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B55;

    B32:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        WorldBloomChapterUtility.GetDifferentTypeBonusRateByTypeCount(/* … */);
        if (w8 == 0) goto B58;
        if (x1 != 0) goto B62;
        goto B59;

    B58:
        UnresolvedCall();
        if (x1 != 0) goto B62;

    B59:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.CalcShuffleUnitBonusRate(/* … */);

    B63:
        return Result();

    B37:
        UnresolvedCall();
    }

    public static UserDeck GetMainDeck()
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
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
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static List<MasterCard> GetMainDeckCards()
    {
        // Generated implementations: 1, 120 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B27;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B31;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B31:
        return Result();

    B32:
        UnresolvedCall();
    }

    public static List<int> GetMainDeckCharacterIds()
    {
        // Generated implementations: 1, 120 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B27;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B31;
        if (x19 == 0) goto B32;
        UnresolvedCall();

    B31:
        return Result();

    B32:
        UnresolvedCall();
    }

    public static int GetMainDeckId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public static int GetMainDeckTotalPower(bool includeBuff = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DeckListView.DeckListData>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        if ((w19 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B10;
        TailCall(Sekai.DeckView.DeckData.GetTotalPowerIncludeBuff);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.DeckView.DeckData.GetTotalPower);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public static UserDeck GetMainUserDeck()
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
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
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static List<MasterCard> GetMasterCardsFromUserDeck(UserDeck userDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B19;
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B23;
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public static List<MasterCard> GetMasterCardsFromUserDeckAllowNull(UserDeck userDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCard(/* … */);
        goto B12;

    B10:
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public static int GetTotalPowerByDeckId(int deckId, bool includeBuff = true)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<DeckListView.DeckListData>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B9;
        DeckView.DeckData.GetTotalPowerIncludeBuff(/* … */);
        return Result();

    B7:
        if (x0 == 0) goto B9;
        DeckView.DeckData.GetTotalPower(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsMatchCutInCostumeSelect(AnotherCutInCharacterData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetAnother3DMVCutInByCardIdAndMusicId(/* … */);
        // cmp x0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool IsMikuCharacterId(int characterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        UnresolvedCall();
        if (w9 == 0) goto B19;

    B16:
        if (x0 == 0) goto B12;

    B5:
        if (w9 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w9, #2
        if (ArmCondition.LS) goto B13;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B13;
        // cmp w9, #4
        if (ArmCondition.LS) goto B13;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B13;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static bool IsMultiUnitDeck(MasterCard[] deckMembers)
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
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        if (x19 == 0) goto B15;
        if (x21 == 0) goto B23;
        goto B9;

    B7:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        // cmp x24, x8
        if (ArmCondition.GE) goto B31;

    B9:
        if (x27 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        goto B8;

    B14:
        goto B91;

    B15:
        goto B17;

    B16:
        // cmp x22, x8
        if (ArmCondition.GE) goto B31;

    B17:
        if (x27 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B92;
        if (x21 == 0) goto B92;
        UnresolvedCall();
        goto B16;

    B23:
        goto B26;

    B24:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B25:
        // cmp x24, x8
        if (ArmCondition.GE) goto B31;

    B26:
        if (x22 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B92;

    B31:
        if (x21 == 0) goto B92;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B47;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B34;

    B44:
        goto B34;

    B45:
        goto B34;

    B46:
        goto B34;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;

    B55:

    B56:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;

    B65:
        UnresolvedCall();

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B89;

    B67:
        if (x19 == 0) goto B92;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B90;

    B69:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        UnresolvedCall();

    B70:
        goto B65;
        goto B74;
        goto B74;
        goto B74;

    B74:
        goto B86;
        goto B84;
        goto B85;
        goto B84;
        goto B84;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B84:
        goto B86;

    B85:

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B93;
        if ((w20 & (1UL << 0)) != 0) goto B67;

    B89:
        if (x19 == 0) goto B92;

    B90:
        // cmp w8, #1

    B91:
        return Result();

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MusicVideoData[] LoadCutInMusicVideoDataArray(int musicId, out bool success)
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

    B2:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        if (x20 == 0) goto B60;
        if (x8 == 0) goto B55;
        UnresolvedCall();
        // cmp w23, #1
        if (ArmCondition.LT) goto B56;
        if (x8 == 0) goto B56;
        if (x8 != 0) goto B67;
        goto B79;

    B66:
        if (x8 == 0) goto B79;

    B67:
        // cmp x28, x9
        if (ArmCondition.HS) goto B59;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B60;
        if (x0 == 0) goto B72;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B72:
        // cmp x28, x8
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.HS) goto B59;
        if (w9 == 0) goto B76;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;
        goto B79;

    B76:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B79;

    B35:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B41:
        if (w8 == 0) goto B38;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        CP.LogUtility.LogError(/* … */);
        if (x25 != 0) goto B66;
        goto B49;

    B79:
        if (x25 != 0) goto B66;

    B49:
        goto B57;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B51:
        if (w8 == 0) goto B11;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        goto B58;

    B55:
        UnresolvedCall();

    B56:

    B57:

    B58:
        return Result();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void OverrideCutInFlag(PlayMode playMode, bool[] flags)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B28;
        // cmp w20, #9
        if (ArmCondition.HI) goto B12;
        // tst w8, w9
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp x20, w8, uxtw
        if (ArmCondition.HS) goto B27;
        // cmp x20, w8, sxtw
        if (ArmCondition.LT) goto B7;

    B11:
        return;

    B12:
        if (ArmCondition.LT) goto B11;
        if (w10 == 0) goto B16;
        // cmp w9, w8
        // cmp w9, #2
        if (ArmCondition.HS) goto B30;
        goto B24;

    B16:

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w20, w8
        if (ArmCondition.HS) goto B27;
        // cmp w20, w8
        if (ArmCondition.LT) goto B17;
        goto B11;

    B30:

    B23:
        if (ArmCondition.NE) goto B23;

    B24:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B27;
        // cmp w9, w8
        if (ArmCondition.LT) goto B24;
        goto B11;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public static void ShowAttentionContainsSupportDeckDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowConfirmChangeLeaderDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowConfirmRemoveSupportDeckMemberDialog(Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowNotSavedDeckDialog(Action onClickOk, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
