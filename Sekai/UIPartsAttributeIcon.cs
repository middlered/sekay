// Sekai.UIPartsAttributeIcon
namespace Sekai;

class UIPartsAttributeIcon
{
    public UIPartsAttributeIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CardAttributeType type)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B11;
        goto B10;

    B8:
        if (x0 == 0) goto B11;

    B10:
        UI.CustomImage.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

}
