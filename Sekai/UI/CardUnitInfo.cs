// Sekai.UI.CardUnitInfo
namespace Sekai.UI;

class CardUnitInfo
{
    public CardUnitInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void SetLogo(CardViewDataBase viewData)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        CardViewDataBase.GetCardUnitType(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.CardUnitInfo.LogoSetting.Setup);

    B4:
        UnresolvedCall();
    }

    private void SetUnitContent(CardViewDataBase viewData)
    {
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B12;
        CardViewDataBase.GetCardUnitType(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UnitIconsInfo.SetSprite);

    B9:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(CardViewDataBase viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        CardViewDataBase.GetCardUnitType(/* … */);
        if (x21 == 0) goto B10;
        UI.CardUnitInfo.LogoSetting.Setup(/* … */);
        UI.CardUnitInfo.SetUnitContent(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

}
