// Sekai.AssetBundleDownloadHandler
namespace Sekai;

class AssetBundleDownloadHandler
{
    public AssetBundleDownloadHandler(string path, byte[] buffer, int fileSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<UnityEngine.Networking.DownloadHandlerScript>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.FileStream>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Abort()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Unresolved);

    B2:
        return;
    }

    public void Close()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Unresolved);

    B2:
        return;
    }

    protected override void CompleteContent()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        UnresolvedCall();
        return;

    B3:
        UnresolvedCall();
    }

    protected override float GetProgress()
    {
        if (w8 == 0) goto B2;
        // fcmp s0, s1
        return Result();

    B2:
        return Result();
    }

    protected override void ReceiveContentLength(int contentLength)
    {
        return;
    }

    protected override bool ReceiveData(byte[] data, int dataLength)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.LogUtility.LogException(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        System.String.Contains(/* … */);
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator WaitComplete()
    {
        // Generated implementations: 6, 592 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public float get_Progress()
    {
        TailJumpIndirect(x2);
    }

    public AssetBundleDownloadHandler.WriteStatus get_Status()
    {
        return Result();
    }

}
