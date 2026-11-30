// Sekai.CharacterArchiveLiveCategoryReleaseConditionDialog
namespace Sekai;

class CharacterArchiveLiveCategoryReleaseConditionDialog
{
    public CharacterArchiveLiveCategoryReleaseConditionDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        TailJumpIndirect(x2);
    }

    public void Initialize(string firstPhrase, string secondPhrase, IReadOnlyList<string> releaseConditions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        System.String.Join(/* … */);
        if (x21 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.CharacterArchiveLiveCategoryReleaseConditionDialog.InitializeWindowSize);

    B6:
        UnresolvedCall();
    }

    private void InitializeWindowSize(IReadOnlyList<string> releaseConditions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.LT) goto B18;

    B8:
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.BoxCollider2D.size;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Collider2D.offset;
        if (x0 == 0) goto B19;
        UnityEngine.BoxCollider2D.set_size(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Collider2D.set_offset);

    B17:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.GE) goto B8;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

}
