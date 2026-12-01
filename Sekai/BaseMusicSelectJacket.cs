// Sekai.BaseMusicSelectJacket
namespace Sekai;

class BaseMusicSelectJacket
{
    public BaseMusicSelectJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MusicItemData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        if (w8 == 0) goto B13;

    B9:
        if (x23 != 0) goto B14;
        goto B17;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B13:
        UnresolvedCall();
        if (x23 == 0) goto B17;

    B14:
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (x19 == 0) goto B17;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B17:
        UnresolvedCall();
    }

    public void UnLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UIPartsThumbnail.Unload(/* … */);
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B5:
        UnresolvedCall();
    }

}
