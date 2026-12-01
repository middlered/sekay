// Sekai.ProfileRankAndStage
namespace Sekai;

class ProfileRankAndStage
{
    public ProfileRankAndStage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int value, ProfileRankAndStage.Mode mode)
    {
        if (x0 == 0) goto B9;
        UIPartsCharacterIcon.ApplySerializeFieldIconSettings(/* … */);
        if (w21 == 0) goto B5;
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x20 != 0) goto B7;
        goto B9;

    B5:
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B9;

    B7:
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
