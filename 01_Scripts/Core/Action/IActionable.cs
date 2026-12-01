using ProjectAAA.SO;

namespace ProjectAAA.Core.Action
{
    public interface IActionable
    {
        public void EnableAction(ActionFlagSO flag);
        public void DisableAction(ActionFlagSO flag);
        public bool TryGetAction(ActionFlagSO flag, out ActionBase action);
        public bool ContainsAction(ActionFlagSO flag);
        public void RegisterAction(ActionFlagSO flag, ActionBase action);
        public void UnRegisterAction(ActionFlagSO flag);
        public void BlockAllActions();
        public void UnBlockAllActions();
        public bool IsAllBlocked { get; }
    }
}