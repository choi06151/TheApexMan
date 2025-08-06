using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2JumpAttackState : State<Boss1>
{
    private float _jumpAttackFirstRot;
    private Vector3 _jumpAttackFirstAddPos;
    private float _jumpAttackSecondRot;
    private Vector3 _jumpAttackSecondAddPos;
    private float _jumpAttackThirdRot;
    private Vector3 _jumpAttackThirdAddPos;
    private float _jumpAttackFourthRot;
    private Vector3 _jumpAttackFourthAddPos;
    private float _parringExistTime;
    private float _stopFrontOfPlayerDistance;

    private enum Step
    {
        Vibrate,
        Jump,
        WaitForThirdParing,
        WaitForFourthParing,
        WaitBeforeEnd,
        Done
    }

    private Step _step = Step.Vibrate;
    private float _curTime;

    private float _vibrateTime = 0.35f;
    private float _jumpDuration = 0.8f;

    private Vector3 _startPos;
    private Vector3 _targetPos;
    private bool _hasResetAvoid;

    public B1Phaze2JumpAttackState(float jumpAttackFirstRot, Vector3 jumpAttackFirstAddPos,
        float jumpAttackSecondRot, Vector3 jumpAttackSecondAddPos,
        float jumpAttackThirdRot, Vector3 jumpAttackThirdAddPos,
        float jumpAttackFourthRot, Vector3 jumpAttackFourthAddPos,
        float parringExistTime, float stopFrontOfPlayerDistance)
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
        _stopFrontOfPlayerDistance = stopFrontOfPlayerDistance;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("JumpAttackState");
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.AvoidHandler.SetIsAvoidTrue();

        _curTime = 0f;
        _step = Step.Vibrate;
        _hasResetAvoid = false;

        _startPos = enemy.transform.position;

        Vector3 dirToPlayer = (enemy.Target.transform.position - _startPos).normalized;
        dirToPlayer.y = 0f;

        _targetPos = enemy.Target.transform.position - dirToPlayer * _stopFrontOfPlayerDistance;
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

        if (_curTime > 5f && _curTime < 9f && enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss1State.Damaged);
            return;
        }

        switch (_step)
        {
            case Step.Vibrate:
                DoVibrate(enemy);
                break;
            case Step.Jump:
                DoJump(enemy);
                break;
            case Step.WaitForThirdParing:
                DoWaitForThirdParing(enemy);
                break;
            case Step.WaitForFourthParing:
                DoWaitForFourthParing(enemy);
                break;
            case Step.WaitBeforeEnd:
                DoWaitBeforeEnd(enemy);
                break;
            case Step.Done:
                enemy.ChangeState(Boss1State.Phaze2AttackStance);
                break;
        }
    }

    private void DoVibrate(Boss1 enemy)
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
            _step = Step.Jump;
            _startPos = enemy.transform.position;

            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.Target, _jumpAttackFirstRot, _jumpAttackFirstAddPos);
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.Target, _jumpAttackSecondRot, _jumpAttackSecondAddPos);
        }
    }

    private void DoJump(Boss1 enemy)
    {
        float t = Mathf.Clamp01(_curTime / _jumpDuration);
        Vector3 horizontal = Vector3.Lerp(_startPos, _targetPos, t);
        float height = 1.5f;
        float yOffset = 4 * height * t * (1 - t);
        float y = Mathf.Max(_startPos.y, _startPos.y + yOffset);
        enemy.transform.position = new Vector3(horizontal.x, y, horizontal.z);

        if (_curTime >= _jumpDuration)
        {
            _curTime = 0f;
            enemy.SoundHandler.PlayerJumpSmashSound();
            _step = Step.WaitForThirdParing;
        }
    }

    private void DoWaitForThirdParing(Boss1 enemy)
    {
        if (_curTime >= 1.9f)
        {
            enemy.SoundHandler.PlayerJumpSwingSound(0);
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _jumpAttackThirdRot, _jumpAttackThirdAddPos);
            _curTime = 0f;
            _step = Step.WaitForFourthParing;
        }
    }

    private void DoWaitForFourthParing(Boss1 enemy)
    {
        if (_curTime >= 0.95f)
        {
            enemy.SoundHandler.PlayerJumpSwingSound(1);
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _jumpAttackFourthRot, _jumpAttackFourthAddPos);
            _curTime = 0f;
            _step = Step.WaitBeforeEnd;
        }
    }

    private void DoWaitBeforeEnd(Boss1 enemy)
    {
        if (_curTime >= 2f)
        {
            enemy.JudgeAttackHandler.ResetIsAttacking();
            _step = Step.Done;
        }
    }

    public override void FixedExecute(Boss1 obj) { }

    public override void Exit(Boss1 enemy) { }
}
