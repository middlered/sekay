// Sekai.ScreenLayerPrivateRoomJoin
namespace Sekai;

class ScreenLayerPrivateRoomJoin
{
    public ScreenLayerPrivateRoomJoin()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.Awake(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B12:
        UnresolvedCall();
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B26;
        // cmp x9, x1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;
        goto B25;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B12:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B22;
        if (x19 == 0) goto B25;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B22:
        return;

    B23:
        CallIndirect(x8);
        if (w8 != 0) goto B20;
        goto B19;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayer.ScreenBootDone(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void OnClickBackspace()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (ArmCondition.LT) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        // cmp w9, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B10;
        // cmp w20, #0

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickClose()
    {
        TailCall(Sekai.ScreenLayerPrivateRoomJoin.Close);
    }

    private void OnClickJoin()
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
        // cmp w8, w9
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x20 == 0) goto B19;

    B6:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        System.Text.StringBuilder.Append(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B9:
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        System.Int32.TryParse(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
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

    B18:
        return;

    B19:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        CallIndirect(x9);
        UnresolvedCall();
    }

    public void OnClickNumberPad(int number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #9
        if (ArmCondition.LS) goto B4;
        TailCall(Sekai.ScreenLayerPrivateRoomJoin.Reset);

    B4:
        // cmp w1, w8
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        // cmp w8, w9
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B12;
        // cmp w20, #0

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFailed(ErrorReason errorReason)
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    private void OnJoinRoom()
    {
        TailCall(Sekai.ScreenLayerPrivateRoomJoin.Close);
    }

    private void OnProgress(IRoomIdJoinable.ProgressReason reason)
    {
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private int PrivateNumberToInt(string privateNumber)
    {
        System.Int32.TryParse(/* … */);
        return Result();
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B18;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B18;
        // cmp w20, #0
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(ScreenLayerPrivateRoomJoin.Type type)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B10;
        if (w20 == 0) goto B11;
        if (w8 == 0) goto B13;

    B6:
        if (x21 == 0) goto B14;

    B7:
        if (x20 != 0) goto B17;
        goto B32;

    B10:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.CheerfulCarnivalPrivateRoomJoiner>(/* … */);
        goto B12;

    B9:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.VirtualLivePrivateRoomJoiner>(/* … */);
        goto B12;

    B11:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLivePrivateRoomJoiner>(/* … */);

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B19:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B19;

    B23:
        ScreenLayerPrivateRoomJoin.Reset(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B30;
        // cmp x9, x1
        if (ArmCondition.NE) goto B29;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B31;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();
    }

    private void UpdateBackSpaceKey()
    {
        if (x0 == 0) goto B3;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B3;
        // cmp w20, #0
        return;

    B3:
        UnresolvedCall();
    }

    private void UpdateJoinButton()
    {
        if (x0 == 0) goto B5;
        // cmp w8, w9
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
