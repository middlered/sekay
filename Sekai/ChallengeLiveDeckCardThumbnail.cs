// Sekai.ChallengeLiveDeckCardThumbnail
namespace Sekai;

class ChallengeLiveDeckCardThumbnail
{
    public ChallengeLiveDeckCardThumbnail()
    {
        TailCall(Sekai.DeckCardViewBase..ctor);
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
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        DeckCardViewBase.Setup(/* … */);
        if (x20 == 0) goto B10;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (w21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x5);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ShowReleaseConditionsBalloon(string sentence)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B5:
        UnresolvedCall();
    }

}
