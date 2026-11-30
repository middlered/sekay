// Sekai.GetCostumeListCell
namespace Sekai;

class GetCostumeListCell
{
    public GetCostumeListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(GetCostumeListCell.CellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x22 == 0) goto B14;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B6:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (x21 == 0) goto B14;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        SRF.SRFTransformExtensions.DestroyChildren(/* … */);
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B12:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

}
