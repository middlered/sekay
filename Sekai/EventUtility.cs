// Sekai.EventUtility
namespace Sekai;

class EventUtility
{
    private static void CallEventStory(int eventId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.IsWithinCurrentTime(/* … */);
        goto B13;

    B9:
        TailCall(Sekai.EventUtility.ChangeArchiveEventSelectScreen);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.IsWithinCurrentTime(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<ScreenLayerEventStorySelect.BootData>(/* … */);
        if (x20 == 0) goto B18;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B18:
        UnresolvedCall();
    }

    private static void ChangeArchiveEventSelectScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerArchiveEventSelect.BootData>(/* … */);
        if (x19 == 0) goto B10;
        // cmp w20, #2
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B10:
        UnresolvedCall();
    }

    public static bool CheckActiveArchiveEvent(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B6;

    B3:
        // cmp x0, x8
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static void CheckDownloadAndChangeScreen(Object holdObject, List<string> userAssetBundleNames, int eventId = 0)
    {
        // Generated implementations: 3, 440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass104_0>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = AssetBundleManager.TotalDownloadFileSize;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.UIUtility.ShowDownloadConfirmDialog);

    B9:
        TailCall(Sekai.EventUtility.CallEventStory);

    B10:
        UnresolvedCall();
    }

    public static void CheckEventDownloadAndChangeScreen(Object holdObject, int eventId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        EventUtility.GetEventStoryAssetBundleNames(/* … */);
        if (x21 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        TailCall(Sekai.EventUtility.CheckDownloadAndChangeScreen);

    B4:
        UnresolvedCall();
    }

    public static ValueTuple<bool, MasterReleaseCondition> CheckEventRelatedMusicInformationReleased(int eventId, int musicId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass97_0>(/* … */);
        if (x21 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEventMusics(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B11;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static void CheckMainAndEventStoryDownloadAndChangeScreen(Object holdObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        EventUtility.GetEventStoryAssetBundleNames(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        EventUtility.GetUnitStoryAssetBundleNames(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        TailCall(Sekai.EventUtility.CheckDownloadAndChangeScreen);

    B4:
        UnresolvedCall();
    }

    public static bool CheckNeedsToRevertMenuBgm()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        // cmp w19, #0x17
        // ccmp w19, w11, #4, ne
        // cmp w19, #0x7b
        // cmp w19, #0x25
        // cmp w19, #4
        // tst w8, #1
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool CheckNewArchiveEvent()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterEvents(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B55;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        goto B16;

    B15:
        if (x20 == 0) goto B50;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x22 == 0) goto B52;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x22 == 0) goto B51;
        // cmp x0, x8
        if (ArmCondition.LT) goto B15;
        if (x19 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x21 != 0) goto B41;
        goto B48;

    B40:
        if (x21 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x19 != 0) goto B56;
        return Result();

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B41;
        goto B48;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CheckObtainedResultReward(int resultRewardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w8, w19
        if (ArmCondition.NE) goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B21;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B22;

    B20:

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string ClosedAtTimeToText(long convertTarget)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.DateTime.Year;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B18;
        if (w8 == 0) goto B17;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        _ = System.DateTime.Month;
        System.Int32.ToString(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        _ = System.DateTime.Day;
        System.Int32.ToString(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        System.Int32.ToString(/* … */);
        // cmp w8, #6
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        System.Int32.ToString(/* … */);
        // cmp w8, #8
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        System.String.Concat(/* … */);
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public static IParyNameLotteryable CollectTargetPartyNamesOf(List<PlayerInfo> members, out PartyNameLotteryResult highPriorityInfo)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B155;
        MasterDataManager.GetMasterCheerfulCarnivalPartyNames(/* … */);
        if (x23 == 0) goto B155;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B197;
        if (x22 == 0) goto B148;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B155;
        if (x26 == 0) goto B155;
        MasterDataManager.GetMasterCard(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CardUtility.GetUnitTypeOf(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B155;
        if (x0 == 0) goto B155;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B155;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B7;

    B197:
        if (x24 == 0) goto B155;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B198;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B198:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B199;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B199:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B133;
        if (x20 == 0) goto B134;
        if (w9 == 0) goto B135;
        if ((w9 & (1UL << 0)) != 0) goto B201;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B201:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B136;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B137;
        if ((w9 & (1UL << 0)) != 0) goto B202;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B202:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B138;
        // cmp w9, #2
        if (ArmCondition.LS) goto B132;
        if ((w9 & (1UL << 0)) != 0) goto B203;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B203:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B139;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B140;
        if ((w9 & (1UL << 0)) != 0) goto B204;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B56;
        goto B57;

    B204:
        if ((w9 & (1UL << 0)) != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B141;
        // cmp w9, #4
        if (ArmCondition.LS) goto B142;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B84;
        if (x22 == 0) goto B208;
        if (x24 == 0) goto B210;
        goto B206;

    B63:
        if (w9 == 0) goto B75;

    B205:
        // cmp x21, x10
        if (ArmCondition.GE) goto B75;

    B206:
        if (w9 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.LT) goto B93;
        goto B69;

    B68:
        // cmp w25, w8
        if (ArmCondition.GE) goto B63;

    B69:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B130;
        // cmp w8, w9
        if (ArmCondition.NE) goto B68;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w9 != 0) goto B205;
        goto B75;

    B74:
        if (w9 != 0) goto B205;

    B75:
        if (w9 != 0) goto B84;
        goto B93;

    B208:

    B209:
        if (w10 != 0) goto B131;
        // cmp w9, w8
        if (ArmCondition.LT) goto B209;
        goto B84;

    B210:

    B211:
        if (w10 != 0) goto B92;
        // cmp x9, x8
        if (ArmCondition.LO) goto B211;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B213;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B88;
        goto B89;

    B213:
        if ((w9 & (1UL << 0)) != 0) goto B89;

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B144;
        UnresolvedCall();
        if (x24 != 0) goto B214;
        goto B143;

    B92:
        // cmp w8, #1
        if (ArmCondition.GE) goto B146;

    B93:
        if (x24 == 0) goto B143;

    B214:
        // cmp w27, w20
        if ((w9 & (1UL << 0)) != 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B215;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B100;
        goto B101;

    B215:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B145;
        UnresolvedCall();
        goto B17;

    B103:
        if (x10 == 0) goto B147;
        UnresolvedCall();
        if (w0 == 0) goto B110;
        // cmp w2, #1
        if (ArmCondition.LT) goto B107;
        System.Array.Clear(/* … */);

    B107:
        if ((w9 & (1UL << 0)) != 0) goto B216;

    B108:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B112;
        goto B113;

    B110:
        if ((w9 & (1UL << 0)) == 0) goto B108;

    B216:
        if ((w9 & (1UL << 0)) != 0) goto B113;

    B112:
        UnresolvedCall();

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B17;

    B114:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B115:
        if (x19 == 0) goto B155;
        // cmp w1, #1
        if (ArmCondition.LT) goto B121;
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.CombinationPartyNameLottery>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PutUserUpdatePartyNameRequest>(/* … */);
        if (x21 == 0) goto B155;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B155;
        UnresolvedCall();
        goto B129;

    B121:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.RandomUnitPartyNameLottery>(/* … */);
        if (x23 == 0) goto B155;
        if (x9 == 0) goto B126;

    B124:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B127;
        if (ArmCondition.NE) goto B124;

    B126:
        UnresolvedCall();
        goto B128;

    B127:

    B128:
        CallIndirect(x8);

    B129:
        UnresolvedCall();
        return Result();

    B130:
        UnresolvedCall();
        goto B196;

    B131:
        UnresolvedCall();
        goto B196;

    B132:
        UnresolvedCall();
        goto B196;

    B133:
        UnresolvedCall();
        goto B196;

    B134:
        UnresolvedCall();
        goto B196;

    B135:
        UnresolvedCall();
        goto B196;

    B136:
        UnresolvedCall();
        goto B196;

    B137:
        UnresolvedCall();
        goto B196;

    B138:
        UnresolvedCall();
        goto B196;

    B139:
        UnresolvedCall();
        goto B196;

    B140:
        UnresolvedCall();
        goto B196;

    B141:
        UnresolvedCall();
        goto B196;

    B142:
        UnresolvedCall();
        goto B196;

    B143:
        UnresolvedCall();
        goto B196;

    B144:
        UnresolvedCall();
        goto B196;

    B145:
        UnresolvedCall();
        goto B196;

    B146:
        UnresolvedCall();
        goto B196;

    B147:
        UnresolvedCall();
        goto B196;

    B148:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B155;
        if (x21 == 0) goto B155;
        MasterDataManager.GetMasterCard(/* … */);
        if (w8 != 0) goto B217;
        UnresolvedCall();

    B217:
        CardUtility.GetUnitTypeOf(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B155;
        if (x0 == 0) goto B155;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);

    B155:
        UnresolvedCall();
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B219;
        goto B188;
        goto B219;

    B219:

    B188:
        // cmp w1, #1
        if (ArmCondition.NE) goto B221;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B115;
        UnresolvedCall();

    B221:
        goto B222;

    B222:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B195;
        UnresolvedCall();

    B195:
        UnresolvedCall();

    B196:
        UnresolvedCall();
    }

    public static string ConvertEventSoundBundleName(string soundBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B19;
        System.String.Split(/* … */);
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B17;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        goto B7;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B19;
        System.String.TrimEnd(/* … */);
        goto B18;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string ConvertEventSoundName(string soundBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B8;
        System.String.Split(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        if (w8 == 0) goto B9;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public static TotalPowerDataModel CreateCurrentEventTotalPowerDataModel(EventUtility.TotalPowerLimitApplyStartType applyStartType = (EventUtility.TotalPowerLimitApplyStartType)0)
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
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterEvents(/* … */);
        if (w8 == 0) goto B6;
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 != 0) goto B7;
        goto B51;

    B6:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B51;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B53;
        goto B16;

    B15:
        if (x21 == 0) goto B53;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x21 == 0) goto B54;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B15;
        // cmp w19, #1
        if (ArmCondition.NE) goto B35;
        if (x22 == 0) goto B35;
        if (w8 != 0) goto B37;
        goto B36;

    B35:
        if (w8 != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x20 != 0) goto B41;
        goto B48;

    B40:
        if (x20 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x19 != 0) goto B57;
        if (x21 == 0) goto B51;
        goto B52;

    B51:

    B52:
        UnresolvedCall();
        CallConstructor<TotalPowerDataModel>(/* … */);
        return Result();

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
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
        if (x20 != 0) goto B41;
        goto B48;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetCardEventBonus(int eventId, MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetEventBonusRate);

    B5:
        UnresolvedCall();
    }

    public static List<string> GetCheerfulCarnivalMinimumRequiredBundleNamesFrom(MasterEvent targetEvent)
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
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        AssetBundleNames.GetCheerfulCarnivalBGMName(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetCheerfulCarnivalTeamFlagAssetPathInfo(UserCheerfulCarnival data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B12;
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return Result();

    B12:
        if (x22 == 0) goto B17;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
    }

    public static List<string> GetCheerfulEventRequireAssetBundleNamesFrom(MasterEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        EventUtility.GetRequireAssetBundleNamesFrom(/* … */);
        EventUtility.GetCheerfulCarnivalMinimumRequiredBundleNamesFrom(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static string GetClosedAtText(MasterEvent eventData)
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

    B2:
        if (x19 == 0) goto B28;
        if (w8 == 0) goto B29;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x21, x0
        if (ArmCondition.LE) goto B30;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B14:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B26:
        // cmp w8, #4
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B28:
        return Result();

    B29:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x21, x0
        if (ArmCondition.GT) goto B5;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(Sekai.WordingManager.Get);

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public static MasterEvent GetCurrentOnlyComponentDisplayEventCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B4;
        EventUtility.GetMasterEventOnlyComponentDisplayInSession(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Time.realtimeSinceStartup;

    B4:
        return Result();
    }

    public static MasterEvent GetDisplayableMasterEvent()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEvents(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetEventBackgroundName(MasterEvent master, Nullable<int> chapterNo)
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
        if (x19 == 0) goto B15;
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetEventScreenBundleName(/* … */);

    B11:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B11;

    B15:
        UnresolvedCall();
    }

    public static List<int> GetEventBonusCardIds(int eventId, List<MasterCard> masterCards, int memberCountLimit, int deckId)
    {
        // Generated implementations: 8, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B79;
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

    B79:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass115_0>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        DeckCardOrderLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B46;
        System.Linq.Enumerable.Range(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B46;
        DeckCardOrderLocalSettings.GetSetOrderMapByCardIndices(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x1 != 0) goto B50;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B52;
        if (x1 != 0) goto B55;
        goto B53;

    B52:
        UnresolvedCall();
        if (x1 != 0) goto B55;

    B53:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B57;
        if (x1 != 0) goto B60;
        goto B58;

    B57:
        UnresolvedCall();
        if (x1 != 0) goto B60;

    B58:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B62;
        if (x1 != 0) goto B65;
        goto B63;

    B62:
        UnresolvedCall();
        if (x1 != 0) goto B65;

    B63:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        if (x1 != 0) goto B70;
        goto B68;

    B67:
        UnresolvedCall();
        if (x1 != 0) goto B70;

    B68:
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x1 != 0) goto B75;
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B46:
        UnresolvedCall();
    }

    public static EventUtility.EventBonusTargets GetEventBonusTargets(MasterEvent masterEvent)
    {
        // Generated implementations: 2, 612 bytes total.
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B69;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterEventDeckBonusList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B7:
        if (w8 == 0) goto B44;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B12:
        if (w8 == 0) goto B48;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B92;

    B14:
        UnresolvedCall();

    B92:
        goto B94;

    B16:
        if (x22 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B64;
        if (w8 == 0) goto B31;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B31;
        if (x21 == 0) goto B66;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x19 == 0) goto B70;
        UnresolvedCall();

    B31:
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        _ = MasterEventDeckBonus.CharacterId;
        if (x20 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterEventDeckBonus.CharacterId;
        if (x23 == 0) goto B68;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B67;
        _ = MasterEventDeckBonus.Unit;
        // cmp w23, w0
        if (ArmCondition.NE) goto B18;

    B37:
        _ = MasterEventDeckBonus.CharacterId;
        _ = MasterEventDeckBonus.Unit;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B18;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (w8 == 0) goto B50;
        if (x21 != 0) goto B54;
        goto B51;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B92;

    B50:
        UnresolvedCall();
        if (x21 != 0) goto B54;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B57;
        if (x20 != 0) goto B61;
        goto B58;

    B57:
        UnresolvedCall();
        if (x20 != 0) goto B61;

    B58:
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B61:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B94:
        CallConstructor<EventUtility.EventBonusTargets>(/* … */);
        return Result();

    B64:
        UnresolvedCall();
        goto B71;

    B65:
        UnresolvedCall();
        goto B71;

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetEventDeckBonusRate(int eventId, MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterEventDeckBonusList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (x19 == 0) goto B46;
        if (w21 != 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B46;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B46;
        if (x20 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B45;
        if (w8 == 0) goto B35;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        // cmp w8, w9
        if (ArmCondition.NE) goto B28;
        if (x21 == 0) goto B48;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B42;
        if (w8 != 0) goto B29;
        goto B35;

    B28:
        if (w8 == 0) goto B35;

    B29:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B47;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B42;
        if (w8 != 0) goto B14;
        goto B35;

    B34:
        if (w8 != 0) goto B14;

    B35:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.NE) goto B14;
        // cmp w23, #1
        if (ArmCondition.NE) goto B43;
        EventUtility.GetVirtualSingerEventBonus(/* … */);
        goto B43;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B62:
        // cmp w23, #1
        if (ArmCondition.NE) goto B64;
        EventUtility.GetVirtualSingerEventBonus(/* … */);
        goto B64;

    B42:

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        return Result();

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B62;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetEventIconAssetPath(MasterEvent masterEvent, EventUtility.EventIconType iconType, EventUtility.EventIconSize iconSize, Nullable<int> currentCharacterId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterEventItemByEventIdAndCharacterId(/* … */);
        // cmp w22, #1
        if (ArmCondition.EQ) goto B15;
        if (w22 != 0) goto B26;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetEventIconBundleName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleNames.GetCommonEventThumbnailName(/* … */);

    B12:
        if (w19 == 0) goto B27;
        // cmp w19, #1
        if (ArmCondition.NE) goto B31;
        goto B30;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetEventIconBundleName(/* … */);
        if (x23 == 0) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetCommonEventThumbnailName(/* … */);

    B22:
        if (w19 == 0) goto B29;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B28;
        // cmp w19, #1
        if (ArmCondition.NE) goto B31;
        goto B30;

    B26:
        goto B31;

    B27:
        goto B30;

    B28:
        goto B30;

    B29:

    B30:

    B31:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B32:
        UnresolvedCall();
    }

    public static string GetEventNameByEventStoryEpisodeId(int eventStoryEpisodeId)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B31;
        return Result();

    B9:
        UnresolvedCall();
        goto B12;

    B11:
        UnresolvedCall();

    B12:
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B14:
        if (w8 == 0) goto B29;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B31:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B33:
        if (w8 == 0) goto B22;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        goto B26;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B24:
        UnresolvedCall();
    }

    public static int[] GetEventRelatedMusics(int eventId)
    {
        // Generated implementations: 2, 48 bytes total.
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
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterEventMusics(/* … */);
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B8;
        if (w9 == 0) goto B25;
        if (x19 != 0) goto B29;
        goto B26;

    B8:
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if (x19 != 0) goto B29;

    B26:
        if (w10 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();
    }

    public static EventUtility.EventState GetEventState(MasterEvent master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B37;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 == 0) goto B8;
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 != 0) goto B9;
        goto B13;

    B8:
        UnresolvedCall();
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (w8 == 0) goto B12;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        if (w8 == 0) goto B16;
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 != 0) goto B17;
        goto B21;

    B16:
        UnresolvedCall();
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (w8 == 0) goto B20;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B21:
        if (w8 == 0) goto B24;
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 != 0) goto B25;
        goto B29;

    B24:
        UnresolvedCall();
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B29;

    B25:
        if (w8 == 0) goto B28;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B27:
        return Result();

    B28:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B29:
        if (w8 == 0) goto B32;
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 != 0) goto B33;
        goto B37;

    B32:
        UnresolvedCall();
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B37;

    B33:
        if (w8 == 0) goto B36;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B35:
        return Result();

    B36:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B37:
        return Result();
    }

    private static List<string> GetEventStoryAssetBundleNames(int eventId = 0)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetFinishedAndCurrentMasterEvents(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B31;
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B9;

    B34:
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        UnresolvedCall();

    B35:
        // cmp x26, x8
        if (ArmCondition.GE) goto B28;

    B9:
        if (w19 == 0) goto B12;
        if (x22 == 0) goto B31;
        // cmp w8, w19
        if (ArmCondition.NE) goto B35;

    B12:
        EventUtility.GetNeedsAbList(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x22 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 == 0) goto B31;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B31;
        if (w9 != 0) goto B34;
        UnresolvedCall();
        goto B34;

    B20:
        if (w19 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B23:
        if (x0 == 0) goto B31;
        // cmp w9, w19
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B23;
        goto B28;

    B27:
        // cmp w8, #1
        if (ArmCondition.GE) goto B29;

    B28:
        return Result();

    B29:

    B30:
        EventUtility.GetNeedsAbList(/* … */);

    B31:
        UnresolvedCall();
    }

    public static Sprite GetIconSprite(MasterEvent masterEvent, EventUtility.EventIconType iconType, EventUtility.EventIconSize iconSize, Nullable<int> currentCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        // cmp w0, #0
        EventUtility.GetEventIconAssetPath(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.DisposeImmediate(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static Texture GetIconTexture(MasterEvent masterEvent, EventUtility.EventIconType iconType, EventUtility.EventIconSize iconSize, Nullable<int> currentCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        // cmp w0, #0
        EventUtility.GetEventIconAssetPath(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.DisposeImmediate(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static void GetIconTextureLoader(MasterEvent masterEvent, UITextureLoader textureLoader, EventUtility.EventIconType iconType, EventUtility.EventIconSize iconSize, Nullable<int> currentCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        // cmp w0, #0
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        EventUtility.GetEventIconAssetPath(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B8:
        UnresolvedCall();
    }

    public static string GetInheritLimitEndString(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.ToString(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        return Result();
    }

    public static string GetInheritLimitStartDialogMessageBody(InheritLimitDetail data)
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
        if (x19 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterEvent(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        WorldBloomChapterUtility.GetChapterByEventIdAndGameCharacterId(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B49;
        UnresolvedCall();
        if (x21 == 0) goto B49;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B11:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B17:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        EventUtility.GetInheritLimitEndString(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B20:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B23:
        // cmp w8, #4
        if (ArmCondition.LS) goto B48;
        goto B44;

    B25:
        return Result();

    B26:
        if (x0 == 0) goto B49;
        // cmp w9, #4
        if (ArmCondition.NE) goto B45;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B49;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B33:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B36:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        EventUtility.GetInheritLimitEndString(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B39:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B42:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;

    B44:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        WordingManager.Get(/* … */);
        EventUtility.GetInheritLimitEndString(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetLeaderEventBonus(int eventId, MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetEventLeaderBonusRate);

    B5:
        UnresolvedCall();
    }

    public static MasterEvent GetMasterEventInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterEvents(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B60;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B6;

    B60:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B44;

    B62:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B11:
        goto B13;

    B12:
        if (x19 == 0) goto B44;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x19 == 0) goto B46;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B45;
        // cmp x8, x0
        if (ArmCondition.GT) goto B12;
        // cmp x0, x8
        if (ArmCondition.GE) goto B12;
        if (x21 != 0) goto B35;
        goto B42;

    B34:
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B49;
        return Result();

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterEvent GetMasterEventOnlyComponentDisplayInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterEvents(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B60;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B6;

    B60:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B44;

    B62:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B11:
        goto B13;

    B12:
        if (x19 == 0) goto B44;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x19 == 0) goto B46;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B45;
        // cmp x8, x0
        if (ArmCondition.GT) goto B12;
        // cmp x0, x8
        if (ArmCondition.GE) goto B12;
        if (x21 != 0) goto B35;
        goto B42;

    B34:
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B49;
        return Result();

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterEvent GetMasterEventStandbyScreenDisplayInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterEvents(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B61;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B6;

    B61:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B44;

    B63:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B11:
        goto B13;

    B12:
        if (x19 == 0) goto B44;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x19 == 0) goto B46;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B45;
        // cmp x9, #0
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x23, x0
        if (ArmCondition.GT) goto B12;
        // cmp x0, x8
        if (ArmCondition.GE) goto B12;
        if (x21 != 0) goto B35;
        goto B42;

    B34:
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B49;
        return Result();

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetMasterRankEventBonus(UserCard userCard, MasterCard masterCard)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass93_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEventRarityBonusRate(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static List<string> GetNeedsAbList(MasterEvent master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        EventUtility.ConvertEventSoundBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public static void GetNextEpisodeTextFrom(MasterEvent eventData, out bool isExistsNextEpisode, out int nextEpisodeNo, out int remainPoint, out DateTime nextReleaseDate)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B69;
        if (w8 == 0) goto B9;
        if (x25 == 0) goto B10;

    B7:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B88;
        goto B75;

    B9:
        UnresolvedCall();
        if (x25 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B75;

    B88:
        if (x9 == 0) goto B89;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B89:
        UnresolvedCall();
        goto B90;

    B18:

    B90:
        CallIndirect(x9);

    B20:
        if (x24 == 0) goto B70;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x24 == 0) goto B71;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B73;
        if (x0 == 0) goto B72;
        UserDataManager.GetReleaseCondition(/* … */);
        if (x0 != 0) goto B20;
        if (x26 != 0) goto B41;
        goto B48;

    B40:
        if (x26 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x25 != 0) goto B76;
        // cmp w27, #6
        if (ArmCondition.EQ) goto B51;
        if (w27 != 0) goto B69;

    B51:
        if (x24 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        UserDataManager.GetUserEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B75;
        if (x25 == 0) goto B57;
        goto B58;

    B57:

    B58:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B69;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B65;
        goto B66;

    B91:
        if ((w9 & (1UL << 0)) != 0) goto B66;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        WorldBloomChapterUtility.GetChapterByEventIdAndGameCharacterId(/* … */);
        if (x0 == 0) goto B68;
        _ = ApiData.MasterWorldBloom.ChapterStartAt;

    B68:

    B69:
        return;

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

    B76:
        UnresolvedCall();
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B41;
        goto B48;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterReleaseCondition GetNotReleasedEventMusic(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterEventMusics(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B20;
        UserDataManager.GetReleaseCondition(/* … */);
        if (x0 != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        goto B17;

    B16:

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        goto B23;

    B20:
        UnresolvedCall();
        goto B23;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Dictionary<int, MasterEventExchangeSummary> GetOpenedMasterEventExchangeSummaryMap()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterEventExchangeSummaryMap(/* … */);
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x19 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B19:
        goto B21;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Nullable<int> GetOwnCheerfulCarnivalTeamId(MasterEvent masterEvent)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass37_0>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static string GetRankingStatusText(MasterEvent masterEvent, UserRanking[] rankings, UserRankingStatus rankingStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        EventUtility.GetEventState(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B33;

    B6:
        if (x21 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        UserDataManager.GetUserEvent(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, #0
        if (ArmCondition.LE) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B21;
        // cmp w20, #2
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B32;

    B31:
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:

    B32:

    B33:
        TailCall(Sekai.WordingManager.Get);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B25:
        if (w8 != 0) goto B19;
        goto B18;

    B27:
        UnresolvedCall();
    }

    public static List<string> GetRequireAssetBundleNamesFrom(MasterEvent eventData)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        EventUtility.ConvertEventSoundBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventSlideBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetEventStoryEpisodeImageName(/* … */);
        UnresolvedCall();
        MasterEvent.HasVirtualLive(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B13;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B13;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetVirtualLiveBannerBundleName(/* … */);
        UnresolvedCall();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetResultCharacterAssetNames(MasterEvent master, Nullable<int> chapterNo)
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
        if (x19 == 0) goto B15;
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetEventScreenBundleName(/* … */);

    B11:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B11;

    B15:
        UnresolvedCall();
    }

    public static Texture2D GetTeamFlagTexture(UserCheerfulCarnival data, out AssetLoader assetLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        EventUtility.GetCheerfulCarnivalTeamFlagAssetPathInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x21 == 0) goto B7;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public static Texture2D GetTeamFlagTexture(int eventId, int teamId, out AssetLoader assetLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass15_0>(/* … */);
        if (x22 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B12;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x20 == 0) goto B12;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B12;
        if (x19 == 0) goto B12;
        UnresolvedCall();
        CallIndirect(x8);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static AssetLoader GetTeamFlagTextureLoader(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.AssetManager.LoadAssetBundle);

    B8:
        UnresolvedCall();
    }

    public static string GetTeamFlagTextureName(int eventId, int teamId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass17_0>(/* … */);
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public static UniTask<APICore<EmptyRequest, GetUserTeamMemberCountResponce>> GetTeamMemberCountRequestAsync(MasterEvent eventData)
    {
        // Async MoveNext: 1404 bytes, 69 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.GetUserTeamMemberCountAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string GetTotalPowerLimitCautionText(int upperTotalPowerLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetTutorialSlideBundleName(MasterEvent masterEvent, MasterRuleSlide masterRuleSlide)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(System.String.Format);

    B3:
        UnresolvedCall();
    }

    private static List<string> GetUnitStoryAssetBundleNames(int id = 0)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterUnitStoryEpisodeGroupAll(/* … */);
        if (x0 == 0) goto B30;
        if (x19 == 0) goto B14;
        if (w20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B10;

    B8:
        AssetBundleNames.GetUnitStoryScreenImageName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryBGMAssetBundleName(/* … */);
        UnresolvedCall();

    B36:
        // cmp w24, w8
        if (ArmCondition.GE) goto B28;

    B10:
        if (x27 == 0) goto B30;
        // cmp w9, w20
        if (ArmCondition.NE) goto B36;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B14:
        if (w20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B37:
        if (x9 == 0) goto B30;
        // cmp w10, w20
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B37;
        goto B28;

    B21:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B24;

    B23:
        AssetBundleNames.GetUnitStoryScreenImageName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryBGMAssetBundleName(/* … */);
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.GE) goto B28;

    B24:
        if (x26 == 0) goto B30;
        if (w8 != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B27:
        // cmp w8, #1
        if (ArmCondition.GE) goto B40;

    B28:
        return Result();

    B40:
        if (x9 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetUnitStoryScreenImageName(/* … */);
        UnresolvedCall();
    }

    public static UserEventItem GetUserEventItemFrom(MasterEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserDataManager.GetUserEventItem);

    B5:
        UnresolvedCall();
    }

    public static int GetUserEventPoint(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserEvent(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static UniTask<APICore<EmptyRequest, GetUserTeamPointResponce>> GetUserTeamPointsRequestAsync(int eventId, CancellationToken token)
    {
        // Async MoveNext: 1388 bytes, 66 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.GetUserTeamPointAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static float GetVirtualSingerEventBonus(List<MasterEventDeckBonus> masterEventDeckBonusList, MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B18;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B5;
        if (w0 == 0) goto B5;
        if (w8 != 0) goto B5;
        CharacterUtility.ParseGameCharacterUnitIdOf(/* … */);
        // cmp w8, w0
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        goto B30;

    B18:

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B19;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        goto B35;

    B29:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasUnreadEpisode(MasterEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B9;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        UserDataManager.GetUserEventEpisodeStatus(/* … */);
        if (x0 == 0) goto B8;
        _ = UserEventEpisodeStatus.Status;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B8;
        _ = UserEventEpisodeStatus.Status;
        if (w0 == 0) goto B8;

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool IsAllReleasedEpisode(MasterEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B9;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B25;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w21, w8
        if (ArmCondition.HS) goto B20;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UserDataManager.GetUserEventEpisodeStatus(/* … */);
        if (x0 == 0) goto B19;
        _ = UserEventEpisodeStatus.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B8;
        _ = UserEventEpisodeStatus.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B8;

    B17:
        return Result();

    B24:
        return Result();

    B25:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public static bool IsAvailableTeamChange(MasterEvent masterEvent)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass44_0>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalSummaryFrom(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.IsPassedCurrentTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B13;

    B11:
        goto B13;

    B12:

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B19:
        goto B32;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w20, #0

    B32:

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public static bool IsCheerfulCarnival(MasterEvent data)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #2

    B2:
        return Result();
    }

    public static bool IsDeckEventBonusOverMemberCountLimit(MasterEvent masterEvent, List<MasterCard> masterCards, int cardId, int deckId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B11;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEventCardBonusLimit(/* … */);
        if (x0 == 0) goto B10;
        EventUtility.GetEventBonusCardIds(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, w23
        if (ArmCondition.NE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static bool IsParticipatedCheerfulCarnival(MasterEvent eventData)
    {
        // Generated implementations: 2, 96 bytes total.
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
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass36_0>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B14;
        // cmp w8, #2
        // ccmp x21, #0, #4, eq
        if (ArmCondition.NE) goto B9;

    B8:
        return Result();

    B9:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        EventUtility.TryGetCheerfulCarnivalTeams(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static bool IsPlayableEvent(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (w8 == 0) goto B6;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B5;

    B7:
        // cmp x0, x8
        return Result();
    }

    public static bool IsReadedCheerfulCarnivalTutorialStroy()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B8;

    B5:
        if (x19 == 0) goto B11;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    public static bool IsSkillScoreUpLimitEventInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B7;
        EventUtility.GetEventState(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        // cmp x0, #0

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsVisibleEventRelatedMusicInfo(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetEventRelatedMusics(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B8:
        return Result();

    B9:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B10:
        UnresolvedCall();
    }

    public static UniTask<APICore<PutUserJoinTeamRequest, PutUserJoinTeamResponse>> JoinTeamRequestAsync(int teamId)
    {
        // Async MoveNext: 1384 bytes, 66 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.PutUserJoinTeamAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo, Object holdObject)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass108_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B6:
        UnresolvedCall();
    }

    private static void OnDownloadFinish(AssetBundleManager.DownloadInfo downloadInfo, Object holdObject, int eventStoryId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.ShowBackground(/* … */);
        TailCall(Sekai.EventUtility.CallEventStory);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static Common2ButtonDialog OpenSelectableDialog(EventUtility.SelectableDialogype type, Action onClickDecide, Action onClickCancel)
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
        if (w21 == 0) goto B7;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B7:
        if (w8 != 0) goto B5;
        goto B4;

    B9:
        UnresolvedCall();
    }

    public static void PlayCheerfulCarnivalTutorialStory(Action onStart, Action onFinished)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass85_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B6:
        UnresolvedCall();
    }

    public static void PlayCheerfulCarnivalTutorialStoryIfUnread(Object lockScreen, Action onFinishStory, Action onFinishedTransition, bool playOnFinishededAreaBgm, BehaviourType behaviourType)
    {
        // Generated implementations: 3, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass84_0>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        EventUtility.IsReadedCheerfulCarnivalTutorialStroy(/* … */);
        if (w0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B19;
        OutGameController.PlayBgm(/* … */);

    B9:
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B18;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.DisableTapScreen(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.PlayCheerfulCarnivalTutorialStory);

    B19:
        UnresolvedCall();
    }

    public static UniTask<APICore<PostUserCheerfulCarnivalResultRewardRequest, PostUserCheerfulCarnivalResultRewardResponse>> PostUserCheerfulCarnivalResultRewardAsync(int eventId, CancellationToken token)
    {
        // Async MoveNext: 1388 bytes, 66 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.PostUserCheerfulCarnivalResultRewardAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void RemoveCheerfulCarnivalAnnounce()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static UniTask SafeDownloadCheerfulCarnivalMinimumRequiredBundles(Object commandObject, MasterEvent targetEvent)
    {
        // Async MoveNext: 1756 bytes, 103 blocks, 38 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.EventUtility.GetCheerfulCarnivalMinimumRequiredBundleNamesFrom x1
        // Async call: Sekai.EventUtility.IsCheerfulCarnival x1
        // Async call: Sekai.EventUtility.IsPlayableEvent x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static ScreenLayerCheerfulCarnivalAnnounce ShowCheerfulCarnivalAnnounce()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.AddScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.GetLayerComponent<object>);

    B15:
        UnresolvedCall();
    }

    public static void ShowInheritLimitStartDialog(int eventId, Action onFinisied)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        InheritLimitData.Get(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        DialogBase.ChangeWindowSize(/* … */);
        EventUtility.GetInheritLimitStartDialogMessageBody(/* … */);
        TailCall(Sekai.Common1ButtonDialog.SetMessageBodyText);

    B8:
        if (x19 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public static void ShowNotEnoughClearUserDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass81_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowNotPlayableEventDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass75_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowRetryLiveDialog(Action onOk, Action onCancel)
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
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

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass74_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowStartCheerfulCarnivalAnnounceDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass76_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowTutorialSlide(MasterEvent masterEvent, string type, Action onFinish, Action onStartDownloadAssetBundle, Action onFinishDownloadAssetBundle)
    {
        // Async MoveNext: 1616 bytes, 91 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: CP.SystemUtility.SafeCallback x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownload x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.EventUtility.GetTutorialSlideBundleName x1
        // Async call: Sekai.MasterDataManager.GetMasterRuleSlideByType x1
        // Async call: Sekai.TutorialUtility.ShowTutorialSlide x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 4, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public static void ShowWarningCheatUserDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass77_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowWarningNuisanceUserDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass80_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowWarningOtherCheatUserDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass82_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowWarningRankMatchCheatUserDialog(Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass78_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowWarningRankMatchDialog(RankLiveLocalCache.ReportType reportType, Action onOk)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass79_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        RankMatchUtility.ReportTypeWording(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static bool TryChangeTopScreenForEventInSession(bool isWaitExitAnimation = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B9;
        EventUtility.GetMasterEventInSession(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x21 == 0) goto B7;
        // cmp w8, #2

    B7:
        if (x0 == 0) goto B10;
        ScreenManager.ChangeUIScreen(/* … */);

    B9:
        // cmp x20, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool TryCheerfulCarnivalEventFromVirtualLive(MasterVirtualLive virtualLive, out MasterEvent destEvent)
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
        if (x20 == 0) goto B56;
        // cmp w8, #3
        if (ArmCondition.NE) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEvents(/* … */);
        if (x0 == 0) goto B62;
        if (x9 == 0) goto B77;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B8;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B13;
        goto B58;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B58;

    B13:
        goto B15;

    B14:
        if (x21 == 0) goto B58;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if (x21 == 0) goto B60;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B59;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        // cmp w22, w27
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B88;

    B84:
        if (x21 == 0) goto B88;

    B46:
        if (x9 == 0) goto B85;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B48;

    B85:
        UnresolvedCall();
        goto B87;

    B86:

    B87:
        CallIndirect(x8);

    B88:
        if (x20 != 0) goto B63;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B56;
        if (w22 != 0) goto B91;

    B56:
        UnresolvedCall();

    B91:
        return Result();

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B88;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool TryGetCheerfulCarnivalOpponentTeamsInSession(out List<MasterCheerfulCarnivalTeam> opponentTeams)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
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

    B19:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass40_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        EventUtility.GetMasterEventInSession(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        EventUtility.TryGetCheerfulCarnivalTeams(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, #0

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static bool TryGetCheerfulCarnivalOwnDefaulTeamNameInSession(out string teamName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B9;
        System.String.Format(/* … */);
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool TryGetCheerfulCarnivalOwnTeamInSession(out MasterCheerfulCarnivalTeam team)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<EventUtility.<>c__DisplayClass38_0>(/* … */);
        UnresolvedCall();
        EventUtility.GetMasterEventInSession(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        EventUtility.TryGetCheerfulCarnivalTeams(/* … */);
        if (w0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        // cmp x8, #0

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool TryGetCheerfulCarnivalSummaryFrom(MasterEvent eventData, out MasterCheerfulCarnivalSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetCheerfulCarnivalSummary(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B6:
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool TryGetCheerfulCarnivalTeams(MasterEvent eventData, out List<MasterCheerfulCarnivalTeam> teams)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool TryGetReadCheerfulCarnivalTutorialEventId(out int eventId, out BehaviourType readBehaviourType)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B8;

    B5:
        if (x21 != 0) goto B11;
        goto B21;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B21;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        _ = CheerfulCarnival.UserCheerfulCarnivalBehaviours.Type;
        goto B20;

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static bool TryPushTopScreenForEventInSession(bool isWaitExitAnimation = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventStandbyScreenDisplayInSession(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        // cmp w8, #2
        ScreenManager.PushUIScreen(/* … */);

    B7:
        // cmp x20, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool get_CheckExistInSession()
    {
        EventUtility.GetMasterEventInSession(/* … */);
        // cmp x0, #0
        return Result();
    }

    public static bool get_CheckPlayableInSession()
    {
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B2;
        EventUtility.GetEventState(/* … */);
        // cmp w0, #1

    B2:
        return Result();
    }

    public static MasterEvent get_DisplayableWorldBloomEvent()
    {
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x0 == 0) goto B2;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B2:

    B5:
        return Result();
    }

    public static bool get_ExistsDisplayableEvent()
    {
        EventUtility.GetDisplayableMasterEvent(/* … */);
        // cmp x0, #0
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
