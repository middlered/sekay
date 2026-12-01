// Sekai.Core.VirtualLive.VirtualLiveCheerMessageCanvas
namespace Sekai.Core.VirtualLive;

class VirtualLiveCheerMessageCanvas
{
    public VirtualLiveCheerMessageCanvas()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    public VirtualLiveMessageBalloon GetUsableBalloon(MasterVirtualLiveCheerMessage master, int quantity, bool isMine)
    {
        // Generated implementations: 3, 92 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B27;
        if (w22 == 0) goto B8;
        if (x21 == 0) goto B27;
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B29:
        return Result();

    B8:
        if (x21 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B31;
        if (x1 != 0) goto B33;
        goto B14;

    B31:
        UnresolvedCall();
        if (x1 != 0) goto B33;

    B14:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x1 != 0) goto B37;
        goto B22;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B37;

    B22:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B27:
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
        if (x0 == 0) goto B139;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B139;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B133;
        if ((w9 & (1UL << 0)) != 0) goto B152;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B152:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B136;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B14;

    B184:

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B185;

    B153:
        if ((w9 & (1UL << 0)) != 0) goto B185;

    B19:
        UnresolvedCall();

    B185:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B75;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B78;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B76;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B79;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B80;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B190;
        UnresolvedCall();

    B190:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B193;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B193:
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B184;

    B31:
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        if (x8 == 0) goto B85;
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B86;
        _ = UnityEngine.Camera.pixelRect;
        _ = UnityEngine.Screen.height;
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B87;
        _ = UnityEngine.Camera.pixelRect;
        UnresolvedCall();
        if (x24 == 0) goto B81;
        // cmp x9, x8
        if (ArmCondition.NE) goto B81;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x22 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B42:
        if (x8 == 0) goto B210;
        if (x8 == 0) goto B209;
        if (w8 != 0) goto B198;
        UnresolvedCall();

    B198:
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B74;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B42;

    B48:
        if (w8 == 0) goto B89;
        // fcmp s0, s9
        if (ArmCondition.HI) goto B200;
        // fcmp s0, s8
        if (ArmCondition.HI) goto B200;
        // cmp w8, #2
        if (ArmCondition.LS) goto B92;
        // fcmp s0, s9
        if (ArmCondition.LT) goto B200;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B207;

    B200:
        if ((w8 & (1UL << 0)) != 0) goto B202;
        UnresolvedCall();

    B202:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B205;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B205:
        if (x0 == 0) goto B91;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B184;

    B207:
        Core.VirtualLive.VirtualLiveMessageBalloon.OnClickReportButton(/* … */);
        goto B14;

    B69:

    B208:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B5;
        goto B137;

    B209:
        UnresolvedCall();
        goto B138;

    B210:
        UnresolvedCall();
        goto B138;

    B74:
        UnresolvedCall();
        goto B138;

    B75:
        UnresolvedCall();
        goto B138;

    B76:
        UnresolvedCall();
        goto B138;

    B77:
        UnresolvedCall();
        goto B138;

    B78:
        UnresolvedCall();
        goto B138;

    B79:
        UnresolvedCall();
        goto B138;

    B80:
        UnresolvedCall();
        goto B138;

    B81:
        UnresolvedCall();
        goto B138;

    B82:
        UnresolvedCall();
        goto B138;

    B83:
        UnresolvedCall();
        goto B138;

    B84:
        UnresolvedCall();
        goto B138;

    B85:
        UnresolvedCall();
        goto B138;

    B86:
        UnresolvedCall();
        goto B138;

    B87:
        UnresolvedCall();
        goto B138;

    B88:
        UnresolvedCall();
        goto B138;

    B89:
        UnresolvedCall();
        goto B138;

    B90:
        UnresolvedCall();
        goto B138;

    B91:
        UnresolvedCall();
        goto B138;

    B92:
        UnresolvedCall();
        goto B138;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;

    B213:
        // cmp w21, #1
        if (ArmCondition.NE) goto B214;
        UnresolvedCall();
        UnresolvedCall();
        goto B208;

    B133:

    B134:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B140;
        return;

    B136:
        UnresolvedCall();
        goto B138;

    B137:
        UnresolvedCall();

    B138:

    B139:
        UnresolvedCall();

    B140:
        UnresolvedCall();

    B214:
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.NE) goto B216;

    B142:
        UnresolvedCall();
        UnresolvedCall();
        goto B134;

    B216:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B217;
        goto B217;
        goto B217;
        goto B217;
        goto B217;

    B217:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B142;
        goto B216;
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
        goto B74;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B18:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B77:
        if (x0 == 0) goto B79;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B79:
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B13;

    B27:

    B81:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B5;
        goto B44;

    B82:
        UnresolvedCall();
        goto B45;

    B31:
        UnresolvedCall();
        goto B45;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        goto B81;

    B38:

    B85:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B88;
        return;

    B86:

    B87:
        UnresolvedCall();
        goto B89;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B87;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        goto B85;

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B50;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterVirtualLiveCheerMessageDisplayLimit(/* … */);
        if (x0 == 0) goto B44;
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w24, #1
        if (ArmCondition.LT) goto B6;

    B12:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B44;
        if (x0 == 0) goto B44;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (ArmCondition.NE) goto B12;
        goto B6;

    B18:
        if (x23 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B52;

    B21:
        if (ArmCondition.GE) goto B43;

    B22:
        // cmp w24, w8
        if (ArmCondition.GE) goto B36;

    B52:
        if (x28 == 0) goto B44;
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B28:
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B44;
        // cmp w8, #1
        if (x20 == 0) goto B21;
        if (ArmCondition.LT) goto B22;

    B33:
        if (x0 == 0) goto B44;
        _ = UnityEngine.RectTransform.anchoredPosition;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B33;
        goto B22;

    B36:
        if (x21 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B39:
        if (x0 == 0) goto B44;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B44;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B39;

    B42:
        return;

    B43:
        if (x0 != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
    }

    public void SpawnMessage(VirtualLiveCurrencyType currencyType, string userName, string userId, int quantity, string message, bool isMine)
    {
        // Generated implementations: 2, 592 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.GetMasterFromQuantity(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B7;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.GetUsableBalloon(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B79;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B95;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B9:
        if (w8 == 0) goto B53;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        goto B95;

    B79:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B95;

    B16:
        if ((w20 & (1UL << 0)) == 0) goto B18;
        goto B21;

    B18:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B21:
        UnresolvedCall();
        if (x8 == 0) goto B75;
        // cmp w9, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B75;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B25:
        if (x0 == 0) goto B75;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B75;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w20 != 0) goto B34;

    B98:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B102;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IconAssetbundleName;
        if (x19 != 0) goto B103;
        goto B75;

    B33:
        UnresolvedCall();
        if (w20 == 0) goto B98;

    B34:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B75;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        _ = ApplicationLocalSettings.VirtualLiveItemSE;
        if (w0 == 0) goto B81;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        SoundManager.PlaySEOneShot(/* … */);

    B81:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B75;
        CallIndirect(x9);
        if (x0 == 0) goto B75;
        if (x9 == 0) goto B85;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B47;

    B85:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B87;
        goto B75;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B102:
        if (x19 == 0) goto B75;

    B103:
        Core.VirtualLive.VirtualLiveMessageBalloon.Setup(/* … */);
        goto B95;

    B86:
        CallIndirect(x9);
        if (x0 == 0) goto B75;

    B87:
        if (x9 == 0) goto B88;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B58;

    B88:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B90;
        goto B75;

    B89:
        CallIndirect(x9);
        if (x0 == 0) goto B75;

    B90:
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        _ = UnityEngine.Transform.forward;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        // cmp x10, x9
        if (ArmCondition.NE) goto B75;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B75;
        _ = UnityEngine.Transform.position;
        Core.VirtualLive.ItemBall.ThrowMessage(/* … */);

    B95:
        return;

    B75:
        UnresolvedCall();
    }

    public void SpawnStreamingLiveOtherPlayerMessage(VirtualLiveCurrencyType currencyType, string userName, string userId, int quantity, string message, Vector3 throwPosition)
    {
        // Generated implementations: 2, 644 bytes total.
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
        if (x19 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.GetMasterFromQuantity(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B7;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.GetUsableBalloon(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B34;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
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
        goto B34;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B16:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        goto B40;

    B20:

    B40:
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        Core.VirtualLive.ItemBall.ThrowMessage(/* … */);

    B34:
        return;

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
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B13;

    B7:
        return;

    B13:
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        // fcmp s0, s1
        // fcmp s0, #0.0
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Transform.set_localScale);

    B12:
        UnresolvedCall();
    }

    public void UpdateTransform(Vector3 position, float nearScale, float farScale)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

}
