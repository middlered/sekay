// Sekai.Mysekai.MysekaiScreenShotCreator
namespace Sekai.Mysekai;

class MysekaiScreenShotCreator
{
    public MysekaiScreenShotCreator(Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        goto B6;
    }

    public Texture2D CaptureScreenShot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B5:
        if (w8 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Camera.pixelWidth;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Camera.pixelHeight;
        TailCall(Sekai.Mysekai.MysekaiScreenShotCreator.CaptureScreenShot);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        goto B6;

    B19:
        UnresolvedCall();
    }

    public Texture2D CaptureScreenShot(int width, int height)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B22;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        _ = UnityEngine.RenderTexture.active;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Camera.pixelWidth;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Camera.pixelHeight;
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Camera.targetTexture;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.MysekaiRoadDrawManager.Render(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Mysekai.MysekaiFenceDrawManager.Render(/* … */);

    B15:
        if (x0 == 0) goto B26;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Camera.Render(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.Camera.set_targetTexture(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        Mysekai.MysekaiScreenShotCreator.GetRect(/* … */);
        if (x24 == 0) goto B29;
        UnityEngine.Texture2D.ReadPixels(/* … */);
        UnityEngine.Texture2D.Apply(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Destroy(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B59;

    B24:
        UnresolvedCall();
        goto B59;

    B25:
        UnresolvedCall();
        goto B59;

    B26:
        UnresolvedCall();
        goto B59;

    B27:
        UnresolvedCall();
        goto B59;

    B28:
        UnresolvedCall();
        goto B59;

    B29:
        UnresolvedCall();
        goto B59;

    B30:
        UnresolvedCall();
        goto B59;

    B31:
        UnresolvedCall();
        goto B59;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CP.LogUtility.LogException(/* … */);
        goto B22;

    B58:
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Texture2D CropTexture(Texture2D screenShot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B8;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B9;
        CallIndirect(x9);
        // fcmp s0, s1
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w8, #0
        goto B10;

    B8:
        return Result();

    B9:
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s0, s1
        CallIndirect(x9);
        // cmp w8, #0

    B10:
        TailCall(Sekai.ScreenShotUtility.CropTexture);

    B11:
        UnresolvedCall();
    }

    public string EncodePresetTexture(Texture2D texture)
    {
        UnityEngine.ImageConversion.EncodeToJPG(/* … */);
        TailCall(CP.Base64Utility.Encode);
    }

    private Rect GetRect(int width, int height, RenderTexture rt)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Camera.pixelWidth;
        if (x0 == 0) goto B8;
        // cmp w22, #0
        _ = UnityEngine.Camera.pixelHeight;
        // cmp w8, #0
        // cmn w22, #1
        // cmn w8, #1
        if (x19 == 0) goto B8;
        CallIndirect(x9);
        // fcmp s12, s0
        if (ArmCondition.LT) goto B5;
        CallIndirect(x9);

    B5:
        CallIndirect(x9);
        // fcmp s12, s0
        if (ArmCondition.LT) goto B7;
        CallIndirect(x9);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
