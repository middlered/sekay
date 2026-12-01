// Sekai.UI.TouchEffect
namespace Sekai.UI;

class TouchEffect
{
    public TouchEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool CountLongTap()
    {
        if (x19 == 0) goto B2;
        _ = UnityEngine.Time.deltaTime;
        CP.MathUtility.ClampMax(/* … */);
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

    public void EndFollowEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.TouchFollowEffect.EndEffect);

    B5:
        UnresolvedCall();
    }

    public void EndLongTapEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.TouchLongTapEffect.EndEffect);

    B5:
        UnresolvedCall();
    }

    public void PlayTapEffect(Vector3 worldPos)
    {
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Play(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B12:
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B16:
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B16;

    B18:
        if (x8 == 0) goto B25;
        if (x19 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B22;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void StartFollowEffect(Vector3 worldPos)
    {
        if (x8 == 0) goto B4;
        if (x20 == 0) goto B4;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.TouchFollowEffect.StartEffect);

    B4:
        UnresolvedCall();
    }

    public void StartLongTapEffect(Vector3 worldPos)
    {
        if (x8 == 0) goto B4;
        if (x20 == 0) goto B4;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.TouchLongTapEffect.StartEffect);

    B4:
        UnresolvedCall();
    }

    private void StopFollowEffect()
    {
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void StopLongTapEffect()
    {
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void StopTapEffect()
    {
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B8;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void UpdatePosition(Transform root, Vector3 worldPos)
    {
        if (x1 == 0) goto B2;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.localPosition;
        TailCall(UnityEngine.Transform.set_localPosition);

    B2:
        UnresolvedCall();
    }

}
