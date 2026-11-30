// Sekai.ScenarioEffector
namespace Sekai;

class ScenarioEffector
{
    public ScenarioEffector()
    {
        TailCall(Sekai.CommandAnimator..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CommandAnimator.Awake(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    protected override void DestroyMySelf()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B12;
        CallIndirect(x9);

    B9:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B11;
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B12:
        UnresolvedCall();
    }

    public override void ForceStop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CommandAnimator.ForceStop(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnTimelineFinished(PlayableDirector director)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        return;
    }

    public override void Play()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.add_stopped(/* … */);

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        return;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        TailCall(Sekai.CommandAnimator.Play);

    B11:
        UnresolvedCall();
    }

    public void Setup(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect snippetSpecialEffect, string assetBundleName)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void Stop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);

    B8:
        CommandAnimator.Stop(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B9:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public ScenarioSnippet get_Snippet()
    {
        return Result();
    }

    public ScenarioSnippetSpecialEffect get_SnippetSpecialEffect()
    {
        return Result();
    }

    private void set_AssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

}
