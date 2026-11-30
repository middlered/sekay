// Sekai.Mysekai.SiteLayoutedDataBase
namespace Sekai.Mysekai;

class SiteLayoutedDataBase
{
    public SiteLayoutedDataBase(int id)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public virtual void DecrementLayoutedCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        return;
    }

    public virtual void IncrementLayoutedCount()
    {
        return;
    }

    public bool get_IsEmpty()
    {
        // cmp w8, #1
        return Result();
    }

    public int get_LayoutedCount()
    {
        return Result();
    }

    private void set_LayoutedCount(int value)
    {
        return;
    }

}
