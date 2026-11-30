// Sekai.SpecialTrainingResultSubWindowDialog
namespace Sekai;

class SpecialTrainingResultSubWindowDialog
{
    public SpecialTrainingResultSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PracticeResultDialogBase<object>..ctor);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PracticeResultDialogBase<object>..ctor);
    }

    protected override void InitializeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        PracticeResultDialogBase<object>.InitializeView(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UIPartsNumberChanger.SetUp(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localPosition;
        TailCall(UnityEngine.Transform.set_localPosition);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void SetupEffectView()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsNumberChanger.SetUp(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsNumberChanger.SetUp(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public override UniTask ShowAsync()
    {
        // Async MoveNext: 1616 bytes, 101 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.SubWindowDialog.ShowAsync x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override string get_EffectCueName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected override string get_VoicePrefix()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
