// Sekai.MultiLiveMusicShuffleFixedMusic
namespace Sekai;

class MultiLiveMusicShuffleFixedMusic
{
    public MultiLiveMusicShuffleFixedMusic()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int musicId, Action<AssetManager.BundleElement> onLoadedJacket)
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

    B2:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmn w22, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        // cmn w22, #3
        UnityEngine.GameObject.SetActive(/* … */);
        // cmn w22, #3
        if (ArmCondition.HI) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x22 == 0) goto B16;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B16;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B13:
        if (w8 == 0) goto B26;

    B14:
        if (x20 != 0) goto B27;
        goto B28;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B19:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);

    B23:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        if (x20 == 0) goto B28;

    B27:
        TailJumpIndirect(x7);

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public void set_MusicId(int value)
    {
        return;
    }

}
