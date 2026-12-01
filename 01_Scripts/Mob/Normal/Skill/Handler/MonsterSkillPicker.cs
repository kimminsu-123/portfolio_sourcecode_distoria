using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectAAA.Core.Managers;
using ProjectAAA.SO;
using ProjectAAA.Utils;
using ProjectAAA.Utils.DataTable;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.Mob.Normal
{
    public class MonsterSkillPicker : DisposeBase
    {
        public MonsterSkillBase SelectedSkill { get; private set; }
        private MonsterSkillDataTableSO MonsterSkillDataTable => DatabaseManager.Instance.GetTable<MonsterSkillDataTableSO>();
        
        private readonly MonsterBase _monsterBase;
        private readonly SortedList<int, MonsterSkillBase> _sortedSkillList;

        public MonsterSkillPicker(MonsterBase monsterBase)
        {
            _monsterBase = monsterBase;
            _sortedSkillList = new SortedList<int, MonsterSkillBase>();
            SetupSkill();
        }
        
        private void SetupSkill()
        {
            SortedList<int, MonsterSkillData> skillData = MonsterSkillDataTable.GetSkills(_monsterBase.CurrentStatData.MonsterId);

            foreach (MonsterSkillData data in skillData.Values)
            {
                MonsterSkillBase skill = MonsterSkillFactory.Instance.Generate(_monsterBase, data);
                _sortedSkillList.Add(data.Seq, skill);
            }
        }

        /// <summary>
        /// 사용 가능한 스킬 (범위 및 쿨타임 체크) 이 있는지 체크하는 함수
        /// 사용 가능한 스킬이 있다면 객체 선택
        /// </summary>
        /// <returns>사용 가능한 스킬이 있으면 True 아니면 False</returns>
        public async UniTask<bool> EvaluateSkill(CancellationToken token = default)
        {
            SelectedSkill = null;

            bool found = false;
            MonsterSkillBase chosen = null;

            foreach (var skill in _sortedSkillList.Values)
            {
                if (token.IsCancellationRequested)
                    return false;

                bool canUse = await skill.Evaluate();

                if (canUse && !found)
                {
                    chosen = skill;
                    found = true;
                }
            }

            SelectedSkill = chosen;
            return found;
        }



    }
}