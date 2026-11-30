// Sekai.LiveResultDeckCardExp
namespace Sekai;

class LiveResultDeckCardExp
{
    public LiveResultDeckCardExp()
    {
        TailCall(Sekai.ExpCounter..ctor);
    }

    public void Setup(DeckCardUpdateExpResult expResult, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        // cmp x21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w22, #0
        CardUtility.GetCardLvMax(/* … */);
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        TailJumpIndirect(x3);

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public override void UpdateExp(int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetCardLvFromExp(/* … */);
        if (x0 == 0) goto B10;
        DeckCardView.UpdateLvDisplay(/* … */);
        if (x8 == 0) goto B10;
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        if (x8 == 0) goto B10;
        // cmp w10, w9
        // cmp w8, w10
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        TailCall(Sekai.ExpCounter.UpdateExp);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void UpdateExpNormalize(float normalize)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B4;
        CP.MathUtility.ClampMin(/* … */);
        // fcmp s8, s2
        // fcmp s8, #0.0
        // fcmp s0, s1
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}
