using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace VintageStoryMods;

public class TestMod : ModSystem
{
    public override void StartClientSide(ICoreClientAPI api)
    {
        base.StartClientSide(api);
        
        api.ShowChatMessage("Hello people!!!");
    }
}