// Sekai.LoadingLiveBackgroundView
namespace Sekai;

class LoadingLiveBackgroundView
{
    public LoadingLiveBackgroundView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ResultUtility.GetLastLiveBootData(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetResultBackGroundBundleName(/* … */);
        AssetBundleNames.GetResultBackGroundFileName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.LoadAssetBundle<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    protected override string get_BackgroundImagePath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
