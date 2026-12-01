// Sekai.ArchiveEventStoryDetailDialog
namespace Sekai;

class ArchiveEventStoryDetailDialog
{
    public ArchiveEventStoryDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void SetActiveDateAndTimeObjects(bool active)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetStartDateText(long startTimeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B7:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(ArchiveEventStoryDetailDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x0 == 0) goto B27;
        // cmp x21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B7;

    B10:
        // cmp x21, #1
        if (ArmCondition.LT) goto B12;
        ArchiveEventStoryDetailDialog.SetStartDateText(/* … */);

    B12:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        EpisodeCharacterCell.ViewData.SetShowsLine(/* … */);

    B14:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B26;
        EpisodeCharacterCell.Setup(/* … */);
        goto B16;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
