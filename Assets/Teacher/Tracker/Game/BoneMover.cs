using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Paleontology.Tracker
{
    public class BoneMover : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        private BoneConnector[] connectors;
        private RectTransform board;
        private List<BoneMover> group = new();
        private Vector2 offset;
        private int? pointerId;
        private bool canMove;
        public float matchRadiusLocal = 60f;
        public event Action<int> AnyBoneConnected;

        private void Awake()
        {
            group.Add(this);
            connectors = GetComponentsInChildren<BoneConnector>();
            board = (RectTransform)transform.parent.parent;
        }

        public void SetIsCanMove(bool value)
        {
            canMove = value;
            if (!value)
                pointerId = null;
        }

        public void OnBeginDrag(PointerEventData data)
        {
            if (!canMove || data.button != PointerEventData.InputButton.Left)
                return;
            foreach (var member in group)
                if (member.pointerId.HasValue)
                    return;

            pointerId = data.pointerId;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, data.pressPosition,
                data.pressEventCamera, out var point);
            offset = (Vector2)transform.localPosition - point;
        }

        public void OnDrag(PointerEventData data)
        {
            if (!canMove || pointerId != data.pointerId)
                return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(board, data.position,
                data.pressEventCamera, out var point);
            Vector2 delta = point + offset - (Vector2)transform.localPosition;
            if (!Fits(delta))
                return;
            Move(delta);
            TryMatch();
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (pointerId == data.pointerId)
                pointerId = null;
        }

        private void TryMatch()
        {
            foreach (var bone in group)
            {
                foreach (var connector in bone.connectors)
                {
                    BoneConnector target = connector.matchigPoint;
                    BoneMover other = target.parentBone;
                    if (group == other.group)
                        continue;
                    Vector2 delta = board.InverseTransformVector(connector.transform.position - target.transform.position);
                    if (delta.magnitude > matchRadiusLocal || !other.Fits(delta))
                        continue;

                    // The hand moving this group keeps control after a merge.
                    other.Move(delta);
                    var joining = other.group;
                    group.AddRange(joining);
                    foreach (var member in joining)
                    {
                        member.pointerId = null;
                        member.group = group;
                    }
                    AnyBoneConnected?.Invoke(group.Count);
                    return;
                }
            }
        }

        private bool Fits(Vector2 delta)
        {
            foreach (var member in group)
                if (!board.rect.Contains(member.transform.localPosition + (Vector3)delta))
                    return false;
            return true;
        }

        private void Move(Vector2 delta)
        {
            foreach (var member in group)
                member.transform.localPosition += (Vector3)delta;
        }

        private void OnDisable() => pointerId = null;
        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                pointerId = null;
        }
    }
}
