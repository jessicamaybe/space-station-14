using Content.Shared.EntityConditions;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;

namespace Content.Shared.Audio;

/// <summary>
/// Attaches a rules prototype to sound files to play ambience.
/// </summary>
[Prototype]
public sealed partial class ConditionalAudioEffectPrototype : IPrototype
{
    [IdDataField] public string ID { get; private set; } = string.Empty;

    /// <summary>
    /// Traditionally you'd prioritise most rules to least as priority but in our case we'll just be explicit.
    /// </summary>
    [DataField]
    public int Priority = 0;

    [DataField(required: true)]
    public ProtoId<AudioPresetPrototype> Preset = default!;

    [DataField]
    public EntityCondition[]? Conditions;
}
