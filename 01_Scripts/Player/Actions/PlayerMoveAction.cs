using ProjectAAA.Core.Managers;
using ProjectAAA.Core.Timer;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.Player.Actions
{
    public class PlayerMoveAction : PlayerActionBase
    {
        public override void Execute()
        {
            Vector2 move = PlayerActionController.PlayerInput.GamePlay.Move.ReadValue<Vector2>();
            PlayerController.SetInputDirection(move);
            PlayerController.MoveSpeed = stat.MoveSpeed;
        }
        
        public override bool Validate()
        {
            return PlayerActionController.PlayerInput.GamePlay.Move.IsPressed();
        }

        public override void OnUnRegister()
        {
            base.OnUnRegister();
            PlayerController.SetInputDirection(Vector2.zero);
        }
    }
}