using Cysharp.Threading.Tasks;
using DG.Tweening;
using MackySoft.Navigathena.SceneManagement;
using MackySoft.Navigathena.SceneManagement.Utilities;
using MackySoft.Navigathena.Transitions;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hanafuda.SceneManagement
{
    public class ResultTransitionDirectorBenaviour : MonoBehaviour
    {
        [SerializeField] private Transform[] _fadePanel;
        [SerializeField] private Vector3[] _checkPoints;
        [SerializeField] private Vector3[] _fadeoutPoints;
        [SerializeField] private float _delay;


        public UniTask StartTransition(CancellationToken cancellationToken = default)
        {
            AudioManager.Instance.BGM.Stop(true);
            return DOTween.Sequence()
                .Append(_fadePanel[0].DOLocalMove(_checkPoints[0], .3f))
                .Join(_fadePanel[1].DOLocalMove(_checkPoints[1], .3f)).SetDelay(_delay)
                .Join(_fadePanel[2].DOLocalMove(_checkPoints[2], .3f)).SetDelay(_delay)
                .Join(_fadePanel[3].DOLocalMove(_checkPoints[3], .3f)).SetDelay(_delay)
                .Join(_fadePanel[4].DOLocalMove(_checkPoints[4], .3f)).SetDelay(_delay)
                .SetEase(Ease.InOutQuart).ToUniTask(cancellationToken: cancellationToken);
        }

        public UniTask EndTransition(CancellationToken cancellationToken = default)
        {
            return DOTween.Sequence()
                .Append(_fadePanel[0].DOLocalMove(_fadeoutPoints[0], .3f))
                .Join(_fadePanel[1].DOLocalMove(_fadeoutPoints[1], .3f)).SetDelay(_delay)
                .Join(_fadePanel[2].DOLocalMove(_fadeoutPoints[2], .3f)).SetDelay(_delay)
                .Join(_fadePanel[3].DOLocalMove(_fadeoutPoints[3], .3f)).SetDelay(_delay)
                .Join(_fadePanel[4].DOLocalMove(_fadeoutPoints[4], .3f)).SetDelay(_delay)
                .SetEase(Ease.InOutQuart).ToUniTask(cancellationToken: cancellationToken);
        }

        public sealed class ResultTransitionDirector : ITransitionDirector
        {

            readonly ISceneIdentifier m_SceneInfo;

            public ResultTransitionDirector(ISceneIdentifier sceneInfo)
            {
                m_SceneInfo = sceneInfo;
            }

            public ITransitionHandle CreateHandle()
            {
                return new ResultTransitionDirectorHandle(m_SceneInfo);
            }

            class ResultTransitionDirectorHandle : ITransitionHandle
            {

                readonly ISceneIdentifier m_SceneInfo;
                ISceneHandle m_SceneHandle;
                ResultTransitionDirectorBenaviour m_Director;

                public ResultTransitionDirectorHandle(ISceneIdentifier sceneInfo)
                {
                    m_SceneInfo = sceneInfo;
                }

                public async UniTask Start(CancellationToken cancellationToken = default)
                {
                    var handle = m_SceneInfo.CreateHandle();
                    Scene scene = await handle.Load(cancellationToken: cancellationToken);
                    if (!scene.TryGetComponentInScene(out m_Director, true))
                    {
                        throw new InvalidOperationException($"Scene '{scene.name}' does not have a {nameof(ResultTransitionDirectorBenaviour)} component.");
                    }

                    m_SceneHandle = handle;

                    await m_Director.StartTransition(cancellationToken);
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