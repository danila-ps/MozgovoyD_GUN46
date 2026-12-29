using UnityEngine;
using UnityEngine.EventSystems; 

namespace Tactics
{
    public class Unit : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private Team _team;
        [SerializeField] private GameObject _crown;

        public Team Team => _team;

        public UnitType Type {get; private set;}
        public Cell Cell {get; set;}
        
        public bool IsKing => Type == UnitType.King;

        public void MakeKing()
        {
            Type = UnitType.King;
            _crown.SetActive(true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Cell.OnPointerEnter(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Cell.OnPointerExit(eventData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Cell.OnPointerClick(eventData);
        }

        



    }



}