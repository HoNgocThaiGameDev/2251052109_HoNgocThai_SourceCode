// Triggers that drive transitions between states.
namespace HGO.Core.FSM
{
    public enum AnimationEvent
    {
        OnMove,
        OnStopMove,
        OnAttack,
        OnSkill,
        OnSkillEnded,
        OnReceiveDamage,
        OnDie
    }
}
