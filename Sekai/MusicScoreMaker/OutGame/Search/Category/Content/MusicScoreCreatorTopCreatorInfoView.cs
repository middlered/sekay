// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopCreatorInfoView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreCreatorTopCreatorInfoView
{
    public MusicScoreCreatorTopCreatorInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopCreatorInfoView.RemoveBeforeHonorImages);
    }

    public void RefreshName(MusicScoreCreatorInfoData data)
    {
        if (x1 == 0) goto B3;
        Utility.UserDataUtility.GetResolvedDisplayUserName(/* … */);
        if (x19 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    private void RemoveBeforeHonorImages()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        goto B5;

    B4:
        if (x8 == 0) goto B26;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B25;
        if (x20 == 0) goto B4;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B14;
        goto B26;

    B13:
        CallIndirect(x8);
        if (x8 == 0) goto B26;

    B14:
        // cmp x21, x9
        if (ArmCondition.HS) goto B27;
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B23;
        goto B26;

    B22:
        CallIndirect(x8);
        if (x8 == 0) goto B26;

    B23:
        // cmp x21, x9
        if (ArmCondition.HS) goto B27;
        UnresolvedCall();
        goto B4;

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void Setup(MusicScoreCreatorInfoData data, Action onClickToProfileButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B13;
        Utility.UserDataUtility.GetResolvedDisplayUserName(/* … */);
        if (x22 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B13;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);

    B7:
        if (x8 != 0) goto B10;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopCreatorInfoView.RemoveBeforeHonorImages(/* … */);
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopCreatorInfoView.SetupHonors(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupHonors(HonorInfo[] infos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B8;

    B5:
        // cmp w25, w8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();

    B7:
        // cmp w8, w9
        if (ArmCondition.GE) goto B24;

    B8:
        if (x0 == 0) goto B39;
        _ = Honor.HonorInfo.IsValid;
        if (w0 == 0) goto B7;
        // cmp w24, w8
        if (ArmCondition.HS) goto B40;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B16;
        if (x8 != 0) goto B17;
        goto B39;

    B16:
        if (x8 == 0) goto B39;

    B17:
        // cmp w25, w9
        if (ArmCondition.HS) goto B40;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        HonorUtility.Instantiate(/* … */);
        if (x26 == 0) goto B39;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B5;
        goto B37;

    B24:
        if (x24 == 0) goto B39;
        goto B29;

    B26:
        // cmp x25, x8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();

    B28:
        if (x24 == 0) goto B39;

    B29:
        // cmp x20, x8
        if (ArmCondition.GE) goto B38;
        if (x8 != 0) goto B28;
        if (x8 == 0) goto B39;
        // cmp x25, x9
        if (ArmCondition.HS) goto B40;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 != 0) goto B26;

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

}
