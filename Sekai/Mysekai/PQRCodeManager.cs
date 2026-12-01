// Sekai.Mysekai.PQRCodeManager
namespace Sekai.Mysekai;

class PQRCodeManager
{
    public PQRCodeManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Create(string inputString, Texture2D texture)
    {
        if (x2 == 0) goto B2;
        CallIndirect(x9);
        CallIndirect(x9);
        Mysekai.PQRCodeManager.Write(/* … */);
        UnityEngine.Texture2D.SetPixels32(/* … */);
        TailCall(UnityEngine.Texture2D.Apply);

    B2:
        UnresolvedCall();
    }

    public string ReadQRCode(WebCamTexture cameraTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ZXing.BarcodeReader>(/* … */);
        if (x19 == 0) goto B5;
        UnityEngine.WebCamTexture.GetPixels32(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B5;
        ZXing.BarcodeReader.Decode(/* … */);
        // cmp x0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.PQRCodeManager.ReadQRCode(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        System.Int64.Parse(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiUtility.JoinSelectMysekai(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.WebCamTexture.Stop(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B21;
        TailCall(UnityEngine.Object.Destroy);

    B20:
        return;

    B21:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
    }

    private Color32[] Write(string content, int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ZXing.BarcodeWriter>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<ZXing.QrCode.QrCodeEncodingOptions>(/* … */);
        if (x23 == 0) goto B5;
        ZXing.Common.EncodingOptions.set_Height(/* … */);
        ZXing.Common.EncodingOptions.set_Width(/* … */);
        UnresolvedCall();
        ZXing.BarcodeWriter<__Il2CppFullySharedGenericType>.Write(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

}
