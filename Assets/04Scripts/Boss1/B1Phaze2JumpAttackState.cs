using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2JumpAttackState : State<Boss1>
{
    private float _vibrateTime = 0.35f;
    private float _jumpDuration = 1f;

    private float _jumpAttackFirstRot;
    private Vector3 _jumpAttackFirstAddPos;
    private float _jumpAttackSecondRot;
    private Vector3 _jumpAttackSecondAddPos;
    private float _jumpAttackThirdRot;
    private Vector3 _jumpAttackThirdAddPos;
    private float _jumpAttackFourthRot;
    private Vector3 _jumpAttackFourthAddPos;
    private float _parringExistTime;

    private float _curTime;
    private Vector3 _startPos;
    private Vector3 _targetPos;

    private bool _isJumping;
    private bool _hasSpawnedThirdParing;
    private bool _hasSpawnedFourthParing;
    private bool _hasResetAvoid = false;

    public B1Phaze2JumpAttackState(float jumpAttackFirstRot, Vector3 jumpAttackFirstAddPos, float jumpAttackSecondRot, Vector3 jumpAttackSecondAddPos, float jumpAttackThirdRot, Vector3 jumpAttackThirdAddPos, float jumpAttackFourthRot, Vector3 jumpAttackFourthAddPos, float parringExistTime)
    {
        _jumpAttackFirstRot = jumpAttackFirstRot;
        _jumpAttackFirstAddPos = jumpAttackFirstAddPos;
        _jumpAttackSecondRot = jumpAttackSecondRot;
        _jumpAttackSecondAddPos = jumpAttackSecondAddPos;
        _jumpAttackThirdRot = jumpAttackThirdRot;
        _jumpAttackThirdAddPos = jumpAttackThirdAddPos;
        _jumpAttackFourthRot = jumpAttackFourthRot;
        _jumpAttackFourthAddPos = jumpAttackFourthAddPos;
        _parringExistTime = parringExistTime;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("JumpAttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.AvoidHandler.SetIsAvoidTrue();

        _curTime = 0f;
        _isJumping = false;
        _hasResetAvoid = false;

        _startPos = enemy.transform.position;
        Vector3 dirToPlayer = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dirToPlayer.y = 0f;

        float stopDistance = 1.3f;
        _targetPos = enemy.Target.transform.position - dirToPlayer * stopDistance;
        enemy.transform.rotation = Quaternion.LookRotation(dirToPlayer);

        enemy.Animator.Play("JumpAttack", 0, 0f);
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (!_hasResetAvoid && _curTime >= 5f)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            _hasResetAvoid = true;
        }

        if (!_isJumping)
        {
            if (_curTime < _vibrateTime)
            {
                float shakeAmount = 0.05f;
                Vector3 shake = enemy.transform.right * Mathf.Sin(_curTime * 100f) * shakeAmount;
                enemy.transform.position = _startPos + shake;
            }
            else
            {
                _curTime = 0f;
                _isJumping = true;
                _startPos = enemy.transform.position;

                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _jumpAttackFirstRot, _jumpAttackFirstAddPos);
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _jumpAttackSecondRot, _jumpAttackSecondAddPos);
            }
        }
        else
        {
            float t = _curTime / _jumpDuration;
            if (_curTime > 5f && _curTime < 9f)
            {
                if (enemy.DamageHandler.IsDamaged)
                {
                    enemy.ChangeState(Boss1State.Damaged);
                    return;
                }
            }

            if (_curTime >= 9f)
            {
                enemy.ChangeState(Boss1State.Phaze2AttackStance);
            }

            if (_curTime >= 3f && !_hasSpawnedThirdParing)
            {
                _hasSpawnedThirdParing = true;
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _jumpAttackThirdRot, _jumpAttackThirdAddPos);
            }

            if (_curTime >= 4f && !_hasSpawnedFourthParing)
            {
                _hasSpawnedFourthParing = true;
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _jumpAttackFourthRot, _jumpAttackFourthAddPos);
            }

            float height = 1.5f;
            Vector3 horizontal = Vector3.Lerp(_startPos, _targetPos, t);
            float yOffset = 4 * height * t * (1 - t);
            float y = Mathf.Max(_startPos.y, _startPos.y + yOffset);
            enemy.transform.position = new Vector3(horizontal.x, y, horizontal.z);
        }
    }

    public override void FixedExecute(Boss1 obj) { }

    public override void Exit(Boss1 enemy) { }
}
