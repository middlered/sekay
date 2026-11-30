// Sekai.GachaSpawnAnimationState
namespace Sekai;

class GachaSpawnAnimationState
{
    public GachaSpawnAnimationState()
    {
        TailCall(System.Object..ctor);
    }

    public void Click(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.StopSEAll(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.ScreenLayerGachaAnimation.NextState);

    B5:
        UnresolvedCall();
    }

    public void Execute(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d0, d1
        if (ArmCondition.LT) goto B11;
        // fcmp d0, d1
        if (ArmCondition.PL) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);

    B11:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        if (x8 == 0) goto B19;
        _ = UnityEngine.Time.deltaTime;
        // fcmp d8, d0
        if (ArmCondition.LT) goto B17;
        if (x20 == 0) goto B19;
        ScreenLayerGachaAnimation.NextState(/* … */);

    B17:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.time;
        return;

    B19:
        UnresolvedCall();
    }

    public void Exit(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void Init(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public bool get_IsEnableSkip()
    {
        return Result();
    }

}
