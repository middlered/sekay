// Sekai.AssetBundleStream
namespace Sekai;

class AssetBundleStream
{
    public AssetBundleStream(FileStream fileStream)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.IO.Stream>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void Dispose(bool disposing)
    {
        if (w1 == 0) goto B8;
        if (x0 == 0) goto B4;
        System.IO.Stream.Dispose(/* … */);

    B8:
        TailCall(System.IO.Stream.Dispose);

    B4:
        UnresolvedCall();
    }

    public override void Flush()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        // cmp x20, #0x7f
        if (ArmCondition.GT) goto B21;
        // cmp w8, w21
        if (w8 == 0) goto B13;
        // cmp w8, #4
        if (ArmCondition.GT) goto B10;
        goto B7;

    B6:
        // cmp w13, #0
        // cmp x10, x9
        if (ArmCondition.EQ) goto B10;

    B7:
        // cmp x13, #0x80
        if (ArmCondition.GT) goto B10;
        if (x19 != 0) goto B6;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;

    B10:
        // cmp w8, w1
        if (ArmCondition.GT) goto B21;

    B20:
        CP.SystemUtility.InvertedBytesAB(/* … */);

    B21:
        return Result();

    B13:
        // cmp w8, w1
        if (ArmCondition.LE) goto B20;
        goto B21;

    B15:
        UnresolvedCall();
    }

    public override int ReadByte()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B10;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        if (w2 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x4);

    B3:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // cmp x0, #3
        return Result();

    B5:
        UnresolvedCall();
    }

    public override void SetLength(long value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x5);

    B5:
        UnresolvedCall();
    }

    public override bool get_CanRead()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public override bool get_CanSeek()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public override bool get_CanWrite()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public override long get_Length()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    public override long get_Position()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    public override void set_Position(long value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}
