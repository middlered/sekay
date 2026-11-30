// Sekai.UIPartsExchangeCell
namespace Sekai;

class UIPartsExchangeCell
{
    public UIPartsExchangeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(int id, int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B9;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B9;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B9;
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

}
