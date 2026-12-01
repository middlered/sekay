// Sekai.LotteryGame.PerformanceRootAccessor
namespace Sekai.LotteryGame;

class PerformanceRootAccessor
{
    public PerformanceRootAccessor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnPreCreateTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B5:
        if (w8 == 0) goto B12;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontEB);

    B5:
        UnresolvedCall();
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public ControlObject get_BoxController()
    {
        return Result();
    }

    public ControlObject get_DrawController()
    {
        return Result();
    }

    public CustomImage get_ImageByUnit()
    {
        return Result();
    }

    public CustomImage[] get_ItemCoverIamges()
    {
        return Result();
    }

    public CustomImage get_ResultEffectImage()
    {
        return Result();
    }

    public LotteryResultView get_ResultView()
    {
        return Result();
    }

    public CustomTextMesh get_RewardText()
    {
        return Result();
    }

    public Transform get_Transform()
    {
        TailCall(UnityEngine.Component.get_transform);
    }

}
