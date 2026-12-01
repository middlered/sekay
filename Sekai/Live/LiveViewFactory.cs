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
        // cmp w9, #4
        if (ArmCondition.GT) goto B37;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w9, #4
        if (ArmCondition.NE) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B43;

    B37:
        // cmp w9, #5
        if (ArmCondition.EQ) goto B42;
        // cmp w9, #6
        if (ArmCondition.NE) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        goto B44;

    B40:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B43;

    B41:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B43;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B43:

    B44:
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
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B30:
        UnresolvedCall();
    }

    private static LiveViewBase LoadLiveView(string path, Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

}
