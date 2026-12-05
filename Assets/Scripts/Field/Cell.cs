using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Netologia.Tactics
{
    public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private MeshRenderer _focusMesh;
        [SerializeField] private MeshRenderer _selectMesh;
        [SerializeField] private MeshRenderer _targetMesh;

        public event Action<Cell> PointerEnterEvent;
        public event Action<Cell> PointerExitEvent;
        public event Action<Cell> PointerClickEvent;

        public Unit Unit { get; set; }
        public Vector2Int BoardPosition { get; private set; }

        public void Init(Vector2Int boardPosition)
        {
            BoardPosition = boardPosition;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            SetFocus(true);
            PointerEnterEvent?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetFocus(false);
            PointerExitEvent?.Invoke(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            PointerClickEvent?.Invoke(this);
        }

        public void SetFocus(bool value)
        {
            if (_focusMesh != null)
                _focusMesh.enabled = value;
        }

        public void SetSelect(bool value)
        {
            if (_selectMesh != null)
                _selectMesh.enabled = value;
        }

        public void SetTarget(bool value)
        {
            if (_targetMesh != null)
                _targetMesh.enabled = value;
        }
    }
}
