// Sekai.CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog
namespace Sekai;

class CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog
{
    public CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog.ViewData viewData)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

}
