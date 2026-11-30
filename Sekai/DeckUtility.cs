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
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x8, #3
        if (ArmCondition.LO) goto B17;
        if (x8 == 0) goto B16;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // tst w8, #0xfffffffc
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
        if (ArmCondition.LT) goto B14;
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
        if (x24 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        // cmp w27, w8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        // cmp w27, w8
        if (ArmCondition.LT) goto B6;

    B14:
        UnresolvedCall();
        CallConstructor<AnotherCutIn.SoloLiveFormationData>(/* … */);
        _ = ClientConfig.Live.AnotherCutInUnlockMasterRank;
        UnresolvedCall();
        CallConstructor<AnotherCutIn.AnotherCutInCollector>(/* … */);
        if (x20 == 0) goto B22;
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
        if (w8 == 0) goto B5;
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        if (w8 != 0) goto B6;
        goto B31;

    B5:
        UnresolvedCall();
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        if (w8 == 0) goto B31;

    B6:
        if (x22 == 0) goto B18;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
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
        // Generated implementations: 1, 40 bytes total.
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
        if (w8 == 0) goto B5;
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        if (w8 != 0) goto B6;
        goto B69;

    B5:
        UnresolvedCall();
        DeckUtility.LoadCutInMusicVideoDataArray(/* … */);
        if (w8 == 0) goto B69;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B9:
        if (w8 == 0) goto B37;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        goto B69;

    B15:
        _ = ClientConfig.Live.AnotherCutInUnlockMasterRank;
        UnresolvedCall();
        CallConstructor<AnotherCutIn.AnotherCutInCollector>(/* … */);
        if (x20 == 0) goto B72;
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
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        DeckUtility.GetCutInSlotIndex(/* … */);
        goto B30;

    B29:

    B30:
        UnresolvedCall();
        CallConstructor<AnotherCutIn.MultiLiveFormationData>(/* … */);
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B70;

    B32:
        // cmp w22, w8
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
        if (x0 == 0) goto B60;
        if (x27 != 0) goto B52;

    B44:
        if (x8 == 0) goto B72;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B71;
        // cmp w25, w8
        if (ArmCondition.LT) goto B44;
        goto B66;

    B50:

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
        // cmp w21, w8
        if (ArmCondition.LO) goto B50;

    B59:
        UnresolvedCall();

    B60:

    B61:
        if (x8 == 0) goto B72;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B72;
        // cmp w19, w8
        if (ArmCondition.LT) goto B61;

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

    B9:
        // cmp w28, w8
        if (ArmCondition.GE) goto B27;

    B10:
        if (x26 == 0) goto B37;
        if (w8 == 0) goto B14;
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B15;
        goto B9;

    B14:
        UnresolvedCall();
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B9;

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

    B22:
        if (x28 == 0) goto B37;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B39;
        // cmp w26, w8
        if (ArmCondition.LT) goto B22;

    B27:
        if (x19 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B31;

    B30:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B36;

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

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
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
        // Generated implementations: 1, 48 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        if (x10 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B9;

    B7:

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B21;

    B9:
        if (x9 == 0) goto B22;
        if (x25 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;
        goto B14;

    B13:
        // cmp x26, x8
        if (ArmCondition.GE) goto B7;

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B23;
        if (x20 == 0) goto B22;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterAreaItemLevel(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B13;
        if (x19 == 0) goto B22;
        UnresolvedCall();
        goto B13;

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public static int GetCardIdByGameCharacter(int deckId, int characterId)
    {
        // Generated implementations: 1, 40 bytes total.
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
        // cmp w22, w20
        if (ArmCondition.EQ) goto B7;
        if (w8 == 0) goto B23;
        DeckUtility.IsMikuCharacterId(/* … */);
        if (w0 == 0) goto B8;
        goto B24;

    B23:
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
        // Generated implementations: 4, 484 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterEventCardBonusLimit(/* … */);
        if (x0 == 0) goto B8;
        if (x8 != 0) goto B11;
        goto B37;

    B8:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;

    B11:
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x24 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x24 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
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
        if (w0 == 0) goto B36;
        if (w8 == 0) goto B31;
        if (x19 != 0) goto B35;
        goto B32;

    B31:
        UnresolvedCall();
        if (x19 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        WorldBloomChapterUtility.GetDifferentTypeBonusRateByTypeCount(/* … */);

    B36:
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
        // Generated implementations: 1, 60 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B13;
        if (w9 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B12;
        // cmp w9, #2
        if (ArmCondition.LS) goto B12;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w9, #4
        if (ArmCondition.LS) goto B12;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B12;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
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
        // cmp w22, #1
        if (ArmCondition.LT) goto B56;
        if (x8 == 0) goto B56;
        if (x8 != 0) goto B21;
        goto B48;

    B20:
        if (x8 == 0) goto B48;

    B21:
        // cmp x25, x9
        if (ArmCondition.HS) goto B59;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B60;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B29:
        // cmp x25, x8
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B59;
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;
        goto B48;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B48;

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
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        // cmp x26, x25
        if (ArmCondition.NE) goto B20;
        goto B49;

    B48:
        // cmp x26, x25
        if (ArmCondition.NE) goto B20;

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
        // cmp w9, #0x20
        if (ArmCondition.HS) goto B22;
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

    B22:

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
