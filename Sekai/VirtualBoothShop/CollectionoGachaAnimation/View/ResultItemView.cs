// Sekai.VirtualBoothShop.CollectionoGachaAnimation.View.ResultItemView
namespace Sekai.VirtualBoothShop.CollectionoGachaAnimation.View;

class ResultItemView
{
    public ResultItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Deactivate()
    {
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_Finished()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

}
