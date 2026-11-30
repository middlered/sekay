// Sekai.Result.DeckCardExpCell
namespace Sekai.Result;

class DeckCardExpCell
{
    public DeckCardExpCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void EndExpGaugeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsGaugeExp.Setup);

    B9:
        UnresolvedCall();
    }

    public UniTask PlayExpGaugeAnimation(float duration = 1, CancellationToken token)
    {
        // Async MoveNext: 1356 bytes, 78 blocks, 32 conditional branches.
        // Async call: Sekai.CardUtility.GetCardLvMax x1
        // Async call: Sekai.UIPartsGaugeExp.SetupAsync x1
        // Async call: Sekai.UIPartsGaugeExp.EaseInfo..ctor x1
        // Async call: Sekai.UIPartsGaugeExp.SetupData..ctor x1
        // Async call: System.String.op_Equality x1
        // Generated implementations: 2, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(int cardId, int deckIndex, UpdateExpResult expResult, int cardIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsGaugeExp.Setup);

    B12:
        UnresolvedCall();
    }

    public DeckCardViewBase get_DeckCard()
    {
        return Result();
    }

}
