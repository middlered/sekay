// Sekai.Mysekai.MysekaiWeatherCell
namespace Sekai.Mysekai;

class MysekaiWeatherCell
{
    public MysekaiWeatherCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetCover(bool isCover)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetIconName()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    private void SetWeatherIcon(MysekaiPhenomenaSchedule phenomenaSchedule)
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
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleNames.GetMysekaiPhenomenaThumbnail(/* … */);
        if (x20 == 0) goto B30;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B30;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B15:
        System.Int32.ToString(/* … */);
        goto B18;

    B16:
        if (x8 == 0) goto B30;

    B18:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B20:
        if (w8 == 0) goto B28;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B22:
        UnresolvedCall();

    B36:
        if (w8 == 0) goto B38;
        TailCall(CP.LogUtility.LogError);

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B36;

    B38:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B30:
        UnresolvedCall();
    }

    public void Setup(MysekaiPhenomenaSchedule phenomenaSchedule)
    {
        Mysekai.MysekaiWeatherCell.SetWeatherIcon(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
