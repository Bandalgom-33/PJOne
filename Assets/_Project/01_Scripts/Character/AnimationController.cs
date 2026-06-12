using UnityEngine;


public class AnimationController : MonoBehaviour

{

    private Animator _animator;
    private static readonly int IsMoveHash = Animator.StringToHash("IsMove");
    private static readonly int IsAttackHash = Animator.StringToHash("IsAttack");
    private static readonly int JumpTriggerHash = Animator.StringToHash("IsJump");


    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    public void UpdateMoveAnimation(float horizontalSpeed)
    {
        bool isMoving = horizontalSpeed > 0.01f;
        _animator.SetBool(IsMoveHash, isMoving);
    }

    public void TriggerJump()
    {
        _animator.SetTrigger(JumpTriggerHash);
    }

    public void TriggerAttack()
    {
        _animator.SetTrigger(IsAttackHash);
    }
}
