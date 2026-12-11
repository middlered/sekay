// Sekai.HomeCardMemorialNotificationPresenter
namespace Sekai;

class HomeCardMemorialNotificationPresenter
{
    public HomeCardMemorialNotificationPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void AddNotifiedIds(List<int> notifiedIds, IEnumerable<int> cardMemorializationIds)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        goto B12;

    B11:
        if (x21 == 0) goto B40;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x21 == 0) goto B42;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x20 == 0) goto B41;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x19 == 0) goto B43;
        UnresolvedCall();
        goto B11;

    B30:
        if (x20 == 0) goto B38;

    B31:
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

    B38:
        if (x19 != 0) goto B46;
        return;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CardMemorialNotificationResult CheckNotificationType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B9;
        HomeCardMemorialNotificationPresenter.GetCurrentEventCardMemorializations(/* … */);
        HomeCardMemorialNotificationPresenter.GetDeadlineApproachingCards(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        TailCall(Sekai.HomeCardMemorialNotificationPresenter.CreateResult);

    B6:
        HomeCardMemorialNotificationPresenter.GetMissionUnlockedCards(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        TailCall(Sekai.HomeCardMemorialNotificationPresenter.CreateResult);

    B9:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B11:
        if (w8 == 0) goto B22;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B16:
        if (w8 == 0) goto B26;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B28:
        UnresolvedCall();
    }

    private CardMemorialNotificationResult CreateResult(CardMemorialNotificationType type, IReadOnlyList<MasterCardMemorialization> cardMemorializations)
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
        if (x23 == 0) goto B83;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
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
        if (x0 == 0) goto B76;
        goto B24;

    B23:
        if (x23 == 0) goto B76;

    B24:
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
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x23 == 0) goto B79;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B77;
        if (x0 == 0) goto B78;
        MasterDataManager.GetMasterCard(/* … */);
        if (x1 == 0) goto B23;
        if (x21 == 0) goto B80;
        UnresolvedCall();
        if (x22 == 0) goto B81;
        UnresolvedCall();
        goto B23;

    B44:
        if (x24 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x23 != 0) goto B84;
        if (x21 == 0) goto B83;
        if (w8 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B67;

    B56:
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B58:
        if (w8 == 0) goto B70;

    B59:
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        if (x8 == 0) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B63:
        if (w8 == 0) goto B74;

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B66;

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B63;

    B73:
        UnresolvedCall();
        if (w8 != 0) goto B64;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B65;
        goto B66;

    B76:
        UnresolvedCall();
        goto B82;

    B77:
        UnresolvedCall();
        goto B82;

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();

    B84:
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

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B45;
        goto B52;

    B98:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetBodyMessageKey(CardMemorialNotificationType notificationType)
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
        // cmp w19, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w19, #2
        if (ArmCondition.NE) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    private List<MasterCardMemorialization> GetCurrentEventCardMemorializations(MasterEvent masterEvent)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterCardMemorializationMap(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B23;
        if (x20 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        if (x19 == 0) goto B25;
        UnresolvedCall();
        goto B5;

    B21:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<MasterCardMemorialization> GetDeadlineApproachingCards(MasterEvent masterEvent, IReadOnlyList<MasterCardMemorialization> cardMemorializations)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CardMemorialNotificationLocalData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B50;
        if (x23 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = ClientConfig.Memorial.MemorialDeadlineNoticeStartOffset;
        // cmp w0, #0
        if (x24 == 0) goto B50;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if (x0 == 0) goto B46;
        goto B17;

    B16:
        if (x24 == 0) goto B46;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x24 == 0) goto B47;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        HomeCardMemorialNotificationPresenter.TryGetDeadline(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        // cmp x8, #1
        if (ArmCondition.LT) goto B16;
        // cmp x8, x25
        if (ArmCondition.GT) goto B16;
        if (x19 == 0) goto B48;
        UnresolvedCall();
        goto B16;

    B36:
        if (x21 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x20 != 0) goto B51;
        return Result();

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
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
        if (x21 != 0) goto B37;
        goto B44;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private long GetDeadlineNotificationThresholdMs()
    {
        _ = ClientConfig.Memorial.MemorialDeadlineNoticeStartOffset;
        // cmp w0, #0
        return Result();
    }

    private List<MasterCardMemorialization> GetMissionUnlockedCards(MasterEvent masterEvent, IReadOnlyList<MasterCardMemorialization> cardMemorializations)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B71;
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        CardMemorialNotificationLocalData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B71;
        if (x25 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B71;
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
        if (x0 == 0) goto B66;
        goto B22;

    B21:
        if (x24 == 0) goto B66;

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
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if (x24 == 0) goto B68;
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
        if (x0 == 0) goto B67;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B69;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B21;
        if (x21 == 0) goto B50;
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
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B50:
        if (x22 == 0) goto B70;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x23 == 0) goto B72;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B73;
        UnresolvedCall();
        goto B21;

    B56:
        if (x21 == 0) goto B64;

    B57:
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);

    B64:
        if (x20 != 0) goto B75;

    B65:
        return Result();

    B66:
        UnresolvedCall();
        goto B74;

    B67:
        UnresolvedCall();
        goto B74;

    B68:
        UnresolvedCall();
        goto B74;

    B69:
        UnresolvedCall();
        goto B74;

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B57;
        goto B64;

    B94:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void MarkAsNotified(IEnumerable<int> cardMemorializationIds)
    {
        CardMemorialNotificationLocalData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        HomeCardMemorialNotificationPresenter.AddNotifiedIds(/* … */);
        TailCall(Sekai.CardMemorialNotificationLocalData.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    private void MarkDeadlineAsNotified(IEnumerable<int> cardMemorializationIds)
    {
        CardMemorialNotificationLocalData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        HomeCardMemorialNotificationPresenter.AddNotifiedIds(/* … */);
        TailCall(Sekai.CardMemorialNotificationLocalData.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public UniTask<bool> ShowNotificationDialogAsync()
    {
        // Async MoveNext: 1620 bytes, 90 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CardMemorialMissionPeriodNoticeDialog.Setup x1
        // Async call: Sekai.CardMemorialNotificationLocalData.LoadFromStorage x2
        // Async call: Sekai.CardMemorialNotificationLocalData.SaveToStorage x2
        // Async call: Sekai.HomeCardMemorialNotificationPresenter.AddNotifiedIds x2
        // Async call: Sekai.HomeCardMemorialNotificationPresenter.CheckNotificationType x1
        // Async call: Sekai.HomeCardMemorialNotificationPresenter.GetBodyMessageKey x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    private void TransitionToCardMemorialTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private bool TryGetDeadline(MasterCardMemorialization master, MasterEvent masterEvent, HashSet<int> notifiedDeadlineIds, long currentTime, out long deadline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B20;
        if (w8 == 0) goto B6;
        TimeUtility.IsPassedTime(/* … */);
        if (w0 != 0) goto B7;
        goto B19;

    B6:
        UnresolvedCall();
        TimeUtility.IsPassedTime(/* … */);
        if (w0 == 0) goto B19;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B19;
        if (x23 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return Result();

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        if (x0 == 0) goto B19;
        HomeCardMemorialNotificationPresenter.TryGetIncompleteTermMission(/* … */);
        if (w0 == 0) goto B19;
        CardMemorialUtility.GetMissionDeadline(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private bool TryGetIncompleteTermMission(int cardId, MasterCardMemorializationMission[] missions, MasterEvent masterEvent, long currentTime, out MasterCardMemorializationMission targetMission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B6;

    B5:
        // cmp w28, w8
        if (ArmCondition.GE) goto B18;

    B6:
        if (x24 == 0) goto B19;
        ApiData.MasterCardMemorializationMission.HasTermLimited(/* … */);
        if (w0 == 0) goto B5;
        CardMemorialUtility.IsMissionCompleted(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        CardMemorialUtility.GetMissionDeadline(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B15;
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B16;

    B15:
        UnresolvedCall();
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B16:
        _ = ApiData.MasterCardMemorializationMission.MissionType;
        // cmp x26, #0
        // cmp x27, #0
        // cmp w0, #1
        // cmp w0, #2
        goto B5;

    B17:

    B18:
        // cmp x27, #0
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B19:
        UnresolvedCall();
    }

}
