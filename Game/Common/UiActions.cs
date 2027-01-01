using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>The input actions the interface reads, on top of the ones Core's controls ask about.</summary>
public static class UiActions
{
    public static readonly StringName ReleaseMouse = "release_mouse";
    public static readonly StringName ToggleHelp = "toggle_help";
    public static readonly StringName ToggleStationStatus = "toggle_station_status";
    public static readonly StringName ToggleStructureOverlay = "toggle_structure_overlay";
    public static readonly StringName ToggleMaterialOverlay = "toggle_material_overlay";
    public static readonly StringName SendFeedback = "send_feedback";
    public static readonly StringName NextHauler = "next_hauler";
    public static readonly StringName ClearBerth = "clear_berth";
    public static readonly StringName BatchPreview = "batch_preview";
    public static readonly StringName BoardShuttle = "board_shuttle";
    public static readonly StringName LaunchShuttle = "launch_shuttle";
    public static readonly StringName LongRangeScan = "long_range_scan";
    public static readonly StringName ClosePass = "close_pass";
    public static readonly StringName TowLock = "tow_lock";
    public static readonly StringName TowPulse = "tow_pulse";
    public static readonly StringName TowRelease = "tow_release";
    public static readonly StringName EndDay = "end_day";
    public static readonly StringName ShortSleep = "short_sleep";
    public static readonly StringName FullSleep = "full_sleep";
    public static readonly StringName Cook = "cook";
    public static readonly StringName ReviewFinds = "review_finds";
    public static readonly StringName PriceBoard = "price_board";
    public static readonly StringName OpenTender = "open_tender";
    public static readonly StringName TenderSell = "tender_sell";
    public static readonly StringName OpenSupplies = "open_supplies";
    public static readonly StringName SupplyUp = "supply_up";
    public static readonly StringName SupplyDown = "supply_down";
    public static readonly StringName SupplyLeft = "supply_left";
    public static readonly StringName SupplyRight = "supply_right";
    public static readonly StringName BuySupply = "buy_supply";
    public static readonly StringName OpenCatalogue = "open_catalogue";
    public static readonly StringName ClosePage = "close_page";
    public static readonly StringName FieldStrip = "field_strip";
    public static readonly StringName RingMap = "ring_map";
    public static readonly StringName SaveGame = "save_game";
    public static readonly StringName LoadGame = "load_game";
    public static readonly StringName ReadRecords = "read_records";

    /// <summary>Every action above. The controls file must bind each one.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        ReleaseMouse, ToggleHelp, ToggleStationStatus, ToggleStructureOverlay, ToggleMaterialOverlay,
        SendFeedback, NextHauler,
        ClearBerth, BatchPreview, BoardShuttle, LaunchShuttle, LongRangeScan, ClosePass, TowLock, TowPulse, TowRelease,
        EndDay, ShortSleep, FullSleep, Cook, ReviewFinds, PriceBoard, OpenTender, TenderSell, OpenSupplies,
        SupplyUp, SupplyDown, SupplyLeft, SupplyRight,
        BuySupply, OpenCatalogue, FieldStrip, RingMap, SaveGame, LoadGame, ReadRecords,
    ];
}
