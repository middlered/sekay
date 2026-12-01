// Sekai.Mysekai.TalkCameraState
namespace Sekai.Mysekai;

class TalkCameraState
{
    static TalkCameraState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public TalkCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraStateBase>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    private Vector3 CalcCenterPos(Transform[] targets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void CameraBetweenCharacterObjectCacheAllRemove()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        Mysekai.FixtureView.SetDither(/* … */);
        Mysekai.FixtureView.SetCullMode(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private float GetStartCameraAngle(List<Transform> targetGameObjects)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B33;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B33:
        // fcmp s9, s11
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B25;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        goto B28;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FieldCamera.UpdateAngle);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B7:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.PlayerAvatarPresenter.SetDitherValue(/* … */);
        Mysekai.TalkCameraState.SetDitherCameraBetweenCharacterObject(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B6:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        Mysekai.FieldCameraStateBase.AddDistance(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // fcmp s1, s2
        if (ArmCondition.EQ) goto B7;
        // fcmp s1, s2
        // fcmp s1, #0.0

    B7:
        // fcmp s3, #0.0
        if (x20 == 0) goto B16;
        // fcmp s8, s2
        if (w8 == 0) goto B11;
        // fcmp s0, s8
        if (ArmCondition.MI) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.PL) goto B14;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:

    B19:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnReceiveEvent(MysekaiEventDataBase mysekaiEventDataBase)
    {
        TailCall(Sekai.Mysekai.TalkCameraState.ShowTalkCamera);
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B14;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.LookAt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B12;
        Mysekai.TalkCameraState.SetPlayerDitherValue(/* … */);

    B12:
        TailCall(Sekai.Mysekai.TalkCameraState.UpdateDitherNearFixtures);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

    private void SetDitherCameraBetweenCharacterObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        Mysekai.FixtureView.SetDither(/* … */);
        Mysekai.FixtureView.SetCullMode(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);

    B17:
        return;

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetPlayerDitherValue()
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
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetDitherValue);

    B8:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x21 == 0) goto B46;
        if (x20 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B17;

    B14:
        if (w8 == 0) goto B35;

    B15:
        System.Math.Pow(/* … */);
        // fcmp s1, s0

    B16:
        // cmp w23, w8
        if (ArmCondition.GE) goto B36;

    B17:
        _ = UnityEngine.Transform.position;
        // cmp w23, w8
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        // cmp w23, w8
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B54;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B54:
        // fcmp s0, s1
        // fcmp s1, s2
        if (ArmCondition.MI) goto B14;
        // fcmp s1, s2
        if (ArmCondition.GT) goto B14;
        goto B16;

    B35:
        UnresolvedCall();
        goto B15;

    B36:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;
        goto B44;

    B40:
        // cmp w8, #0
        if (ArmCondition.GT) goto B46;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;

    B44:
        Mysekai.PlayerAvatarPresenter.SetDitherValue(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
    }

    private void ShowTalkCamera(MysekaiEventDataBase mysekaiEventDataBase)
    {
        // Generated implementations: 2, 156 bytes total.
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
        if (x20 == 0) goto B69;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B82;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B82;

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B82;

    B12:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Mysekai.TalkCameraState.GetStartCameraAngle(/* … */);
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        // fcmp s0, s9
        // fcmp s1, s2
        // fcmp s1, s0
        if (ArmCondition.LT) goto B22;
        // fcmp s8, s9
        if (ArmCondition.LE) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B22;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        if (x8 == 0) goto B69;
        if (x21 == 0) goto B69;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.GE) goto B71;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B38;
        goto B41;

    B35:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.LT) goto B29;

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if (x21 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B78;

    B76:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Transform.position;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B76;

    B78:
        goto B40;

    B37:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B41;

    B38:
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B69;
        _ = UnityEngine.Transform.position;

    B40:

    B41:
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B69;
        if (x21 == 0) goto B69;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B80;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B46;

    B80:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B60;
        goto B69;

    B50:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B69;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B53:
        if (w8 == 0) goto B67;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        goto B82;

    B81:
        CallIndirect(x9);
        if (x0 == 0) goto B69;

    B60:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        if (x9 == 0) goto B69;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);

    B82:
        return;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B69:
        UnresolvedCall();
    }

    private void UpdateDitherNearFixtures()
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
        if (x20 == 0) goto B65;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B64;

    B9:
        if (x9 == 0) goto B64;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B71;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B74;
        goto B29;

    B74:
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Physics.RaycastNonAlloc(/* … */);
        Mysekai.TalkCameraState.CameraBetweenCharacterObjectCacheAllRemove(/* … */);
        if (w22 == 0) goto B65;
        if (x21 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        goto B76;

    B35:
        UnresolvedCall();

    B36:
        // cmp x23, x8
        if (ArmCondition.GE) goto B65;

    B76:
        _ = UnityEngine.RaycastHit.collider;
        if (w9 == 0) goto B78;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        goto B41;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B41:
        _ = UnityEngine.RaycastHit.distance;
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B65;
        _ = UnityEngine.RaycastHit.transform;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B64;
        _ = UnityEngine.GameObject.layer;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        // cmp w22, w0
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.RaycastHit.transform;
        if (x0 == 0) goto B64;
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        goto B52;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B52:
        _ = UnityEngine.RaycastHit.transform;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B59;
        if (w8 == 0) goto B60;

    B57:
        if (x8 != 0) goto B61;
        goto B64;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B60:
        UnresolvedCall();
        if (x8 == 0) goto B64;

    B61:
        if (x8 == 0) goto B64;
        if (x22 == 0) goto B64;
        // fcmp s0, s14
        // fcmp s0, #0.0
        Mysekai.FixtureView.SetDither(/* … */);
        Mysekai.FixtureView.SetCullMode(/* … */);
        if (x0 != 0) goto B35;

    B64:
        UnresolvedCall();

    B65:
        return;
    }

}
