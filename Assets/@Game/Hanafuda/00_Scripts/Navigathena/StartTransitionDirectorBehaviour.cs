using Cysharp.Threading.Tasks;
using DG.Tweening;
using MackySoft.Navigathena.SceneManagement;
using MackySoft.Navigathena.SceneManagement.Utilities;
using MackySoft.Navigathena.Transitions;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZLinq;

namespace Hanafuda.SceneManagement
{
    public class StartTransitionDirectorBehaviour : MonoBehaviour
    {
        [SerializeField] private Transform _fusuma_Back_L;
        [SerializeField] private Transform _fusuma_Back_R;
        [SerializeField] private Transform _fusuma_FrontL;
        [SerializeField] private Transform _fusuma_FrontR;
        [SerializeField] private List<Transform> _fusumaClosePoints;        
        [SerializeField] private float _duration;

        private List<Vector3> _closePositions = new();
        private List<Vector3> _openPositions = new();
        private float _defaultSize;


        public async UniTask StartTransition(CancellationToken cancellationToken = default)
        {
            Debug.Log("遷移アニメーション開始");
            _defaultSize = _fusuma_Back_L.localScale.x;
            var scale = _defaultSize / 1.15f;

            _closePositions = _fusumaClosePoints.AsValueEnumerable().Select(point => point.position).ToList();

            _openPositions.Add(_fusuma_Back_L.position);
            _openPositions.Add(_fusuma_Back_R.position);
            _openPositions.Add(_fusuma_FrontL.position);
            _openPositions.Add(_fusuma_FrontR.position);

            AudioManager.Instance.BGM.Stop(true);
            await DOTween.Sequence()
                .Append(_fusuma_Back_L.DOMove(_closePositions[0], _duration * .5f))
                .Join(_fusuma_Back_R.DOMove(_closePositions[1], _duration * .5f))
                .Join(_fusuma_FrontL.DOMove(_closePositions[2], _duration))
                .Join(_fusuma_FrontR.DOMove(_closePositions[3], _duration))
                .Join(_fusuma_Back_L.DOScale(scale, _duration * .8f))
                .Join(_fusuma_Back_R.DOScale(scale, _duration * .8f))
                .Join(_fusuma_FrontL.DOScale(scale, _duration * .8f))
                .Join(_fusuma_FrontR.DOScale(scale, _duration * .8f))
                .SetEase(Ease.InOutExpo)
                .ToUniTask(cancellationToken: cancellationToken);

            Debug.Log("遷移アニメーション前半終了");
            await UniTask.WaitForSeconds(1);
            Debug.Log("待機時間終了");
        }

        public UniTask EndTransition(CancellationToken cancellationToken = default)
        {
            return DOTween.Sequence()
                .Append(_fusuma_Back_L.DOMove(_openPositions[0], _duration * 2f))
                .Join(_fusuma_Back_R.DOMove(_openPositions[1], _duration * 2f))
                .Join(_fusuma_FrontL.DOMove(_openPositions[2], _duration))
                .Join(_fusuma_FrontR.DOMove(_openPositions[3], _duration))
                .Join(_fusuma_Back_L.DOScale(_defaultSize, _duration * .8f))
                .Join(_fusuma_Back_R.DOScale(_defaultSize, _duration * .8f))
                .Join(_fusuma_FrontL.DOScale(_defaultSize, _duration * .8f))
                .Join(_fusuma_FrontR.DOScale(_defaultSize, _duration * .8f))
                .SetEase(Ease.InOutExpo)
                .ToUniTask(cancellationToken: cancellationToken);
        }

        public sealed class StartTransitionDirector : ITransitionDirector
        {

            readonly ISceneIdentifier m_SceneInfo;

            public StartTransitionDirector(ISceneIdentifier sceneInfo)
            {
                m_SceneInfo = sceneInfo;
            }

            public ITransitionHandle CreateHandle()
            {
                return new StartTransitionDirectorHandle(m_SceneInfo);
            }

            class StartTransitionDirectorHandle : ITransitionHandle
            {

                readonly ISceneIdentifier m_SceneInfo;
                ISceneHandle m_SceneHandle;
                StartTransitionDirectorBehaviour m_Director;

                public StartTransitionDirectorHandle(ISceneIdentifier sceneInfo)
                {
                    m_SceneInfo = sceneInfo;
                }

                public async UniTask Start(CancellationToken cancellationToken = default)
                {
                    var handle = m_SceneInfo.CreateHandle();
                    Scene scene = await handle.Load(cancellationToken: cancellationToken);
                    if (!scene.TryGetComponentInScene(out m_Director, true))
                    {
                        throw new InvalidOperationException($"Scene '{scene.name}' does not have a {nameof(StartTransitionDirectorBehaviour)} component.");
                    }

                    m_SceneHandle = handle;

                    await m_Director.StartTransition(cancellationToken);
                    Debug.Log("Start遷移完了");
                }

                public async UniTask End(CancellationToken cancellationToken = default)
                {
                    await m_Director.EndTransition(cancellationToken);
                    m_Director = null;

                    await m_SceneHandle.Unload(cancellationToken: cancellationToken);
                    m_SceneHandle = null;
                }
            }
        }
    }
}