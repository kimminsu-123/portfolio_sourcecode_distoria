using System;
using System.Collections.Generic;
using System.Linq;
using ProjectAAA.Core.FSM;
using ProjectAAA.Utils;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.Mob.Normal
{
    public class IdleState : MonsterState
    {
        private readonly MonsterState _currentState;
        
        public IdleState(MonsterBase monsterBase) : base(monsterBase)
        {
            _currentState = new WanderState(monsterBase);
        }
        
        public override void EnterState()
        {
            _currentState?.EnterState();
        }

        public override void UpdateState()
        {
            _currentState?.UpdateState();
        }

        public override void ExitState()
        {
            _currentState?.ExitState();
        }
    }
}