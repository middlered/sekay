// Sekai.MusicDifficultyUnlockSubWindowDialog
namespace Sekai;

class MusicDifficultyUnlockSubWindowDialog
{
    public MusicDifficultyUnlockSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Open()
    {
        return;
    }

    public override void OpenFromChain()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    public void Setup(MasterMusicAllModel masterMusic, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B29;
        System.String.ToUpper(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x23 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        ColorUtility.GetDifficultyColor(/* … */);
        UnityEngine.ColorUtility.ToHtmlStringRGB(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B33;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B38;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B39;
        _ = MasterMusicModel.Title;
        if (x22 == 0) goto B40;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B18:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x23 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B42;
        UnresolvedCall();
        if (x21 == 0) goto B43;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B82:
        DialogBase.Open(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B79;

    B30:
        UnresolvedCall();
        goto B79;

    B31:
        UnresolvedCall();
        goto B79;

    B32:
        UnresolvedCall();
        goto B79;

    B33:
        UnresolvedCall();
        goto B79;

    B34:
        UnresolvedCall();
        goto B79;

    B35:
        UnresolvedCall();
        goto B79;

    B36:
        UnresolvedCall();
        goto B79;

    B37:
        UnresolvedCall();
        goto B79;

    B38:
        UnresolvedCall();
        goto B79;

    B39:
        UnresolvedCall();
        goto B79;

    B40:
        UnresolvedCall();
        goto B79;

    B41:
        UnresolvedCall();
        goto B79;

    B42:
        UnresolvedCall();
        goto B79;

    B43:
        UnresolvedCall();
        goto B79;

    B44:
        UnresolvedCall();
        goto B79;

    B45:
        UnresolvedCall();
        goto B79;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        goto B79;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        goto B79;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        CP.LogUtility.LogException(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B82;
        goto B28;

    B78:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterMusicDifficulty masterMusicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        _ = MasterMusicDifficulty.MusicDifficulty;
        TailCall(Sekai.MusicDifficultyUnlockSubWindowDialog.Setup);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterMusicDifficulty masterMusicDifficulty, DialogBase.OpenSE se)
    {
        TailCall(Sekai.MusicDifficultyUnlockSubWindowDialog.Setup);
    }

}
