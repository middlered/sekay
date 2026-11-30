// Sekai.CostumeSelectCellIcon
namespace Sekai;

class CostumeSelectCellIcon
{
    public CostumeSelectCellIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetIconActive(CostumeSelectCellIcon.IconType[] iconType)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #3
        if (ArmCondition.LT) goto B4;
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void SetUp(CostumeSelectCellIcon.IconType[] iconType)
    {
        if (x1 == 0) goto B5;
        if (w8 == 0) goto B5;
        CostumeSelectCellIcon.SetIconActive(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_spacing(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public bool get_IsVisible()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

}
