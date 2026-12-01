// Sekai.CustomProfile.ProfileCardView
namespace Sekai.CustomProfile;

class ProfileCardView
{
    public ProfileCardView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddContent(ProfileContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void AddContentRange(List<ProfileContentViewBase> contents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x22 == 0) goto B9;
        UnityEngine.Transform.SetParent(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.MI) goto B15;
        goto B11;

    B17:
        UnityEngine.Object.Destroy(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B15;

    B11:
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B17;
        UnresolvedCall();
        goto B17;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public ProfileContentViewBase GetContentFromLayer(int layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B11;
        if (x0 != 0) goto B4;

    B13:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    public ProfileContentViewBase GetContentOf(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnTransformChildrenChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        if (x8 == 0) goto B39;
        if (ArmCondition.MI) goto B40;
        goto B8;

    B7:
        if (ArmCondition.LT) goto B40;

    B8:
        goto B10;

    B9:
        UnityEngine.Object.op_Equality(/* … */);

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B13:
        if (x0 != 0) goto B43;
        goto B39;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B17:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x0 != 0) goto B43;
        goto B39;

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B43:
        _ = UnityEngine.Transform.childCount;
        // cmp w23, w0
        if ((w8 & (1UL << 0)) != 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B29;

    B25:
        if (x0 != 0) goto B33;
        goto B39;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B29:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x0 != 0) goto B33;
        goto B39;

    B32:
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B33:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B45:
        if ((w24 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B7;

    B40:
        return;

    B39:
        UnresolvedCall();
    }

    public void RebuildContentData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B19;
        goto B10;

    B20:
        UnresolvedCall();

    B9:
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B19;

    B10:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B18;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B19;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B9;
        if (x0 != 0) goto B20;

    B19:
        UnresolvedCall();

    B18:
        return;
    }

    private void Sekai.UI.ICreateTextureTarget.OnPreCreateTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B7:
        UnresolvedCall();
    }

    private Transform Sekai.UI.ICreateTextureTarget.get_Transform()
    {
        TailCall(UnityEngine.Component.get_transform);
    }

    public void SortContents()
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public int get_ContentCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_EnableAutoOrganize()
    {
        return Result();
    }

    public bool get_EnableMask()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        return Result();
    }

    public int get_ValidateContentCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        goto B5;

    B4:
        if (x0 == 0) goto B14;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        goto B4;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public void set_EnableAutoOrganize(bool value)
    {
        return;
    }

    public void set_EnableMask(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
