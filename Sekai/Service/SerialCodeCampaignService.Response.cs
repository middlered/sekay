// Sekai.Service.SerialCodeCampaignService.Response
namespace Sekai.Service;

class SerialCodeCampaignService.Response
{
    public Response(int alreadyProcessedCount, int processedCount, MasterSerialCodeCampaignRewardModel[] rewards, bool hasReceivedArea, ReleasedActionSets[] receivedActionSets, UserResource[] receivedCostume3DUserResourcesWithoutHairStyle, UserResource[] receivedHairStyleUserResources)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public int get_AlreadyProcessedCount()
    {
        return Result();
    }

    public bool get_HasReceivedArea()
    {
        return Result();
    }

    public int get_ProcessedCount()
    {
        return Result();
    }

    public ReleasedActionSets[] get_ReceivedActionSets()
    {
        return Result();
    }

    public UserResource[] get_ReceivedCostume3DUserResourcesWithoutHairStyle()
    {
        return Result();
    }

    public UserResource[] get_ReceivedHairStyleUserResources()
    {
        return Result();
    }

    public MasterSerialCodeCampaignRewardModel[] get_Rewards()
    {
        return Result();
    }

    private void set_ReceivedCostume3DUserResourcesWithoutHairStyle(UserResource[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ReceivedHairStyleUserResources(UserResource[] value)
    {
        TailCall(Unresolved);
    }

}
