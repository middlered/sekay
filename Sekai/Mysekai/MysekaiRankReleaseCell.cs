// Sekai.Mysekai.MysekaiRankReleaseCell
namespace Sekai.Mysekai;

class MysekaiRankReleaseCell
{
    public MysekaiRankReleaseCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiRankReleaseCell.CellData cellData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        if (x22 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetMysekaiPlayerStatusThumbnail(/* … */);
        if (x22 == 0) goto B8;

    B6:
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B8:
        UnresolvedCall();
    }

}
