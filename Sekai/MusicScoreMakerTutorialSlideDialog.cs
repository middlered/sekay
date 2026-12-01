// Sekai.MusicScoreMakerTutorialSlideDialog
namespace Sekai;

class MusicScoreMakerTutorialSlideDialog
{
    public MusicScoreMakerTutorialSlideDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        DialogBase.Close(/* … */);
        TailCall(Sekai.MusicScoreMakerTutorialSlideDialog.DisposeTopicButtons);
    }

    private void DisposeTopicButtons()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B3:
        if (w8 == 0) goto B17;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B5:
        if (w8 == 0) goto B19;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B7:
        if (w8 == 0) goto B21;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B9:
        if (w8 == 0) goto B23;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B11:
        if (w8 == 0) goto B25;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B13:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B16:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B4;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B18:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B6;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B20:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B8;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B22:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B10;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B24:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B12;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B26:
        return;
    }

    private void OnClickFaq()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = EnvironmentConfig.SekaiWebDomain;
        System.String.Concat(/* … */);
        if (w9 == 0) goto B6;
        TailCall(UnityEngine.Application.OpenURL);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Application.OpenURL);
    }

    private void SetupTopicButtons()
    {
        // Generated implementations: 5, 600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        if (w8 == 0) goto B17;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B7:
        if (w8 == 0) goto B19;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B11:
        if (w8 == 0) goto B23;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B13:
        if (w8 == 0) goto B25;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B14;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B26:
        return;
    }

    public static MusicScoreMakerTutorialSlideDialog Show()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowTutorialSlide(string topicKey)
    {
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.GetRuleSlideType(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void Start()
    {
        TailCall(Sekai.MusicScoreMakerTutorialSlideDialog.SetupTopicButtons);
    }

}
