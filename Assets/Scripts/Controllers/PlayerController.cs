using System;
using System.Collections;
using UnityEngine;

namespace Tactics
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Battlefield _battlefield;
        [SerializeField, Min(0.1f)] private float _moveSpeed = 4f;
        [SerializeField] private float _jumpHeight = 0.5f;

        public bool IsBusy { get; private set; }

        public void PlayMove(Unit unit, MoveOption move, Action onFinished)
        {
            StartCoroutine(MoveRoutine(unit, move, onFinished));
        }

        private IEnumerator MoveRoutine(Unit unit, MoveOption move, Action onFinished)
        {
            IsBusy = true;

            Vector3 start = unit.transform.position;
            Vector3 end = move.Destination.UnitPosition;
            float duration = Vector3.Distance(start, end) / _moveSpeed;
            float time = 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                float progress = Mathf.Clamp01(time / duration);

                Vector3 position = Vector3.Lerp(start, end, progress);
                position.y += Mathf.Sin(progress * Mathf.PI) * _jumpHeight;
                unit.transform.position = position;

                yield return null;
            }

            unit.transform.position = end;

            if (move.IsCapture)
            {
                _battlefield.RemoveUnit(move.CapturedUnit);
            }

            _battlefield.MoveUnit(unit, move.Destination);

            if (!unit.IsKing && _battlefield.IsLastRow(unit))
            {
                unit.MakeKing();
            }

            IsBusy = false;
            onFinished();
        }
    }
}