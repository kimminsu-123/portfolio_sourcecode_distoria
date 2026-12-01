using ProjectAAA.Core.FSM;

namespace ProjectAAA.Mob.Normal
{
    public enum StateStatus
    {
        Pending,
        Running,
        Completed
    }
    
    public class MonsterState : IState
    {
        public StateStatus Status { get; protected set; }
        
        protected MonsterBase MonsterBase { get; private set; }
        
        public MonsterState(MonsterBase monsterBase)
        {
            MonsterBase = monsterBase;
        }

        public virtual void EnterState() {}
        public virtual void UpdateState() {}
        public virtual void FixedUpdateState() {}
        public virtual void ExitState() {}
    }
}