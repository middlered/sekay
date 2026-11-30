// Sekai.Live.LiveViewFactory
namespace Sekai.Live;

class LiveViewFactory
{
    public LiveViewFactory()
    {
        TailCall(System.Object..ctor);
    }

    private static void AddFrontMusicInfoDebugView(Transform root, List<LiveViewBase> viewList)
    {
        return;
    }

    private static void AddPerformanceTestView(Transform root, List<LiveViewBase> viewList)
    {
        return;
    }

    public static LiveViewBase[] Create(LiveBootDataBase bootData, Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B30;
        // cmp w8, #5
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();
        if (w9 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B30;

    B19:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();
        if (w9 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 != 0) goto B19;

    B30:
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;
    }

    private static LiveViewBase LoadLiveView(string path, Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

}
