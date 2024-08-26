using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Drawing;
using Leopotam.EcsLite;
using TMPro;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Systems;
using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.Views
{
    public class IncomeViewPool : MonoBehaviour
    {
        [SerializeField] private HexagonIncomeView _incomeViewPrefab;

        [Inject] private readonly MapConfig _mapConfig;
        [Inject] private IncomesSettings _incomesSettings;
        
        private Queue<HexagonIncomeView> _hexagonIncomeViewsPool;
        private Dictionary<Vector2Int, HexagonIncomeView> _installedViews;
        private List<HexagonIncomeView> _incomeSourcesViews;

        private Vector2Int _currentSourcesPosition;
        private Dictionary<Vector2Int, float> _currentIncomeSources;

        private bool _drawSources = false;

        private HexagonIncomeView GetHexagonIncomeView()
        {
            if (_hexagonIncomeViewsPool.Count > 0)
            {
                return _hexagonIncomeViewsPool.Dequeue();
            }

            return Instantiate(_incomeViewPrefab);
        }
        
        public void ShowIncome(EcsWorld world, Vector2Int position)
        {
            HexagonIncomeView hexagonIncomeView = GetHexagonIncomeView();
            hexagonIncomeView.gameObject.SetActive(true);

            hexagonIncomeView.transform.position = LogicalToReal(position);
            
            hexagonIncomeView.SetValues(GetAO(world, position), GetFyre(world, position));

            _installedViews.Add(position, hexagonIncomeView);
        }

        public void UpdateIncomeViews(EcsWorld world)
        {
            foreach (KeyValuePair<Vector2Int, HexagonIncomeView> keyValuePair in _installedViews)
            {
                keyValuePair.Value.SetValues(GetAO(world, keyValuePair.Key), GetFyre(world, keyValuePair.Key));
            }
        }

        public void WithdrawIncomeView(Vector2Int position)
        {
            if(!_installedViews.ContainsKey(position)) return;

            _installedViews[position].gameObject.SetActive(false);
            
            _hexagonIncomeViewsPool.Enqueue(_installedViews[position]);

            _installedViews.Remove(position);
        }

        public void HideAll()
        {
            foreach (var installedView in _installedViews)
            {
                _hexagonIncomeViewsPool.Enqueue(installedView.Value);
                installedView.Value.gameObject.SetActive(false);
            }
            
            _installedViews.Clear();
        }

        public void ShowIncomeSources(Vector2Int position, Dictionary<Vector2Int, float> incomeSources, bool fyre)
        {
            HideIncomeSources();
            
            _drawSources = true;
            _currentSourcesPosition = position;
            _currentIncomeSources = incomeSources;

            foreach (KeyValuePair<Vector2Int,float> incomeSource in incomeSources)
            {
                ShowIncomeSource(incomeSource.Key, incomeSource.Value, fyre);
            }
        }

        private void ShowIncomeSource(Vector2Int position, float value, bool fyre)
        {
            HexagonIncomeView hexagonIncomeView = GetHexagonIncomeView();
            hexagonIncomeView.gameObject.SetActive(true);

            hexagonIncomeView.transform.position = LogicalToReal(position);

            if (fyre)
            {
                value = value * (3600 / _incomesSettings.FyreIncomeTime);
                hexagonIncomeView.SetValues(0, value);
            }
            else
            {
                hexagonIncomeView.SetValues(value, 0);
            }

            _incomeSourcesViews.Add(hexagonIncomeView);
        }

        public void HideIncomeSources()
        {
            _drawSources = false;
            
            foreach (HexagonIncomeView incomeSourcesView in _incomeSourcesViews)
            {
                incomeSourcesView.gameObject.SetActive(false);
                _hexagonIncomeViewsPool.Enqueue(incomeSourcesView);
            }
            
            _incomeSourcesViews.Clear();
        }

        public void AnimateIncomeSources(Vector2Int position, Dictionary<Vector2Int, float> incomeSources, bool fyre)
        {
            HideAll();
            
            HexagonIncomeView centralView = GetHexagonIncomeView();
            centralView.gameObject.SetActive(false);
            centralView.transform.position = LogicalToReal(position);
            
            ShowIncomeSources(position, incomeSources, fyre);

            float sum = incomeSources.Values.Sum();
            sum = Mathf.Clamp(sum, 0, float.MaxValue);
            
            sum = sum * (3600 / _incomesSettings.FyreIncomeTime);
            
            Sequence sequence = DOTween.Sequence();
            
            _drawSources = false;
            
            foreach (HexagonIncomeView incomeSourcesView in _incomeSourcesViews)
            {
                sequence.Join(incomeSourcesView.transform.DOMove(LogicalToReal(position), 1f));
            }
            
            sequence.OnComplete(() =>
            {
                foreach (HexagonIncomeView incomeSourcesView in _incomeSourcesViews)
                {
                    incomeSourcesView.gameObject.SetActive(false);
                    _hexagonIncomeViewsPool.Enqueue(incomeSourcesView);
                }
                
                _incomeSourcesViews.Clear();

                centralView.gameObject.SetActive(true);
                
                if (fyre)
                {
                    centralView.SetValues(0, sum);
                }
                else
                {
                    centralView.SetValues(sum, 0);
                }

                Sequence seq = DOTween.Sequence();

                seq.AppendInterval(1f);

                seq.OnComplete(() => 
                    {
                        _hexagonIncomeViewsPool.Enqueue(centralView);
                        centralView.gameObject.SetActive(false);
                    }
                );
            });
            
            sequence.Play();
        }

        private void Update()
        {
            if (_drawSources)
            {
                DrawIncomeOneFrame(_currentSourcesPosition, _currentIncomeSources);
            }
        }
        
        public void DrawIncomeOneFrame(Vector2Int position, Dictionary<Vector2Int, float> incomeSources)
        {
            foreach (var entry in incomeSources)
            {
                using (Draw.ingame.xy.WithLineWidth(5))
                {
                    Color color = Color.red;

                    if (entry.Value > 0f)
                    {
                        color = Color.green;
                    }
					
                    using (Draw.ingame.xy.WithLineWidth(1.5f)) {
                        Draw.ingame.xy.Arrowhead( Vector2.Lerp(LogicalToReal(position), LogicalToReal(entry.Key), 0.65f)  , LogicalToReal(entry.Key) - LogicalToReal(position), 0.25f, color);
                    }
					
                }
            }
        }
        
        public Vector2 LogicalToReal(Vector2Int logicalCoord)
        {
            Vector2 result = new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);

            result += new Vector2(0, _mapConfig.OffsetY * 1.5f);

            return result;
        }

        private float GetFyre(EcsWorld world, Vector2Int position)
        {
            EcsPool<HexagonIncome> incomePool = world.GetPool<HexagonIncome>();
            EcsPool<Hexagon> hexagonPool = world.GetPool<Hexagon>();
            EcsFilter incomeFilter = world.Filter<Hexagon>().Inc<HexagonIncome>().End();

            float result = 0;
            
            foreach (int incomeEntity in incomeFilter)
            {
                ref Hexagon hexagon = ref hexagonPool.Get(incomeEntity);

                if (position == hexagon.Position)
                {
                    ref HexagonIncome hexagonIncome = ref incomePool.Get(incomeEntity);

                    if (hexagonIncome.FyreIncome)
                    {
                        DateTime now = DateTime.Now.AddHours(-1f);
                        result += IncreaseFyreSystem.CalculateIncome(ref now, hexagonIncome.IncomeValue, _incomesSettings.FyreIncomeTime);
                    }
                }
            }

            return result;
        }

        private float GetAO(EcsWorld world, Vector2Int position)
        {
            EcsPool<HexagonIncome> incomePool = world.GetPool<HexagonIncome>();
            EcsPool<Hexagon> hexagonPool = world.GetPool<Hexagon>();
            EcsFilter incomeFilter = world.Filter<Hexagon>().Inc<HexagonIncome>().End();

            float result = 0;
            
            foreach (int incomeEntity in incomeFilter)
            {
                ref Hexagon hexagon = ref hexagonPool.Get(incomeEntity);

                if (position == hexagon.Position)
                {
                    ref HexagonIncome hexagonIncome = ref incomePool.Get(incomeEntity);

                    if (!hexagonIncome.FyreIncome)
                    {
                        result += hexagonIncome.IncomeValue;
                    }
                }
            }

            return result;
        }

        public void Awake()
        {
            if (_installedViews == null)
            {
                _installedViews = new Dictionary<Vector2Int, HexagonIncomeView>();
            }

            if (_hexagonIncomeViewsPool == null)
            {
                _hexagonIncomeViewsPool = new Queue<HexagonIncomeView>();
            }

            if (_incomeSourcesViews == null)
            {
                _incomeSourcesViews = new List<HexagonIncomeView>();
            }
        }
    }
}