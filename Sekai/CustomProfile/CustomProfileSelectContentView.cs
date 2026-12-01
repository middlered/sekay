// Sekai.CustomProfile.CustomProfileSelectContentView
namespace Sekai.CustomProfile;

class CustomProfileSelectContentView
{
    public CustomProfileSelectContentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateContent(MasterResource masterResource)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.gameObject;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateGeneralData>(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        CustomProfile.CustomProfileUtility.InstantiateGeneralContent(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.SetParent(/* … */);
        CallIndirect(x9);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void SetActiveSelectedImage(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(int index, MasterResource masterResource)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectContentView.CreateContent);

    B4:
        UnresolvedCall();
    }

    public Action<ValueTuple<int, MasterResource>> get_OnSelect()
    {
        return Result();
    }

    private GameObject get_instantiatedSelectContentView()
    {
        return Result();
    }

    public void set_OnSelect(Action<ValueTuple<int, MasterResource>> value)
    {
        TailCall(Unresolved);
    }

    private void set_instantiatedSelectContentView(GameObject value)
    {
        TailCall(Unresolved);
    }

}
