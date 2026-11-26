using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Kit;
using QuietToilet.Core;
using UnityEngine;

namespace QuietToilet.Adapters;

/// <summary>Waits for the game's tables to load, then hands the toilet sounds found in them to the sound gate.</summary>
public sealed class QuietTicker : MonoBehaviour
{
    private const float PollSeconds = 2f;
    private const int MaxPolls = 60;
    private const int MaxLoggedFailures = 3;

    internal static IReadOnlyList<string> ActionKeywords = Array.Empty<string>();
    internal static IReadOnlyList<string> ExtraPaths = Array.Empty<string>();
    internal static Action<string> Log = _ => { };
    private static readonly double LoadedAt = Clock.Now;

    /// <summary>
    /// Real seconds since the mod loaded, from the Toolkit clock. Counted from load so a float keeps its precision
    /// however long the computer has been on.
    /// </summary>
    internal static float Now => (float)(Clock.Now - LoadedAt);
    private static QuietTicker? _current;
    private float _nextPoll;
    private int _polls;
    private int _failures;
    private int? _lastActionCount;

    public QuietTicker(IntPtr pointer) : base(pointer)
    {
        _current = this;
    }

    /// <summary>
    /// The toilet words or extra paths changed: read the tables again. The last count read is kept, so tables that
    /// already settled are adopted at the next poll.
    /// </summary>
    internal static void Rescan()
    {
        if (_current is not { } ticker) return;

        ticker._polls = 0;
        ticker._nextPoll = 0;
        ticker.enabled = true;
    }

    private void Update()
    {
        var now = Now;

        if (now < _nextPoll) return;

        _nextPoll = now + PollSeconds;
        _polls++;

        if (TryAdopt())
        {
            Finish();
        }
        else if (_polls >= MaxPolls)
        {
            Log($"the game's actions still had not loaded after {MaxPolls * PollSeconds:0} seconds, so only PathKeywords and ExtraEventPaths are muted");
            Finish();
        }
    }

    // Disabled so Unity stops calling Update, which crosses from native into managed code every frame.
    private void Finish() => enabled = false;

    private bool TryAdopt()
    {
        try
        {
            var previousActionCount = _lastActionCount;
            var tables = GameTables.TryRead();

            _lastActionCount = tables?.Actions.Count;

            if (tables is not { } read) return false;

            var found = MuteRules.FindToiletSounds(read.Actions, read.Voices, ActionKeywords);

            if (!MuteRules.AreTablesSettled(previousActionCount, read.Actions.Count, read.Voices.Count, found.ToiletActionIds.Count)) return false;

            Adopt(found, read.Actions, read.Voices.Count);

            return true;
        }
        catch (Exception ex)
        {
            _lastActionCount = null;
            _failures++;

            if (_failures <= MaxLoggedFailures) Log($"could not read the game's action tables yet, retrying (attempt {_failures}): {ex}");

            return false;
        }
    }

    private static void Adopt(ToiletSounds found, IReadOnlyList<ActionSound> actions, int voiceCount)
    {
        var plan = MuteRules.Plan(found, ExtraPaths);

        SoundGate.MuteKnownPaths(plan);

        foreach (var action in actions.Where(action => found.ToiletActionIds.Contains(action.ActionId)))
        {
            Log($"toilet action {action.ActionId}: {NamesOf(action)} sound={action.FmodPath ?? "none"}");
        }

        Log($"read {actions.Count} actions and {voiceCount} voices; {found.ToiletActionIds.Count} toilet actions; muting [{string.Join(", ", plan.MutedPaths)}]");

        foreach (var (path, otherIds) in plan.Overridden)
        {
            Log($"{path} muted anyway via ExtraEventPaths, so these go quiet too: {Describe(actions, otherIds)}");
        }

        foreach (var (path, otherIds) in plan.LeftAlone)
        {
            Log($"{path} left alone because these actions use it too: {Describe(actions, otherIds)}");
        }
    }

    private static string Describe(IReadOnlyList<ActionSound> actions, IReadOnlyList<int> ids) =>
        string.Join("; ", actions.Where(action => ids.Contains(action.ActionId)).Select(action => $"{action.ActionId} ({NamesOf(action)})"));

    private static string NamesOf(ActionSound action) => string.Join(" | ", action.Names.Where(name => !string.IsNullOrEmpty(name)));
}
