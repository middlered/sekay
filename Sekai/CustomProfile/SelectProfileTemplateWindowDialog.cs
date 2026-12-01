// Sekai.CustomProfile.SelectProfileTemplateWindowDialog
namespace Sekai.CustomProfile;

class SelectProfileTemplateWindowDialog
{
    public SelectProfileTemplateWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private Texture GetTemplateLayoutTexture(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LE) goto B7;
        if (x20 == 0) goto B13;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B7:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        CustomProfile.CustomProfileUtility.DecodeCardTexture(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup(ProfileTemplateLayoutData templateData, Action<ProfileCardData> onSelect)
    {
        // Generated implementations: 1, 260 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x23 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B34;
        CustomProfile.TemplateLayoutButton.Refresh(/* … */);
        if (x8 == 0) goto B34;

    B15:
        if (x8 == 0) goto B34;
        // cmp w27, w8
        if (ArmCondition.GE) goto B26;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x23 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CustomProfile.SelectProfileTemplateWindowDialog.GetTemplateLayoutTexture(/* … */);
        if (x25 == 0) goto B34;
        CustomProfile.TemplateLayoutButton.Refresh(/* … */);
        if (x8 != 0) goto B15;
        goto B34;

    B26:
        if (x23 == 0) goto B34;

    B37:
        // cmp w20, w8
        if (ArmCondition.GE) goto B35;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        _ = CustomProfile.TemplateLayoutButton.OnSelected;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x24 == 0) goto B34;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x23 != 0) goto B37;

    B34:
        UnresolvedCall();

    B35:
        return;
    }

}
