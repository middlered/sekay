// Sekai.CustomProfile.ChallengeLiveContentView
namespace Sekai.CustomProfile;

class ChallengeLiveContentView
{
    public ChallengeLiveContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override void Release()
    {
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 != 0) goto B14;
        goto B16;

    B10:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B16;

    B14:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        if (x20 == 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B23;
        goto B20;

    B16:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;

    B20:
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
