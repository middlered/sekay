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
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B18:
        if (w8 == 0) goto B27;

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.ForceInit(/* … */);

    B22:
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
        if (ArmCondition.EQ) goto B23;

    B10:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B27:
        UnresolvedCall();
        goto B19;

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
