// Sekai.RecollectionSelectConfirmDialog
namespace Sekai;

class RecollectionSelectConfirmDialog
{
    public RecollectionSelectConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        RecollectionGachaSelectCellThumbnail.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B14;
        // cmp x8, #0
        RecollectionGachaSelectCellThumbnail.SetActiveObtainedLabel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B14;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
    }

}
