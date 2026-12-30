using System.Linq;
using Content.Shared.Audio;
using Content.Shared.EntityConditions;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Audio.Effects;
using Robust.Shared.Audio.Sources;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Prototypes;

namespace Content.Client.Audio;

/// <summary>
/// This handles...
/// </summary>
public sealed partial class ReverbSystem : EntitySystem
{
    [Dependency] private IPlayerManager _playerManager = default!;

    [Dependency] private SharedEntityConditionsSystem _conditions = default!;
    [Dependency] private SharedAudioSystem _audio = default!;


    private readonly Dictionary<ProtoId<AudioPresetPrototype>, IAuxiliaryAudio> _slots = new();

    private ConditionalAudioEffectPrototype? GetReverb(EntityUid uid)
    {
        var effects = ProtoMan.EnumeratePrototypes<ConditionalAudioEffectPrototype>().ToList();
        effects.Sort((x, y) => y.Priority.CompareTo(x.Priority));

        foreach (var amb in effects)
        {
            if (!_conditions.TryConditions(uid, amb.Conditions))
            {
                continue;
            }

            return amb;
        }

        return null;
    }

    private IAuxiliaryAudio GetSlot(ProtoId<AudioPresetPrototype> preset)
    {
        if (_slots.TryGetValue(preset, out var slot))
            return slot;

        var effect = _audio.CreateEffect();
        _audio.SetEffectPreset(effect.Entity, effect.Component, ProtoMan.Index(preset));

        var aux = _audio.CreateAuxiliary();
        _audio.SetEffect(aux.Entity, aux.Component, effect.Entity);
        slot = aux.Component.Auxiliary;

        Del(effect.Entity);
        Del(aux.Entity);

        _slots[preset] = slot;
        return slot;
    }

    public override void FrameUpdate(float frameTime)
    {
        var attached = _playerManager.LocalSession?.AttachedEntity;
        if (attached == null)
            return;

        var reverb = GetReverb(attached.Value);

        var query = AllEntityQuery<AudioComponent>();
        while (query.MoveNext(out var uid, out var audio))
        {
            if (audio.Auxiliary != null)
                continue;

            IAudioSource source = audio;
            if (audio.Global)
            {
                source.SetAuxiliary(null);
                continue;
            }

            if (reverb == null)
            {
                source.SetAuxiliary(null);
                continue;
            }

            source.SetAuxiliary(GetSlot(reverb.Preset));
        }
    }
}
