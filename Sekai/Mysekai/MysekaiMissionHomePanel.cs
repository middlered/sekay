// Sekai.Mysekai.MysekaiMissionHomePanel
namespace Sekai.Mysekai;

class MysekaiMissionHomePanel
{
    public MysekaiMissionHomePanel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LoadClearEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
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
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B34;

    B15:
        UnresolvedCall();
        goto B34;

    B16:
        UnresolvedCall();
        goto B34;

    B17:
        UnresolvedCall();
        goto B34;

    B18:
        UnresolvedCall();
        goto B34;

    B19:
        UnresolvedCall();
        goto B34;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(CP.LogUtility.LogException);

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateContent(MysekaiMissionViewData viewdata, bool childMissionReceiveAvailable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B3:
        Mysekai.MysekaiMissionHomePanel.LoadClearEffect(/* … */);

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        // cmp w9, w23
        // cmp w9, #0
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B47;
        if (w9 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B47:
        if (w9 == 0) goto B53;

    B48:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;

    B21:
        if (w20 == 0) goto B38;

    B49:
        if (x0 == 0) goto B41;
        _ = UnityEngine.GameObject.activeSelf;
        goto B39;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;
        goto B4;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B25:
        if (x0 == 0) goto B41;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B41;
        // cmp w9, #1
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        SoundManager.PlaySEOneShot(/* … */);

    B31:
        if (x8 == 0) goto B41;

    B32:
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B48;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B35:
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 != 0) goto B49;

    B38:

    B39:
        if (x21 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B41:
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

}
