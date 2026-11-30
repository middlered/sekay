// Sekai.MVSaveSettingConfirmDialog
namespace Sekai;

class MVSaveSettingConfirmDialog
{
    public MVSaveSettingConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(int cacheSettingToggleIndexBy3DMV, int cacheSettingToggleIndexBy2DMV, int cacheSettingToggleIndexByOriginalMV, double deleteTotalMVSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MVSaveSettingUtility.ConvertMVCacheSettingTypeToSettingText(/* … */);
        if (x23 == 0) goto B11;
        CallIndirect(x9);
        MVSaveSettingUtility.ConvertMVCacheSettingTypeToSettingText(/* … */);
        if (x22 == 0) goto B11;
        CallIndirect(x9);
        MVSaveSettingUtility.ConvertMVCacheSettingTypeToSettingText(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B8:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (x19 == 0) goto B11;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

}
