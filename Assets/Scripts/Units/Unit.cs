using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Netologia.Tactics
{
    [RequireComponent(typeof(Collider))]
    public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private float _speed = 4f;
        [SerializeField] private Team _team;
        [SerializeField] private UnitType _type;

        private MeshRenderer _meshRenderer;

        public event Action<Unit> PointerEnterEvent;
        public event Action<Unit> PointerExitEvent;
        public event Action<Unit> PointerClickEvent;

        public Cell Cell { get; set; }
        public Team Team => _team;
        public float Speed => _speed;
        public bool IsKing => _type == UnitType.King;

        public UnitType Type
        {
            get => _type;
            set => _type = value;
        }

        private void Awake()
        {
            _meshRenderer = GetComponentInChildren<MeshRenderer>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (Cell != null)
                Cell.SetFocus(true);
            PointerEnterEvent?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (Cell != null)
                Cell.SetFocus(false);
            PointerExitEvent?.Invoke(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            PointerClickEvent?.Invoke(this);
        }

        public void SetKingMaterial(Material material)
        {
            if (_meshRenderer != null && material != null)
                _meshRenderer.sharedMaterial = material;
        }
    }
}
