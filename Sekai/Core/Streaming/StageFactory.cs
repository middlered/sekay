// Sekai.Core.Streaming.StageFactory
namespace Sekai.Core.Streaming;

class StageFactory
{
    public StageFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static GameObject CreateStage(string stageId, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetStreamingLiveStageModelName(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B14;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static GameObject CreateStageProp(string stagePropId, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetStreamingLiveStagePropModelName(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B19:
        return Result();

    B12:
        UnresolvedCall();
    }

}
