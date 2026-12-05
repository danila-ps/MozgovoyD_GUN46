using System;
using System.Collections;
using UnityEngine;

namespace Netologia.Tactics
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _jumpHeight = 1.2f;

        public void Move(Unit unit, MoveOption option, Action<Unit> onComplete)
        {
            StopAllCoroutines();
            StartCoroutine(MoveRoutine(unit, option, onComplete));
        }

        private IEnumerator MoveRoutine(Unit unit, MoveOption option, Action<Unit> onComplete)
        {
            var startCell = unit.Cell;
            var destination = option.Destination;

            var startPosition = unit.transform.position;
            var endPosition = destination.transform.position;
            endPosition.y = startPosition.y;

            var distance = Vector3.Distance(startPosition, endPosition);
            var duration = distance / unit.Speed;
            var elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var k = Mathf.Clamp01(elapsed / duration);
                var position = Vector3.Lerp(startPosition, endPosition, k);
                position.y += Mathf.Sin(k * Mathf.PI) * _jumpHeight;
                unit.transform.position = position;
                yield return null;
            }

            unit.transform.position = endPosition;

            if (option.Capture != null && option.Capture.Unit != null)
            {
                var captured = option.Capture.Unit;
                captured.Cell = null;
                Destroy(captured.gameObject);
            }

            if (startCell != null)
                startCell.Unit = null;

            destination.Unit = unit;
            unit.Cell = destination;

            onComplete?.Invoke(unit);
        }
    }
}
