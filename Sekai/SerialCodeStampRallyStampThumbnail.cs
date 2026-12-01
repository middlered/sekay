// Sekai.SerialCodeStampRallyStampThumbnail
namespace Sekai;

class SerialCodeStampRallyStampThumbnail
{
    public SerialCodeStampRallyStampThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(SerialCodeStampRallyStampThumbnailData thumbnailData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public UniTask PlayPressAnimation()
    {
        // Async MoveNext: 1028 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayReceivedAnimation()
    {
        // Async MoveNext: 1028 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetConnectionLineImage(IReadOnlyList<SerialCodeStampRallyStampThumbnail.ConnectionLineType> displayLinetTypes)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.LE) goto B16;

    B8:
        if (x21 == 0) goto B93;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B116;
        goto B93;

    B15:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B8;

    B16:
        if (x19 == 0) goto B93;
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
        if (w8 == 0) goto B113;
        if (x19 != 0) goto B30;
        goto B114;

    B113:
        UnresolvedCall();
        if (x19 != 0) goto B30;

    B114:
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B93;

    B116:
        if (x9 == 0) goto B117;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B119;
        if (ArmCondition.NE) goto B34;

    B117:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B39;
        goto B85;

    B119:
        CallIndirect(x9);
        if (x0 == 0) goto B85;

    B39:
        goto B41;

    B40:
        if (x21 == 0) goto B85;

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
        if ((w0 & (1UL << 0)) == 0) goto B75;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B87;
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);
        if (x22 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if (x21 == 0) goto B90;
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B70;

    B63:
        if (x21 == 0) goto B91;
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B73;

    B69:

    B70:
        CallIndirect(x8);
        if (x0 == 0) goto B89;
        UI.CustomImage.SetActive(/* … */);
        goto B40;

    B72:

    B73:
        CallIndirect(x8);
        if (x0 == 0) goto B88;
        UI.CustomImage.SetActive(/* … */);
        goto B40;

    B75:
        if (x20 == 0) goto B83;

    B76:
        if (x9 == 0) goto B80;

    B78:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B78;

    B80:
        UnresolvedCall();
        goto B82;

    B81:

    B82:
        CallIndirect(x8);

    B83:
        if (x19 != 0) goto B94;
        return;

    B85:
        UnresolvedCall();
        goto B92;

    B86:
        UnresolvedCall();
        goto B92;

    B87:
        UnresolvedCall();
        goto B92;

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;

    B120:
        // cmp w1, #1
        if (ArmCondition.NE) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B76;
        goto B83;

    B122:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
