// Sekai.InputTimeEffect
namespace Sekai;

class InputTimeEffect
{
    public InputTimeEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDisable()
    {
        TailCall(Sekai.Extensions.DoTweenExtention.SafeKill);
    }

    public void SetEffect(float inputTime, float judgeTime)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B5;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B8;
        goto B7;

    B5:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B9;

    B7:
        // tst x8, #1
        goto B10;

    B8:
        goto B10;

    B9:

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B33;
        CallIndirect(x9);
        Extensions.DoTweenExtention.SafeKill(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B33;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (w8 == 0) goto B20;
        Live.LiveConfig.GetPreviewJudgeResult(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B21;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 == 0) goto B33;
        goto B31;

    B20:
        UnresolvedCall();
        Live.LiveConfig.GetPreviewJudgeResult(/* … */);
        // cmp w8, #1
        if (ArmCondition.LS) goto B16;

    B21:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B33;
        goto B31;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x21 == 0) goto B33;

    B31:
        CallIndirect(x9);

    B32:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        UnresolvedCall();
        return;

    B33:
        UnresolvedCall();
    }

    public CustomImage get_NoteFrame()
    {
        return Result();
    }

    public float get_inputTime()
    {
        return Result();
    }

    private void set_inputTime(float value)
    {
        return;
    }

}
