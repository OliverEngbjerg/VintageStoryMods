using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace VintageStoryMods;

public class TestMod : ModSystem
{
    private ICoreClientAPI _api;
    private readonly List<long> _listenerIds = [];
    private const string ChestHighlightMenuHotKeyCode = "chesthighlightmenu";

    public override void StartClientSide(ICoreClientAPI api)
    {
        _api = api;

        base.StartClientSide(api);

        SetHotKeyHandlers();
        RegisterEvents();

        api.ChatCommands.Create("r").RequiresPlayer().RequiresPrivilege(Privilege.chat).HandleWith(_ =>
        {
            SetHotKeyHandlers();
            UnregisterEvents();
            RegisterEvents();
            return TextCommandResult.Success();
        });
    }

    private void SetHotKeyHandlers()
    {
        _api.Input.RegisterHotKey(ChestHighlightMenuHotKeyCode, "Chest highlighter search", GlKeys.L);
        _api.Input.SetHotKeyHandler(ChestHighlightMenuHotKeyCode, ChestHighlightMenu);
    }

    private void RegisterEvents()
    {
        _listenerIds.Add(_api.Event.RegisterGameTickListener(TickEventHandler, 50));
    }

    private void UnregisterEvents()
    {
        foreach (var id in _listenerIds)
        {
            _api.Event.UnregisterGameTickListener(id);
        }
    }

    private void TickEventHandler(float dt)
    {
        HighlightAimBlock();
    }

    private void HighlightAimBlock()
    {
        var player = _api.World.Player;
        var blockPos = player?.CurrentBlockSelection?.Position;

        if (blockPos is null) return;

        _api.World.HighlightBlocks(player, 0, [blockPos], [ColorUtil.ToRgba(150, 255, 255, 255)]);
    }

    private bool ChestHighlightMenu(KeyCombination keyCombination)
    {
        var bounds = new ElementBounds()
        
        _api.Gui.CreateCompo("hej hej", )
    }
}