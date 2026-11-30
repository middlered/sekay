// Sekai.MultiLiveMusicSelectPlayerCell
namespace Sekai;

class MultiLiveMusicSelectPlayerCell
{
    public MultiLiveMusicSelectPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(PlayerInfo playerInfo, int musicId = -1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetMultiLiveThumbnailPlayerColor(/* … */);
        if (x22 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        ColorUtility.GetMultiLiveThumbnailPlayerColor(/* … */);
        if (x22 == 0) goto B21;

    B6:
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B13;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x21 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #0
        System.String.Concat(/* … */);
        if (x0 == 0) goto B21;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B21;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

}
