// Sekai.UIPartsLogoCell
namespace Sekai;

class UIPartsLogoCell
{
    public UIPartsLogoCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w1 == 0) goto B9;
        if (x0 == 0) goto B17;
        UnitLogoLoader.Load(/* … */);
        if (x0 != 0) goto B10;
        goto B17;

    B9:
        if (x0 == 0) goto B17;

    B10:
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B17;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B17;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x21 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnitLogoLoader.Load(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        _ = MasterGameCharacter.FullName;
        if (x19 == 0) goto B17;
        TailJumpIndirect(x3);

    B17:
        UnresolvedCall();
    }

}
