// Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas
namespace Sekai.Core.Streaming;

class StreamingLiveCheerMessageCanvas
{
    public StreamingLiveCheerMessageCanvas()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // cmp w8, #4
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private float GetBalloonScale()
    {
        return Result();
    }

    private int GetCandidateGrids(int yIndex, Vector3 toStageVector, float minAngle, float maxAngle)
    {
        // cmp w1, #4
        if (ArmCondition.HI) goto B23;
        if (x8 == 0) goto B25;
        // cmp w9, w1
        if (ArmCondition.LS) goto B36;
        if (x24 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B7;

    B28:
        UnresolvedCall();

    B6:
        // cmp w25, w8
        if (ArmCondition.GE) goto B24;

    B7:
        if (x23 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B6;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        // fcmp s0, s9
        if (ArmCondition.HI) goto B6;
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        // cmp w20, w8
        if (ArmCondition.LO) goto B28;

    B36:
        UnresolvedCall();

    B23:

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterVirtualLiveCheerMessage GetMasterFromIndex(int index)
    {
        if ((w1 & (1UL << 31)) != 0) goto B7;
        if (x8 == 0) goto B8;
        // cmp w9, w1
        if (ArmCondition.LE) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private MasterVirtualLiveCheerMessage GetMasterFromQuantity(int quantity, CheerMessageResourceType resourceType)
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private float GetPlayerDistance()
    {
        return Result();
    }

    public StreamingLiveMessageBalloon GetUsableBalloon(MasterVirtualLiveCheerMessage master, int quantity, bool isMine)
    {
        // Generated implementations: 3, 112 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B26;
        if (w22 == 0) goto B7;
        if (x21 == 0) goto B26;
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B26;
        Core.Streaming.StreamingLiveMessageBalloon.Initialize(/* … */);

    B28:
        return Result();

    B7:
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B30;
        if (x1 != 0) goto B32;
        goto B13;

    B30:
        UnresolvedCall();
        if (x1 != 0) goto B32;

    B13:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x1 != 0) goto B36;
        goto B21;

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B36;

    B21:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public void OnTapBalloon(Vector2 pointerPos)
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
        if (x0 == 0) goto B137;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B137;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B131;
        if ((w9 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B150:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B134;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B14;

    B13:

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B151:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B73;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B76;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B74;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B77;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B78;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();

    B156:
        if (x0 == 0) goto B158;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B158:
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B13;

    B31:
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B87;
        if (x0 == 0) goto B85;
        _ = UnityEngine.Camera.pixelRect;
        _ = UnityEngine.Screen.height;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B86;
        _ = UnityEngine.Camera.pixelRect;
        UnresolvedCall();
        if (x24 == 0) goto B79;
        // cmp x9, x8
        if (ArmCondition.NE) goto B79;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x22 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B42:
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B72;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B42;

    B48:
        if (w8 == 0) goto B88;
        // fcmp s0, s9
        if (ArmCondition.HI) goto B60;
        // fcmp s0, s8
        if (ArmCondition.HI) goto B60;
        // cmp w8, #2
        if (ArmCondition.LS) goto B90;
        // fcmp s0, s9
        if (ArmCondition.LT) goto B60;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B66;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x0 == 0) goto B64;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B64:
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B13;

    B66:
        Core.Streaming.StreamingLiveMessageBalloon.OnClick(/* … */);
        goto B14;

    B67:

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B5;
        goto B135;

    B70:
        UnresolvedCall();
        goto B136;

    B71:
        UnresolvedCall();
        goto B136;

    B72:
        UnresolvedCall();
        goto B136;

    B73:
        UnresolvedCall();
        goto B136;

    B74:
        UnresolvedCall();
        goto B136;

    B75:
        UnresolvedCall();
        goto B136;

    B76:
        UnresolvedCall();
        goto B136;

    B77:
        UnresolvedCall();
        goto B136;

    B78:
        UnresolvedCall();
        goto B136;

    B79:
        UnresolvedCall();
        goto B136;

    B80:
        UnresolvedCall();
        goto B136;

    B81:
        UnresolvedCall();
        goto B136;

    B82:
        UnresolvedCall();
        goto B136;

    B83:
        UnresolvedCall();
        goto B136;

    B84:
        UnresolvedCall();
        goto B136;

    B85:
        UnresolvedCall();
        goto B136;

    B86:
        UnresolvedCall();
        goto B136;

    B87:
        UnresolvedCall();
        goto B136;

    B88:
        UnresolvedCall();
        goto B136;

    B89:
        UnresolvedCall();
        goto B136;

    B90:
        UnresolvedCall();
        goto B136;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B129:
        // cmp w21, #1
        if (ArmCondition.NE) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        goto B68;

    B131:

    B132:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B138;
        return;

    B134:
        UnresolvedCall();
        goto B136;

    B135:
        UnresolvedCall();

    B136:

    B137:
        UnresolvedCall();

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.NE) goto B142;

    B140:
        UnresolvedCall();
        UnresolvedCall();
        goto B132;

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;

    B147:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B140;
        goto B142;
    }

    public void ResumeAllBalloonTween()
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
        if (x0 == 0) goto B46;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B25;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B25:
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B13;

    B27:

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B5;
        goto B44;

    B30:
        UnresolvedCall();
        goto B45;

    B31:
        UnresolvedCall();
        goto B45;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        goto B28;

    B38:

    B39:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B47;
        return;

    B41:

    B42:
        UnresolvedCall();
        goto B53;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B42;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B7;

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B34;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B53;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterVirtualLiveCheerMessageDisplayLimit(/* … */);
        if (x0 == 0) goto B53;
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.LE) goto B65;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B67;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B67;
        // cmp w8, #4
        if (ArmCondition.NE) goto B68;
        goto B67;

    B65:
        if (w8 == 0) goto B67;
        // cmp w8, #1
        if (ArmCondition.NE) goto B68;

    B67:

    B68:
        // cmp w28, #1
        if (ArmCondition.LT) goto B6;

    B20:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B53;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x25 == 0) goto B53;
        if (w8 == 0) goto B54;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        UnresolvedCall();
        if (ArmCondition.NE) goto B20;
        goto B6;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        goto B36;

    B35:
        // cmp x26, #5
        if (ArmCondition.EQ) goto B52;

    B36:
        if (x8 == 0) goto B53;
        // cmp x26, x9
        if (ArmCondition.HS) goto B54;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        if (x21 == 0) goto B53;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B42:
        // cmp x26, x8
        if (ArmCondition.HS) goto B54;
        UnresolvedCall();
        // cmp w22, w24
        // cmp w22, #1
        if (ArmCondition.LT) goto B35;

    B45:
        // tst x26, #1
        UnresolvedCall();
        if (x8 == 0) goto B53;
        // cmp x26, x9
        if (ArmCondition.HS) goto B54;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        // cmp x28, x8
        if (ArmCondition.HS) goto B54;
        UnresolvedCall();
        // cmp x22, x28
        if (ArmCondition.NE) goto B45;
        goto B35;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        return;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SpawnMessage(VirtualLiveCurrencyType currencyType, string userName, int quantity, string message)
    {
        // Generated implementations: 1, 440 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.StreamingLiveCheerMessageCanvas.GetMasterFromQuantity(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B58;
        Core.Streaming.StreamingLiveCheerMessageCanvas.GetUsableBalloon(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B67;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B56:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B10:
        if (w8 == 0) goto B74;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        goto B66;

    B58:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B60:
        if (w8 == 0) goto B70;

    B61:
        if ((w8 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:

    B66:
        CP.LogUtility.LogError(/* … */);
        return;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B56;

    B21:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B52;
        _ = ApplicationLocalSettings.VirtualLiveItemSE;
        if (w0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        SoundManager.PlaySEOneShot(/* … */);

    B25:
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x10 == 0) goto B76;
        if (x0 != 0) goto B33;
        goto B52;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B61;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B73:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B52;

    B33:
        CallIndirect(x9);
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B78;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B36;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B80;
        goto B52;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B52;

    B80:
        if (x9 == 0) goto B81;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B81:
        UnresolvedCall();
        goto B82;

    B46:

    B82:
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.forward;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas.ThrowItemBall);

    B52:
        UnresolvedCall();
    }

    public void SpawnOtherPlayerMessage(VirtualLiveCurrencyType currencyType, string userName, string userId, int quantity, string message)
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
        Core.Streaming.StreamingLiveCheerMessageCanvas.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B6;
        Core.Streaming.StreamingLiveCheerMessageCanvas.GetUsableBalloon(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B64;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B8:
        if (w8 == 0) goto B29;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B64;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;

    B15:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);

    B19:
        if (x26 == 0) goto B65;
        if (x8 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.NE) goto B23;

    B23:
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B69;
        goto B71;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:

    B71:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B65;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B74;
        if (w8 == 0) goto B43;

    B40:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B75;

    B41:
        goto B47;

    B74:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B43:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B41;

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:

    B47:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B81;

    B78:
        // fcmp s8, s0
        if (ArmCondition.LS) goto B55;

    B51:
        if (x19 == 0) goto B65;
        goto B83;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B81:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.HI) goto B51;

    B55:
        if (x19 == 0) goto B65;

    B83:
        Core.Streaming.StreamingLiveCheerMessageCanvas.GetCandidateGrids(/* … */);
        // cmp w0, #0
        if (ArmCondition.GT) goto B85;
        Core.Streaming.StreamingLiveCheerMessageCanvas.GetCandidateGrids(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B64;

    B85:
        UnityEngine.Random.Range(/* … */);
        if (x8 == 0) goto B65;
        // cmp w0, w9
        if (ArmCondition.HS) goto B66;
        if (x28 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B65;
        _ = System.Threading.CancellationTokenSource.Token;
        Core.Streaming.StreamingLiveMessageBalloon.SetupAsOtherPlayerMessageAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
    }

    private void ThrowItemBall(Vector3 startPosition, Vector3 endPosition, float angle, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        Core.VirtualLive.ItemBall.ThrowMessage(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        if (x8 != 0) goto B14;
        goto B28;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        if (x0 == 0) goto B14;
        // cmp w12, w11
        if (ArmCondition.LO) goto B14;
        // cmp x10, x9
        if (ArmCondition.NE) goto B14;
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x8 == 0) goto B28;

    B14:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void UpdateStageCenterPosition(Vector3 stageCenterPosition)
    {
        return;
    }

    public void UpdateStageCharacterFormationRotate(int stageCharacterFormationRotate)
    {
        return;
    }

    public void UpdateTransform(Vector3 position, float nearScale, float farScale)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x19 == 0) goto B6;
        // fcmp s8, #0.0
        return;

    B6:
        UnresolvedCall();
    }

}
