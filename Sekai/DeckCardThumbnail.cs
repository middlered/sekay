// Sekai.DeckCardThumbnail
namespace Sekai;

class DeckCardThumbnail
{
    public DeckCardThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        DeckCardViewBase.Awake(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardThumbnail.set_Interactable);

    B2:
        UnresolvedCall();
    }

    public override void Setup(CardDeckCutOutViewDataBase data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        DeckCardViewBase.SetView(/* … */);
        if (x20 == 0) goto B9;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x0 == 0) goto B9;
        TailJumpIndirect(x5);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateLvDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B13;
        System.Text.StringBuilder.Append(/* … */);
        // cmp w21, #9
        if (ArmCondition.GT) goto B9;
        System.Text.StringBuilder.Append(/* … */);

    B9:
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        UIPartsCardThumbnail.RefreshParamText(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsCardThumbnail.SetActiveParamText);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
