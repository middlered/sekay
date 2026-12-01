// Sekai.WorldMapPlayListBG
namespace Sekai;

class WorldMapPlayListBG
{
    public WorldMapPlayListBG()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        return;
    }

    public void Hidden(Action onFinished)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B7;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.SpriteMask.set_sprite(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Playables.PlayableDirector.Play);

    B7:
        UnresolvedCall();
    }

    public void Initialize(WorldMapCamera cam, Transform emitTrans, Camera uiCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.localPosition;
        if (x23 == 0) goto B29;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x22 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B29;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x20 == 0) goto B29;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w9 == 0) goto B33;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;
        goto B25;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B18:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleNames.GetWorldMapAssetBundleLabel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetWorldMapBackgroundName(/* … */);
        if (x21 == 0) goto B29;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B25:
        if (x0 == 0) goto B29;
        _ = UnityEngine.ParticleSystem.emission;
        CallConstructor<UnityEngine.ParticleSystem.MinMaxCurve>(/* … */);
        UnityEngine.ParticleSystem.EmissionModule.set_rateOverTime(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.ParticleSystem.velocityOverLifetime;
        CallConstructor<UnityEngine.ParticleSystem.MinMaxCurve>(/* … */);
        UnityEngine.ParticleSystem.VelocityOverLifetimeModule.set_x(/* … */);
        CallConstructor<UnityEngine.ParticleSystem.MinMaxCurve>(/* … */);
        UnityEngine.ParticleSystem.VelocityOverLifetimeModule.set_y(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void OnFinishHidden()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void OnFinishShow()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnFinishedLoadBG(AssetBundleLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.SpriteRenderer.set_sprite);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnShowUI()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Show(Action onFinished, Action onShowUI, bool skipAnimation = false)
    {
        if (x0 == 0) goto B11;
        UnityEngine.SpriteMask.set_sprite(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x23 == 0) goto B11;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        // cmp w20, #0
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        if (x19 == 0) goto B10;
        if (w20 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Transition()
    {
        return;
    }

    public void UnloadResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x20 == 0) goto B9;
        AssetManager.DisposeImmediate(/* … */);

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.SpriteRenderer.set_sprite);

    B9:
        UnresolvedCall();
    }

    public bool get_IsActive()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsDuringTransition()
    {
        // cmp w8, #1
        return Result();
    }

}
