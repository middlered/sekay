// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerNoteAndComboCountDialog
{
    public MusicScoreMakerNoteAndComboCountDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void LoadJacket(int musicId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x0 == 0) goto B21;
        UI.UITextureLoader.Unload(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;

    B15:
        if (x19 == 0) goto B21;

    B16:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        if (x19 != 0) goto B16;

    B21:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetChangeRateSectionVisible(bool visible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(NoteAndComboCountInfo countInfo, int musicId, string estimatedDifficultyDisplayText, int durationSec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B3:
        if (w8 == 0) goto B20;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B5:
        if (w8 == 0) goto B23;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B7:
        if (w9 == 0) goto B26;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B9:
        if (w9 == 0) goto B29;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B11:
        if (w9 == 0) goto B32;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B13:
        if (w9 == 0) goto B35;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;
        goto B38;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B18:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (w8 != 0) goto B4;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B21:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B24:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (w9 != 0) goto B8;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B27:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (w9 != 0) goto B10;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B30:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (w9 != 0) goto B12;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B33:
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (w9 != 0) goto B14;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B36:
        if (x0 == 0) goto B39;
        CallIndirect(x9);

    B38:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog.SetupDifficultyThresholdDisplay(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog.LoadJacket);

    B39:
        UnresolvedCall();
    }

    public void SetupChangeRate(Nullable<float> changeRate, float threshold)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B26;

    B4:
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B11;

    B10:

    B11:
        if (x20 == 0) goto B42;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B17:
        if (w8 == 0) goto B41;

    B18:
        System.Math.Round(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.Math.Round(/* … */);
        // fcmp s9, s0
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B42;
        CallIndirect(x9);

    B26:
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B38;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B42;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B33:
        if (w8 == 0) goto B43;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B42;
        CallIndirect(x9);

    B38:
        return;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B41:
        UnresolvedCall();
        goto B18;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupDifficultyThresholdDisplay(int durationSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.GetLevelDesignMaxValuesFromDuration(/* … */);
        if (x8 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.LT) goto B62;
        if (x0 == 0) goto B61;
        if (w8 == 0) goto B63;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B63;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B23;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B16:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B63;
        if (x0 == 0) goto B61;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B63;
        if (x0 == 0) goto B61;
        UIPartsMusicDifficultyLabel.Show(/* … */);

    B23:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B63;
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B33;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B29:
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B63;
        if (x0 == 0) goto B61;
        CallIndirect(x9);

    B33:
        if (x8 == 0) goto B61;
        goto B37;

    B35:
        CallIndirect(x9);

    B36:
        if (x8 == 0) goto B61;

    B37:
        // cmp x28, x8
        if (ArmCondition.GE) goto B62;
        // cmp w26, w8
        if (ArmCondition.HS) goto B63;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B63;
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;
        goto B52;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B45:
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B61;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B61;
        UIPartsMusicDifficultyLabel.Show(/* … */);

    B52:
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B63;
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;
        goto B58;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B58:
        if (x8 == 0) goto B61;
        // cmp x28, x9
        if (ArmCondition.HS) goto B63;
        if (x0 != 0) goto B35;

    B61:
        UnresolvedCall();

    B62:
        return;

    B63:
        UnresolvedCall();
    }

}
