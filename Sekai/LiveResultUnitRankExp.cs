// Sekai.LiveResultUnitRankExp
namespace Sekai;

class LiveResultUnitRankExp
{
    public LiveResultUnitRankExp()
    {
        TailCall(Sekai.ExpCounter..ctor);
    }

    public void PlayLogoScale(bool skip)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B9;
        // cmp w9, w8
        if (ArmCondition.NE) goto B4;

    B3:
        return;

    B4:
        if (w1 == 0) goto B7;
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B7:
        if (x0 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    public void Setup(UnitUpdateExpResult expResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        _ = UnitUpdateExpResult.UnitType;
        if (x21 == 0) goto B9;
        UnitLogoLoader.Load(/* … */);
        LevelUtility.GetLvMax(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        UnresolvedCall();
    }

    public override void UpdateExp(int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LevelUtility.GetLvFromExp(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B5:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UI.CustomText.SetWordingText(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        // cmp w10, w9
        // cmp w8, w10
        LevelUtility.GetNeedsLvUpExp(/* … */);
        ExpCounter.UpdateExp(/* … */);
        return;

    B14:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B15:
        UnresolvedCall();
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
