// Sekai.SceneEntryPoint
namespace Sekai;

class SceneEntryPoint
{
    public SceneEntryPoint()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Init(/* … */);
        CP.SingletonManager.CreateInstance<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B14;
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B10;

    B9:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B32;

    B10:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();

    B32:
        return;

    B14:
        UnresolvedCall();
    }

    protected virtual void ExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        if (x21 == 0) goto B12;
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B8;

    B7:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B11;

    B8:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B7;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void Start()
    {
        return;
    }

}
