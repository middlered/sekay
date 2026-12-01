// Sekai.Mysekai.BirthdaySiteMapTargetCell
namespace Sekai.Mysekai;

class BirthdaySiteMapTargetCell
{
    public BirthdaySiteMapTargetCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterBirthdayParty masterBirthdayParty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B9:
        UnresolvedCall();
    }

}
