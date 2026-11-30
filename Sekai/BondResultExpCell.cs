// Sekai.BondResultExpCell
namespace Sekai;

class BondResultExpCell
{
    public BondResultExpCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(int character1Id, int character2Id, UpdateExpResult expResult, MasterBond bond)
    {
        if (w1 == 0) goto B23;
        if (w2 == 0) goto B13;
        // cmp x4, #0
        if (x0 == 0) goto B22;
        // cmp x22, #0
        UIPartsCharacterIcon.SetGrayMask(/* … */);
        if (x0 == 0) goto B22;
        // cmp x22, #0
        UIPartsCharacterIcon.SetGrayMask(/* … */);
        if (x0 == 0) goto B22;
        // cmp x22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B10;
        if (x0 == 0) goto B22;
        LiveResultBondExp.SetupAfter(/* … */);

    B10:
        if (x0 == 0) goto B22;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.UIPartsCharacterIcon.Setup);

    B13:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B22;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.UIPartsCharacterIcon.HideAssetBundleIconImage);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
