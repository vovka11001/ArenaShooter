using R3;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputView : MonoBehaviour
{
   private GameInput _gameInput;
   
   public Observable<Unit> FirePressed {get; private set;}
   public Observable<Unit> SwitchWeaponPressed {get; private set;}

   private void Awake()
   {
      _gameInput = new GameInput();
      
      FirePressed = CreatePressedStream(_gameInput.Player.Fire);
      SwitchWeaponPressed = CreatePressedStream(_gameInput.Player.SwitchWeapon);
   }

   private void OnEnable()
   {
      _gameInput.Enable();
      Cursor.lockState = CursorLockMode.Locked;
      Cursor.visible = false;
   }

   private void OnDisable()
   {
      _gameInput.Disable();
      Cursor.lockState = CursorLockMode.None;
      Cursor.visible = true;
   }

   private void OnDestroy()
   {
      _gameInput.Dispose();
   }

   public void DisableInput()
   {
      enabled = false;
   }

   public Vector2 ReadMoveInput()
   {
      return _gameInput.Player.Move.ReadValue<Vector2>();
   }

   private static Observable<Unit> CreatePressedStream(InputAction action)
   {
      return Observable.FromEvent<InputAction.CallbackContext>(handler => action.performed += handler
         , handler => action.performed -= handler).Select(_ => Unit.Default);
   }
}