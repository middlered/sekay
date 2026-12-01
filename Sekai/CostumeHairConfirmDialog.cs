// Sekai.CostumeHairConfirmDialog
namespace Sekai;

class CostumeHairConfirmDialog
{
    public CostumeHairConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(int costumeId, bool isHairChange, UnitType selectUnitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        CallConstructor<ThumbnailRoot.UserResourceData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B5:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (x22 == 0) goto B10;
        ThumbnailRoot.SetThumbnail(/* … */);
        if (x0 == 0) goto B10;
        // cmp w19, #0
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B10;
        // cmp w19, #0
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

}
