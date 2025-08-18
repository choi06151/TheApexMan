using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class E1DieState : State<Enemy1>
{
    private float _timer = 0f;
    private enum Step { Wait, Vibrate, Done }
    private Step _step = Step.Wait;

    private float _vibrateDuration = 2f;
    private float _vibrateStrength = 0.02f;
    private Vector3 _originalPosition;

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("B2DieState");
        enemy.DamageHandler.ResetIsDamaged();
        SoundController.Instance.StopOn(enemy.BGM);
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;

        enemy.StunHandler.StopStun();

        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.Animator.SetTrigger("doDie");

        _timer = 0f;
        _step = Step.Wait;
        _originalPosition = enemy.transform.position;
    }

    public override void Execute(Enemy1 enemy)
    {
        _timer += Time.deltaTime;

        switch (_step)
        {
            case Step.Wait:
                HandleWaitStep();
                break;

            case Step.Vibrate:
                HandleVibration(enemy);
                break;

            case Step.Done:
                FinishVibration(enemy);
                break;
        }
    }

    public override void FixedExecute(Enemy1 enemy) { }

    public override void Exit(Enemy1 enemy)
    {
        enemy.transform.position = _originalPosition;
        enemy.DamageHandler.ResetIsDamaged();
    }

    private void HandleWaitStep()
    {
        if (_timer >= 1.5f)
        {
            _step = Step.Vibrate;
            _timer = 0f;
        }
    }

    private void HandleVibration(Enemy1 enemy)
    {
        if (_timer < _vibrateDuration)
        {
            Vector3 randomOffset = Random.insideUnitSphere * _vibrateStrength;
            enemy.transform.position = _originalPosition + randomOffset;
        }
        else
        {
            _step = Step.Done;
            enemy.transform.position = _originalPosition;
        }
    }

    private void FinishVibration(Enemy1 enemy)
    {
        enemy.ExplosionHandler.ExecuteExplosion();
        enemy.gameObject.SetActive(false);
    }
}
