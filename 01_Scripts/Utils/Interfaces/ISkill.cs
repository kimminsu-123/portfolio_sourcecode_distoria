using Cysharp.Threading.Tasks;

namespace ProjectAAA.Utils
{
    public interface ISkill
    {
        public bool IsRunning { get; }
        public UniTask<bool> Evaluate();
        public UniTask PerformSkill();
    }
}