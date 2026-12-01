// Sekai.Mysekai.CraftResultSubWindowDialog
namespace Sekai.Mysekai;

class CraftResultSubWindowDialog
{
    public CraftResultSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private Vector3 CalcScale()
    {
        Mysekai.CraftResultSubWindowDialog.GetBaseSize(/* … */);
        Mysekai.CraftResultSubWindowDialog.GetItemImageHeight(/* … */);
        Mysekai.CraftResultSubWindowDialog.GetItemImageWidth(/* … */);
        // fcmp s1, s2
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        return Result();
    }

    private Vector2 GetBaseSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B11:
        UnresolvedCall();
    }

    private float GetItemImageHeight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        return Result();

    B14:
        UnresolvedCall();
    }

    private float GetItemImageWidth()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        return Result();

    B14:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B3:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.DialogBase.Open);

    B4:
        UnresolvedCall();
    }

    private UniTask PlayMysekaiRankGaugeAsync()
    {
        // Async MoveNext: 1008 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.UIPartsMysekaiRankGauge.SetupAsync x1
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(CraftResultSubWindowDialog.CraftResultData craftResultData, float previewScale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.CraftResultSubWindowDialog.SetupItemImage(/* … */);
        Mysekai.CraftResultSubWindowDialog.SetupCraftCount(/* … */);
        Mysekai.CraftResultSubWindowDialog.SetupFirstCraftBonus(/* … */);
        if (x8 == 0) goto B6;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B6;
        CallIndirect(x9);
        Mysekai.CraftResultSubWindowDialog.SetupMysekaiRankGauge(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupCraftCount(CraftResultSubWindowDialog.CraftResultData craftResultData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.GE) goto B7;
        if (x20 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B10:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupFirstCraftBonus(CraftResultSubWindowDialog.CraftResultData craftResultData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        UIPartsBalloon.set_Enable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiRankObtainedExp(/* … */);
        if (x0 == 0) goto B8;
        goto B24;

    B8:

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B12:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B18;
        UIPartsBalloon.set_MessageText(/* … */);

    B27:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupItemImage(CraftResultSubWindowDialog.CraftResultData craftResultData, float previewScale)
    {
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.UI.Graphic.rectTransform;
        Mysekai.CraftResultSubWindowDialog.GetBaseSize(/* … */);
        Mysekai.CraftResultSubWindowDialog.GetItemImageHeight(/* … */);
        Mysekai.CraftResultSubWindowDialog.GetItemImageWidth(/* … */);
        // fcmp s1, s2
        if (ArmCondition.LE) goto B5;
        goto B6;

    B5:

    B6:
        if (x20 == 0) goto B10;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        UnresolvedCall();
    }

    private void SetupMysekaiRankExp()
    {
        if (x8 == 0) goto B3;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B3;
        CallIndirect(x9);
        return;

    B3:
        UnresolvedCall();
    }

    private void SetupMysekaiRankGauge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRankModel>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRankGaugeViewDataModel>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.UIPartsMysekaiRankGauge.Setup);

    B9:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

}
