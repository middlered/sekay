// Sekai.LiveResultBondExp
namespace Sekai;

class LiveResultBondExp
{
    public LiveResultBondExp()
    {
        TailCall(Sekai.ExpCounter..ctor);
    }

    public void SetupAfter(UpdateExpResult expResult, MasterBond masterBond)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B8;
        if (x19 == 0) goto B8;
        BondsUtility.GetUserBond(/* … */);
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<UserBonds>(/* … */);
        if (x22 == 0) goto B8;

    B7:
        TailCall(Sekai.LiveResultBondExp.SetupInternal);

    B8:
        UnresolvedCall();
    }

    public void SetupBefore(UpdateExpResult expResult, MasterBond masterBond)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        UserDataManager.GetBond(/* … */);
        if (x0 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserBonds>(/* … */);
        if (x22 == 0) goto B9;

    B8:
        TailCall(Sekai.LiveResultBondExp.SetupInternal);

    B9:
        UnresolvedCall();
    }

    private void SetupInternal(UserBonds userBond, MasterBond masterBond, int addExp, int totalExp, int level)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp w23, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w23, #1
        if (ArmCondition.LT) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B14;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B8:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (x24 == 0) goto B14;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B11:
        BondsUtility.GetLvMax(/* … */);
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp x19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void UpdateExp(int exp)
    {
        BondsUtility.GetLvFromExp(/* … */);
        // cmp w0, w8
        // cmp w0, #1
        BondsUtility.GetNeedsLvUpExp(/* … */);
        // cmp w10, w9
        // cmp w8, w10
        BondsUtility.GetNeedsLvUpExp(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        // cmp w9, w8
        UnityEngine.GameObject.SetActive(/* … */);
        ExpCounter.UpdateExp(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateExpNormalize(float normalize)
    {
        if (x8 == 0) goto B5;
        CP.MathUtility.ClampMin(/* … */);
        // fcmp s8, s2
        // fcmp s8, #0.0
        // fcmp s0, s1
        TailJumpIndirect(x3);

    B5:
        return;
    }

}
