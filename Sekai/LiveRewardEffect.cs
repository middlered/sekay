// Sekai.LiveRewardEffect
namespace Sekai;

class LiveRewardEffect
{
    public LiveRewardEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        CP.SystemUtility.DelayCall(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Remove()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetUp(string rankText = "c")
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        System.String.Concat(/* … */);
        if (x21 == 0) goto B13;
        AtlasImage.set_SpriteName(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
