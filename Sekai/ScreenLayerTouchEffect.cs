// Sekai.ScreenLayerTouchEffect
namespace Sekai;

class ScreenLayerTouchEffect
{
    static ScreenLayerTouchEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public ScreenLayerTouchEffect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private bool CountLongTap(int fingerId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.TouchEffect.CountLongTap(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void EndAllEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x21 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B25;
        UI.TouchEffect.StopTapEffect(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x21 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B14:
        if (x0 == 0) goto B25;
        UI.TouchEffect.EndFollowEffect(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B14;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x19 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B25;
        UI.TouchEffect.EndLongTapEffect(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B22;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void EndAllFlollowEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UI.TouchEffect.EndFollowEffect(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void EndAllLongTapEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UI.TouchEffect.EndLongTapEffect(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void EndAllTapEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UI.TouchEffect.StopTapEffect(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void EndFollowEffect(int fingerId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.TouchEffect.EndFollowEffect(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void EndLongTapEffect(int fingerId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.TouchEffect.EndLongTapEffect(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void EndTapEffect(int fingerId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w19
        if (ArmCondition.LE) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.TouchEffect.StopTapEffect(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        TailCall(Sekai.ScreenLayerTouchEffect.EndAllEffect);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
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

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetUICamera(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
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

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayTapEffect(int fingerId, Vector3 screenPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B14;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x21 == 0) goto B14;
        UI.TouchEffect.PlayTapEffect(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B12;

    B10:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        if (x8 == 0) goto B14;
        CP.MathUtility.Wrap(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void SetDefaultLayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        TailCall(Sekai.Extensions.GameObjectExtensions.SetLayer);
    }

    public void SetEffectLayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        TailCall(Sekai.Extensions.GameObjectExtensions.SetLayer);
    }

    private void StartFollowEffect(int fingerId, Vector3 screenPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x19 == 0) goto B9;
        UI.TouchEffect.StartFollowEffect(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void StartLongTapEffect(int fingerId, Vector3 screenPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x19 == 0) goto B9;
        UI.TouchEffect.StartLongTapEffect(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        _ = UnityEngine.Input.touchCount;
        if (x8 == 0) goto B20;
        // cmp w0, w8
        // cmp w22, #1
        if (ArmCondition.LT) goto B19;
        goto B10;

    B9:
        _ = UnityEngine.Touch.fingerId;
        ScreenLayerTouchEffect.EndLongTapEffect(/* … */);
        // cmp w22, w20
        if (ArmCondition.EQ) goto B19;

    B10:
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.phase;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        if (w0 != 0) goto B16;
        _ = UnityEngine.Touch.fingerId;
        _ = UnityEngine.Touch.position;
        ScreenLayerTouchEffect.PlayTapEffect(/* … */);
        _ = UnityEngine.Touch.phase;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;
        goto B17;

    B14:
        _ = UnityEngine.Touch.fingerId;
        _ = UnityEngine.Touch.position;
        ScreenLayerTouchEffect.StartFollowEffect(/* … */);
        _ = UnityEngine.Touch.phase;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;
        goto B17;

    B16:
        _ = UnityEngine.Touch.fingerId;
        ScreenLayerTouchEffect.EndFollowEffect(/* … */);
        _ = UnityEngine.Touch.phase;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;

    B17:
        _ = UnityEngine.Touch.fingerId;
        ScreenLayerTouchEffect.CountLongTap(/* … */);
        if (w0 == 0) goto B9;
        _ = UnityEngine.Touch.fingerId;
        _ = UnityEngine.Touch.position;
        ScreenLayerTouchEffect.StartLongTapEffect(/* … */);
        // cmp w22, w20
        if (ArmCondition.NE) goto B10;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

}
