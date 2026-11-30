// Sekai.InsertNoticeStateBase
namespace Sekai;

class InsertNoticeStateBase
{
    public InsertNoticeStateBase(ScreenLayerInsertNoti owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void OnUpdate()
    {
        return;
    }

    protected ScreenLayerInsertNoti get_Owner()
    {
        return Result();
    }

}
