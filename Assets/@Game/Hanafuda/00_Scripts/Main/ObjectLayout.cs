using Cysharp.Threading.Tasks;
using DG.Tweening;
using Hanafuda.Card;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Hanafuda.Main
{
    public class ObjectLayout : IDisposable
    {
        private float _duration;
        private Vector3 _nextPos;
        private Dictionary<Transform, Vector3> _nextPosDict = new(10);
        private Dictionary<Transform, int> _nextLayer = new(20);
        private CancellationTokenSource _cancellationTokenSource = new();
        private CancellationToken _token;

        public Vector3 NextPos => _nextPos;
        public Dictionary<Transform, Vector3> NextPosDict => _nextPosDict;
        public Dictionary<Transform, int> NextLayer => _nextLayer;

        public ObjectLayout(float duration)
        {
            _duration = duration;
            _token = _cancellationTokenSource.Token;
        }

        public async UniTask SetLayout(Transform parent)
        {
            var children = parent.GetComponentsInChildren<CardView>();
            int count = children.Length;

            for (int i = 0; count > i; i++)
            {
                var pos = parent.position + new Vector3(_duration * i, 0, 0);
                if (i == count - 1)
                {
                    await DOMove(children[i], pos, .5f).ToUniTask(cancellationToken: _token);
                }
                else
                {
                    DOMove(children[i], pos, .5f);
                }
            }
        }

        public async UniTask StackLayout(IReadOnlyList<Transform> grandParent)
        {
            foreach (var parent in grandParent)
            {
                if (!_nextPosDict.ContainsKey(parent))
                {
                    _nextPosDict.Add(parent, parent.position);
                    _nextLayer.Add(parent, 0);
                }

                var children = parent.GetComponentsInChildren<CardView>();

                for (int i = 0; i < children.Length; i++)
                {
                    var stackPos = StackPosition(parent.position, i);
                    if (i == children.Length - 1 && parent == grandParent[grandParent.Count - 1])
                    {
                        await children[i].transform.DOMove(stackPos, .3f).ToUniTask(cancellationToken: _token);
                    }
                    else
                    {
                        children[i].transform.DOMove(stackPos, .3f);
                    }

                    _nextPosDict[parent] = StackPosition(parent.position, i + 1);
                    _nextLayer[parent]++;
                }
            }
        }

        public void AddNextLayer(Transform parent)
        {
            _nextLayer[parent]++;
        }

        private Vector3 StackPosition(Vector2 originPos, int index)
        {
            var x = originPos.x + _duration * .3f * index;

            return new Vector3(x, originPos.y, 0);
        }

        public async UniTask GridLayout(Transform parent)
        {
            var children = parent.GetComponentsInChildren<CardView>();

            for (int i = 0; i < children.Length; i++)
            {
                var pos = GridPosition(parent.position, i);
                _nextPos = GridPosition(parent.position, i + 1);

                if (i == children.Length - 1)
                {
                    await DOMove(children[i], pos, .5f).ToUniTask(cancellationToken: _token);
                }
                else
                {
                    DOMove(children[i], pos, .5f);
                }
            }
        }

        private Tweener DOMove(CardView card, Vector3 pos, float duration)
        {
            card.ChangSortingLayer("Moving");
            return card.transform.DOMove(pos, duration)
                .OnComplete(() => card.ChangSortingLayer("Default"));
        }

        private Vector3 GridPosition(Vector2 originPos, int index)
        {
            var x = originPos.x + _duration * Mathf.Floor(index / 2);
            var y = originPos.y + index % 2 == 0 ? _duration * .9f : -_duration * .9f;
            return new Vector3(x, y, 0);
        }

        public void Dispose()
        {
            _cancellationTokenSource.Cancel();
        }
    }
}