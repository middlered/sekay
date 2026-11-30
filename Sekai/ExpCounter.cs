// Sekai.ExpCounter
namespace Sekai;

class ExpCounter
{
    public ExpCounter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void UpdateExp(int exp)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsGaugeExp.Setup);

    B2:
        UnresolvedCall();
    }

    public int get_ExpNeedNextLv()
    {
        return Result();
    }

    public int get_ExpNeedNowLv()
    {
        return Result();
    }

    public int get_LvMax()
    {
        return Result();
    }

    public int get_LvNow()
    {
        return Result();
    }

    public void set_ExpNeedNextLv(int value)
    {
        return;
    }

    public void set_ExpNeedNowLv(int value)
    {
        return;
    }

    public void set_LvMax(int value)
    {
        return;
    }

    public void set_LvNow(int value)
    {
        return;
    }

}
