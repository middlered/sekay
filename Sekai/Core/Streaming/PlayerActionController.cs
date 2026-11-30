// Sekai.Core.Streaming.PlayerActionController
namespace Sekai.Core.Streaming;

class PlayerActionController
{
    public PlayerActionController()
    {
        TailCall(System.Object..ctor);
    }

    public bool CheckCurrencyCache(VirtualLiveCurrencyType currencyType, int cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B9;
        if (w21 != 0) goto B11;
        if (x8 == 0) goto B23;
        if (ArmCondition.LE) goto B8;
        // cmp w8, w9
        return Result();

    B8:
        return Result();

    B9:
        if (x8 == 0) goto B23;
        // cmp w8, w19
        return Result();

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B17:
        if (w8 == 0) goto B14;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public void OnEmoteAction(int actionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B20;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B18;
        goto B20;

    B17:
        CallIndirect(x8);
        if (x8 == 0) goto B20;

    B18:
        if (x0 == 0) goto B20;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.SetAvatarMotionUsage);

    B20:
        UnresolvedCall();
    }

    public void OnItemAction(int itemId, VirtualLiveCurrencyType currencyType)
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
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x0 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (w8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        MasterDataManager.ExistsVirtualItemRelation(/* … */);
        // cmp w0, #0
        if (x0 == 0) goto B58;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B58;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B58;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B58;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B26;
        goto B58;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B58;

    B26:
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B58;
        _ = Core.Streaming.StreamingLiveController.StageCenterPosition;
        _ = UnityEngine.Transform.forward;
        if (x24 == 0) goto B58;
        Core.Streaming.ResourceAdapter.CalcItemTargetPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if (w8 == 0) goto B54;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        VirtualLiveUtility.GetVirtualItemQuantity(/* … */);
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        Core.Streaming.PlayerActionController.CheckCurrencyCache(/* … */);
        if (w0 == 0) goto B57;
        if (x0 == 0) goto B58;
        _ = Core.Streaming.StreamingLiveController.MultiplayRoom;
        if (x0 == 0) goto B42;
        if (x22 == 0) goto B58;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        SuperVirtualLive.LiveRoomBase.SendItem(/* … */);

    B42:
        if (x8 == 0) goto B58;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B58;
        Core.Streaming.ResourceAdapter.UsePlayerItem(/* … */);
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        Core.Streaming.PlayerActionController.UpdateCurrencyCache(/* … */);
        UnresolvedCall();
        CallConstructor<UsedVirtualItemOrCheerMessage>(/* … */);
        Extensions.VirtualLiveCurrencyTypeExtensions.ToResourceType(/* … */);
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B58;
        UnresolvedCall();
        if (x22 == 0) goto B58;
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        UnresolvedCall();

    B53:
        Core.Streaming.PlayerActionController.UpdateItemHistory(/* … */);
        goto B57;

    B54:
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        ScreenLayerVirtualLiveFrontView.OnRejectedItem(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
    }

    public void OnJumpAction(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B15:
        UnresolvedCall();

    B16:

    B17:
        TailJumpIndirect(x2);
    }

    public void OnMessageAction(int quantity, string message, bool isAnonymous, VirtualLiveCurrencyType currencyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w9, #0
        // ccmp w19, #0, #0, ne
        if (x0 == 0) goto B26;
        Core.Streaming.PlayerActionController.CheckCurrencyCache(/* … */);
        if (w0 == 0) goto B25;
        if ((w21 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        Core.Streaming.StreamingLiveController.UseMessageItem(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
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

    B22:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Core.Streaming.PlayerActionController.UpdateCurrencyCache(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public void OnPenlightColorLeftAction(PenlightColorData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B29;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B29;

    B11:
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
        if (x0 == 0) goto B29;
        _ = Core.Streaming.StreamingLiveController.IsPenlightTalking;
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B29;
        _ = Core.Streaming.StreamingLiveController.MultiplayRoom;
        if (x0 == 0) goto B24;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        StreamingLive.LiveRoom.SendPenlightColor(/* … */);

    B24:
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B29;
        Core.VirtualLive.VirtualLiveLogManager.SetPenlightColorChangeUsage(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void OnPenlightColorRightAction(PenlightColorData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B29;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B29;

    B11:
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
        if (x0 == 0) goto B29;
        _ = Core.Streaming.StreamingLiveController.IsPenlightTalking;
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B29;
        _ = Core.Streaming.StreamingLiveController.MultiplayRoom;
        if (x0 == 0) goto B24;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        StreamingLive.LiveRoom.SendPenlightColor(/* … */);

    B24:
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B29;
        Core.VirtualLive.VirtualLiveLogManager.SetPenlightColorChangeUsage(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void OnStampAction(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B20;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B18;
        goto B20;

    B17:
        CallIndirect(x8);
        if (x8 == 0) goto B20;

    B18:
        if (x0 == 0) goto B20;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.SetStampUsage);

    B20:
        UnresolvedCall();
    }

    public void OnStampAction(string stampName, int balloonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B17;

    B14:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B15:
        UnresolvedCall();

    B16:

    B17:
        TailJumpIndirect(x4);
    }

    public void Setup(StreamingLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateCurrencyCache(VirtualLiveCurrencyType currencyType, int cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B10;
        if (w21 != 0) goto B13;
        if (x8 == 0) goto B26;
        if (ArmCondition.GE) goto B21;
        if (ArmCondition.LT) goto B9;

    B9:
        return;

    B10:
        if (x8 == 0) goto B26;
        if (ArmCondition.LT) goto B9;
        return;

    B13:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        if (w8 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B26:
        UnresolvedCall();
    }

    private void UpdateItemHistory(int itemId)
    {
        // Generated implementations: 1, 40 bytes total.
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
        CallConstructor<Core.Streaming.PlayerActionController.<>c__DisplayClass7_0>(/* … */);
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B20;
        if (x9 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B7:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x21 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return;

    B13:
        UnresolvedCall();
        CallConstructor<VirtualLiveHistory>(/* … */);
        if (x21 == 0) goto B20;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        return;

    B20:
        UnresolvedCall();
    }

}
