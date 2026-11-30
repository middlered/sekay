// Sekai.Mysekai.MysekaiRecordRandomBoxCategoryCell
namespace Sekai.Mysekai;

class MysekaiRecordRandomBoxCategoryCell
{
    public MysekaiRecordRandomBoxCategoryCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterMysekaiMusicRecordCategory masterMysekaiMusicRecordCategory, MysekaiRecordRandomBoxCategoryCell.SizeType sizeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B24;
        if (w8 == 0) goto B15;
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnitUtility.GetImageRuleName(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B24;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B19;

    B10:
        if (w20 != 0) goto B23;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        TailCall(Sekai.UI.CustomTextMesh.set_FontSize);

    B15:
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B10;

    B19:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        TailCall(Sekai.UI.CustomTextMesh.set_FontSize);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

}
