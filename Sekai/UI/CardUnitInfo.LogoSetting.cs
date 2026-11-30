// Sekai.UI.CardUnitInfo.LogoSetting
namespace Sekai.UI;

class CardUnitInfo.LogoSetting
{
    public LogoSetting()
    {
        TailCall(System.Object..ctor);
    }

    public void Setup(UnitType unitType, CardViewDataBase.CardUnitType cardUnitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UnitLogoLoader.Load);

    B9:
        UnresolvedCall();
    }

}
