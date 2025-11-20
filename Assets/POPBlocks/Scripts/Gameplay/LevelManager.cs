using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.Effects;
using POPBlocks.Scripts.GameGUI;
using POPBlocks.Scripts.GameGUI.Popups;
using POPBlocks.Scripts.Items;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;
using POPBlocks.Scripts.Scriptables;
using POPBlocks.Scripts.Utils;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
#if EPSILON||GAMESPARKS||PLAYFAB
using POPBlocks.Server.Network;
#if EPSILON
using EpsilonServer;
#endif
#endif

namespace POPBlocks.Scripts
{
    /// <summary>
    /// basic gameplay functions and variables used from game scene 
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        //maximum colors for the current level, loading from the level file
        public int maxColors;
        //current level number
        public int levelNum = 1;
        
        public int hintDuration = 5;
        //instance
        public static LevelManager Instance;
        //game status field
        private GameState gameState = GameState.Prepare;
        //temp list of matched items 
        public List<Item> matchedSquares = new List<Item>();
        //list of destroying bonuses for Pinwheel bonus, to wait while all of them destroy
        public List<Item> destroyingBonusesList = new List<Item>();
        //list of current matches on the field
        public List<Matches> matches = new List<Matches>();
        //basic falling items speed, using for randomise falling animation around its value
        public float speed = 20;
        //bonus match settings, keeping info about requiring items count
        [HideInInspector] public BonusMatchesSettings bonusMatch;
        //moves counter
        [HideInInspector] public int moveCounter;

        [HideInInspector] public bool IsBonusItemActivating;
        //level data reference
        public Level level;
        //GUI element for moves
        public GUICounter moves;
        //GUI element for targets
        [Header("UI objects")] public Transform targetHolder;

        public GameObject bottomPanel;
        //field object reference
        private Field field;
        //GUI character animator reference
        public SkeletonGraphic characterAnimator;
        //skip win button
        public GameObject skipWin;
        
        public delegate void GameStateDelegate(GameState state);
        //game status changing event
        public static event GameStateDelegate OnGamestateChanged;

        public delegate void DelEvent();
        //move was done event
        public static event DelEvent OnAfterMove;
        //level loaded event
        public static event DelEvent OnLevelLoaded;
        //start touching items event (begin move)
        public static event DelEvent OnStartMove;
        //any item was touched
        public delegate void DelEventItem(Item item);
        public static event DelEventItem OnItemTouched;

        public delegate void DelEventSprite(Sprite spr, Vector2 pos, Item item, Action<bool> callback, bool isCreateSpriteTarget);
        //item destroyed event for target counter
        public static event DelEventSprite OnDestroySprite;
        //Popup manager reference
        private PopupManager popupManager;
        private Tween _hintTween;
        //debug settings reference
        [HideInInspector]public DebugSettings DebugSettings;
        //game status
        public GameState GameState
        {
            get => gameState;
            set
            {
                gameState = value;
                OnGamestateChanged?.Invoke(gameState);
                switch (gameState)
                {
                    case GameState.Prepare:
                    {
                        SoundBase.Instance.StopMusic();
                        var popup = popupManager.play2.Show();
                        GameState = GameState.CameraAnimation;
                        StopHintAll();
                        TinySauce.OnGameStarted(levelNum);
                        break;
                    }
                    case GameState.CameraAnimation:
                    {
                        break;
                    }
                    case GameState.Regen:
                    {
                        StartCoroutine(RegenLevel());
                        break;
                    }
                    case GameState.PreWin:
                    {
                        StopHintAll();
                        characterAnimator.AnimationState.SetAnimation(0, "att3", true);
                        GameManager.Instance.win = true;
                        bottomPanel.transform.DOLocalMoveY(-2500, 0.5f).SetEase(Ease.InBack).SetLink(bottomPanel.gameObject);
                        DelayedCall(1, () =>
                        {
                            popupManager.preComplete.Show();
                            SoundBase.Instance.StopMusic();
                        });
                        break;
                    }
                    case GameState.Tutorial:
                    {
                        StopHintAll();
                        break;
                    }
                    case GameState.Playing:
                    {
                        Hint();
                        if (!boostSetup)
                        {
                            boostSetup = true;
                            StartCoroutine(SetBoosts());
                        }
                        CheckAdjacentBonusItems();
                        break;
                    }
                    case GameState.PreWinAnimation:
                    {
                        if (levelNum > 3)
                        {
                            skipWin.SetActive(true);
                        }
                        preWinAnimation = StartCoroutine(PreWinAnimation());
                        break;
                    }
                    case GameState.Win:
                    {
                        #if PLAYFAB || GAMESPARKS
                        NetworkManager.dataManager.SetPlayerScore(levelNum, score.GetValue());
                        NetworkManager.dataManager.SetPlayerLevel(levelNum + 1);
                        NetworkManager.dataManager.SetStars(levelNum);
                        #elif EPSILON
                        NetworkManager.dataManager.DownloadPlayerData(); 
                        #endif

                        TinySauce.OnGameFinished(true, 1, levelNum);
                        popupManager.win.Show();
                        break;
                    }
                    case GameState.Prefailed:
                    {
                        characterAnimator.AnimationState.SetAnimation(0, "att7", true);
                        SoundBase.Instance.StopMusic();
                        popupManager.outOfMoves.Show();
                        break;
                    }
                    case GameState.GameOver:
                    {
                        TinySauce.OnGameFinished(false, 1, levelNum);
                        popupManager.lose.Show();
                        break;
                    }
                }
            }
        }
        
        public void Hint()
        {
            // StopHintAll();
            // CountdownHint();
        }
        
        private void CountdownHint()
        {
            if (_hintTween != null)
            {
                _hintTween.Kill();
            }
            if (GameState != GameState.Playing) return;
            _hintTween = DOVirtual.DelayedCall(hintDuration, () =>
            {
                if (matches.Count > 0)
                {
                    var match = matches.NextRandom();
                    match.items.ForEachY(i => i.Hint());
                }
            }).SetLink(gameObject);
        }
        
        public void StopHintAll()
        {
            // _hintTween?.Kill();
            // matches.ForEachY(i => i.items.ForEachY(j => j.StopHint()));
        }
        
        //Regenerate level if no matches
        private IEnumerator RegenLevel()
        {
            popupManager.noMatches.Show();
            yield return new WaitForSeconds(1);
            SoundBase.Instance.PlayOneShot(SoundBase.Instance.noMatch);
            var list = Field.Instance.items.Where(i => !(i is null) && i.CompareTag("Item") && i.colorComponent.Length > 0);
            foreach (var i in list)
            {
                i.SqueezeAnimation(() => i.colorComponent[0].RandomizeColor(Array.Empty<int>()), FinishDestroy, 0.2f);
            }
            SoundBase.Instance.PlayMusic(SoundBase.Instance.musicInGame);
            CheckAdjacentBonusItems();
            GameState = GameState.Playing;
        }
        //delayed call funtion
        public void DelayedCall(float sec, Action callback)
        {
            StartCoroutine(DelayedCallCour(sec, callback));
        }

        private IEnumerator DelayedCallCour(float sec, Action callback)
        {
            yield return new WaitForSeconds(sec);
            callback?.Invoke();
        }
        // trail prefab for win animation
        public GameObject winTrail;
        //skip win function
        public void SkipWin()
        {
            if(GameState == GameState.PreWinAnimation)
            {
                SkipWinAnimation();
            }
        }
        
        private void SkipWinAnimation()
        {
            if (preWinAnimation != null)
            {
                StopCoroutine(preWinAnimation);
                FinishDestroy();
                moves.SetValue(0);
                GameState = GameState.Win;
            }
        }

        //win animation, turning and exploding the items 
        private IEnumerator PreWinAnimation()
        {
            var moveLeft = moves.GetValue();
            var totalItem = 0;
            totalItem = moveLeft < 8 ? moveLeft : 8;
            var items = field.GetRandomItems(totalItem, true, true);
            for (var i = 0; i < items.Count; i++)
            {
                if (items?[i] == null) continue;
                var go = Instantiate(winTrail);
                go.transform.position = moves.transform.position;
                go.GetComponent<TrailEffect>().target = items[i];
                go.GetComponent<TrailEffect>().StartAnim(target =>
                {
                    moves.DecrementValue(1);
                    if (target != null && target.gameObject.activeSelf)
                    {
                        var itemTypeChanger = target.GetComponent<ItemTypeChanger>();
                        if (!(itemTypeChanger is null))
                        {
                            if(i % 2 == 0)
                                itemTypeChanger.SetRocket(true);
                            else
                                itemTypeChanger.SetBomb(true);
                        }
                    }
                });
                yield return new WaitForSeconds(0.3f);
            }

            moves.SetValue(0);
            yield return new WaitForSeconds(1f);

            var bombs = FindObjectsOfType<BonusItem>().Where(i => i.gameObject.activeSelf);
            foreach (var bomb in bombs)
            {
                bomb.ActivateBonus(false, null);
                FinishDestroy();
                yield return new WaitForSeconds(0.5f);
            }

            FinishDestroy();
            yield return new WaitWhile(() => Field.Instance.items.Any(i => !(i is null) && i.falling));
            GameState = GameState.Win;
        }
        //game over calling from settings by "Home" button
        public void SetGameover()
        {
            GameState = GameState.GameOver;
        }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else if (Instance != this)
                Destroy(gameObject);
            bonusMatch = Resources.Load<BonusMatchesSettings>("Settings/BonusMatchesSettings");
            gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
            levelNum = PlayerData.Instance.CurrentLevel;
            var testLevel = PlayerPrefs.GetInt("OpenLevelTest", 0);
            if (testLevel > 0)
            {
                levelNum = testLevel;
                PlayerData.Instance.CurrentLevel = levelNum;
                PlayerPrefs.SetInt("OpenLevelTest", 0);
                PlayerPrefs.Save();
            }
        }

        private void Start()
        {
            characterAnimator.AnimationState.Complete += (trackIndex) =>
            {
                characterAnimator.AnimationState.SetAnimation(0, "att2", true);
            };
            DebugSettings = Resources.Load<DebugSettings>("Settings/DebugSettings");
            Field.Instance.AI = DebugSettings.AI;
            popupManager = FindObjectOfType<PopupManager>();
            if (GameManager.Instance.restartedLevel > 0)
            {
                levelNum = GameManager.Instance.restartedLevel;
                GameManager.Instance.restartedLevel = 0;
            }
            bool dontLoadLevel = false;
#if UNITY_GAME_SIMULATION && SIMULATION_ENABLED
            dontLoadLevel = true;
#endif
            if(!dontLoadLevel)
                LoadLevel(levelNum);
        }

        private int LoopLevel(int curLevel)
        {
            if (curLevel <= 90)
            {
                return curLevel;
            }
            else
            {
                var loopStart = 40;
                var loopEnd = 90;
                
                var loopRange = loopEnd - loopStart + 1;
                var loopOffset = (curLevel - 91) % loopRange;
                return loopStart + loopOffset;
            }
        }

        public void LoadLevel(int num, int overrideColor = 0, int overrideMoves = 0)
        {
            level = Resources.Load<Level>("Levels/Level_" + LoopLevel(num));
            moves.SetValue(overrideMoves==0?level.moves:overrideMoves);
            maxColors = overrideColor==0? level.colors: overrideColor;
            field = FindObjectOfType<Field>();
            field.LoadLevel(level);
            CheckAdjacentBonusItems();
            OnLevelLoaded?.Invoke();
            #if PLAYFAB
            NetworkManager.dataManager.GetPlayerScore(num);
            #endif
            levelLoaded = true;
        }

        //put purchased boosts from the menu play
        private IEnumerator SetBoosts()
        {
            yield return new WaitUntil(() => blockInput == false);
            var items = field.GetRandomItems(10, true, true);
            var list = items.Where(i => !(i is null) && i.bonus == null/* && i.overlapItem == null */&& i.GetComponent<ItemTypeChanger>() != null).Select(i => i
            .GetComponent<ItemTypeChanger>())
                .Randomize().Take(GameManager.Instance.boostTypes.Count*2).ToArray();
            for (var index = 0; index < Mathf.Min(GameManager.Instance.boostTypes.Count, list.Length); index++)
            {
                var boostType = GameManager.Instance.boostTypes[index];
                if (boostType == BoostType.Rocket)
                    list[index].SetRocket(true);
                if (boostType == BoostType.Bomb)
                    list[index].SetBomb(true);
                if (boostType == BoostType.Disco) list[index].SetPinwheel(true);

                yield return new WaitForSeconds(0.2f);
            }

            GameManager.Instance.boostTypes.Clear();
            CheckAdjacentBonusItems();
        }
        //list of target GUI objects
        public List<TargetObject> targetObjects = new List<TargetObject>();
        //position of the latest touched item
        [HideInInspector] public Vector3 lastTouchPosition;
        //game settings reference
        [HideInInspector] public GameSettings gameSettings;
        //true if boost was placed on the field before start
        private bool boostSetup;
        private Coroutine preWinAnimation;
        public int moveAfterCounter;
        [FormerlySerializedAs("bonusAppearAnimate")]
        public bool blockFalling;
        public bool levelLoaded;
        private int failAttempts;
        public bool fallingAnimation;
        [HideInInspector] public bool blockInput;

        private void Update()
        {
#if UNITY_EDITOR
            
            if (Input.GetKeyDown(DebugSettings.Regen) && DebugSettings.enableShortcuts)
            {
                GameState = GameState.Regen;
            }

            if (Input.GetKeyDown(DebugSettings.Win) && DebugSettings.enableShortcuts)
            {
                GameState = GameState.PreWin;
            }

            if (Input.GetKeyDown(DebugSettings.Lose) && DebugSettings.enableShortcuts)
            {
                GameState = GameState.Prefailed;
            }

            if (Input.GetKeyDown(DebugSettings.Restart) && DebugSettings.enableShortcuts)
            {
                RestartLevel();
            }
            
            if (Input.GetKeyDown(DebugSettings.lastMove) && DebugSettings.enableShortcuts)
            {
                moves.SetValue(1);
            }
            
            if (gameState == GameState.Playing && Time.timeScale != 100)
                Time.timeScale = DebugSettings.TimeScaleItems;
            else if( Time.timeScale != 100)
                Time.timeScale = DebugSettings.TimeScaleUI;
#endif
        }

        //restart level
        public void RestartLevel()
        {
            if (GameManager.Instance.CheckLife())
            {
                GameManager.Instance.restartedLevel = levelNum;
                SceneManager.LoadScene("game");
            }
        }

        //update jelly target
        public void UpdateTargets()
        {
            targetObjects.ForEachY(i => i.UpdateTargetFromField());
        }
        /// <summary>
        /// Activate touching item
        /// </summary>
        /// <param name="itemMatching">selected item</param>
        public void ActivateItem(Item itemMatching, bool blockFalling = true)
        {
            Hint();
            OnItemTouched?.Invoke(itemMatching);
            lastTouchPosition = itemMatching.transform.position;
            if (GameManager.Instance.boostTypesGame.Any())
            {
                blockInput = true;
                var boost = GameManager.Instance.boostTypesGame.First(); 
                StopHintAll();
                BoostButton.ProceedBoost(boost, itemMatching, () => blockInput = false);
                GameManager.Instance.boostTypesGame.Clear();
            }
            else if (moves.GetValue() > 0)
                StartCoroutine(ActivateItemAndMatch(itemMatching, blockFalling));
        }

        /// <summary>
        /// Activate, match and explode animation loop
        /// </summary>
        /// <param name="itemMatching">touched item</param>
        /// <returns></returns>
        IEnumerator ActivateItemAndMatch(Item itemMatching, bool blockFall = true)
        {
            OnStartMove?.Invoke();
            fallingAnimation = true;
            blockFalling = blockFall;
            Item[] matchedItems = { };
            float animTime = 0.3f;
            if (itemMatching.matchable)
            {
                foreach (var matchese in matches)
                {
                    if (matchese.items.Any(i => i == itemMatching)) matchedItems = matchese.items;
                }

                if (matchedItems.Length > 0)
                {
                    blockInput = true;
                    characterAnimator.AnimationState.SetAnimation(0, "att5", false);
                    ShowScorePop(matchedItems.Sum(i => i.score), itemMatching.transform.position);
                    moveCounter++;
                    moves.DecrementValue(1);
                }
                else
                {
                    itemMatching.PlayWrongAnimation();
                }

                var itemMatchingBonusNum = itemMatching.bonusNum;
                foreach (var item in matchedItems)
                {
                    if (!item) continue;

                    if (itemMatchingBonusNum == 0)
                    {
                        item.DestroyItemStart(false,0, noEffect: false, effectName: "", destroyAround: true);
                    }
                    else
                    {
                        item.canCreateSpriteTarget = false;
                        item.transform.DOMove(itemMatching.transform.position, animTime).SetEase(Ease.InBack).SetLink(item.gameObject).OnComplete(
                            () =>
                            {
                                item.DestroyItemStart(false, 0,noEffect: true, "", true);
                                item.canCreateSpriteTarget = true;
                            });
                    }
                }

                if (itemMatchingBonusNum > 0 && itemMatchingBonusNum < bonusMatch.BonusMatches.Length)
                {
                    yield return new WaitForSeconds(animTime);
                    var prefabName = bonusMatch.BonusMatches.First(i => i.bonusNum == itemMatchingBonusNum).prefab?.name;
                    var item = Field.Instance.CreateItem(prefabName, itemMatching.index, itemMatching.pos);
                    if (item.bonus.type == BonusItemTypes.Disco) item.Color = itemMatching.Color;
                    blockFalling = false;
                }

                if (matchedItems.Length == 0) yield break;
            }
            else if (itemMatching.bonus)
            {
                moveCounter++;
                moves.DecrementValue(1);
                blockInput = true;
                bool finish = false;
                blockFalling = true;
                IsBonusItemActivating = true;
                itemMatching.bonus.ActivateBonus(true, () =>
                {
                    finish = true;
                });
                yield return new WaitUntil(() => finish);
                if(itemMatching.gameObject.activeSelf)
                    itemMatching.DestroyItemFinish();
            }
            else yield break;

            yield return new WaitForSeconds(destroyingBonusesList.Count * 0.1f);
            for (var index = 0; index < destroyingBonusesList.Count; index++)
            {
                var item = destroyingBonusesList[index];
                if (!item) continue;
                if (item.bonus && item.gameObject.activeSelf)
                {
                    yield return new WaitForSeconds(0.2f);
                    item.bonus.ActivateBonus(false, null);
                }
            }
            
            yield return new WaitWhile(() => destroyingBonusesList.Any(i=>i.gameObject.activeSelf));
            blockFalling = false;
            OnAfterMove?.Invoke();

            yield return new WaitForFixedUpdate();
            yield return new WaitWhile(()=> Field.Instance.items.Any(x => x?.falling??false));
            yield return new WaitWhile(() => GameObject.FindWithTag("AnimatedTarget") && !GameObject.FindWithTag("AnimatedTarget").gameObject.activeSelf);
            moveAfterCounter++;
            blockInput = false;
            IsBonusItemActivating = false;
            CheckAdjacentBonusItems();
            if(!blockFalling)
                FinishDestroy();
        }

        public void CheckAdjacentBonusItems()
        {
            var list = Field.Instance.items.Where(i =>i!=null && i.bonus && i.gameObject.activeSelf).ToList();
            foreach (var item in list)
            {
                item.bonus.comboHintEffect.SetActive(false);
            }
            foreach (var item1 in list)
            {
                foreach (var item2 in list)
                {
                    if (item1 == item2) 
                        continue; 
                    if ((Mathf.Abs(item1.pos.x - item2.pos.x) == 1 && item1.pos.y == item2.pos.y) || 
                        (Mathf.Abs(item1.pos.y - item2.pos.y) == 1 && item1.pos.x == item2.pos.x))
                    {
                        item1.bonus.comboHintEffect.SetActive(true);
                        item2.bonus.comboHintEffect.SetActive(true);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Show score animation
        /// </summary>
        /// <param name="score">score amount</param>
        /// <param name="transformPosition">score position</param>
        public void ShowScorePop(int score, Vector3 transformPosition)
        {
            SoundBase.Instance.PlayLimitSound(SoundBase.Instance.itemExplosion);
        }

        public void HighlightItems(bool highlight)
        {
            if (GameState == GameState.Tutorial)
            {
                return;
            }
            var sortingGroup = ObjectPooler.Instance.gameObject.GetComponent<SortingGroup>();
            if (sortingGroup)
            {
                sortingGroup.enabled = highlight;
            }
            
        }

        //Check win or lose conditions
        public void CheckMovesAndTargets()
        {
            var isPlayAnimation = targetObjects.Any(i => i.isPlayAnimation);
            if(isPlayAnimation) return;
            bool targetFinished = targetObjects.All(i => i.IsDone());
            if (GameState != GameState.Playing || ((GameObject.FindWithTag("AnimatedTarget") && !GameObject.FindWithTag("AnimatedTarget").gameObject.activeSelf) && !targetFinished) || fallingAnimation) return;
            if (targetFinished)
                GameState = GameState.PreWin;
            else if (moves.GetValue() <= 0)
            {
                if (gameSettings.failAttempts > failAttempts)
                {
                    failAttempts++;
                    GameState = GameState.Prefailed;
                }
                else GameState = GameState.GameOver;
            }
        }

        //Calling after explosion animation of touching
        public void FinishDestroy()
        {
            Field.Instance.FallAndGenerateItems();
            destroyingBonusesList.Clear();
            CheckAdjacentBonusItems();
            StopCoroutine(CheckNoMatches());
            StartCoroutine(CheckNoMatches());
        }

        IEnumerator CheckNoMatches()
        {
            yield return new WaitWhile(() => Field.Instance.items.Any(i => i != null && i.falling));
            if(matches.Count == 0 && !Field.Instance.items.Any(i => i != null && i.bonus) && gameState == GameState.Playing)
            {
                GameState = GameState.Regen;
            }
        }

        //Adding matches to array
        public void AddMatches()
        {
            var v = matches.SelectMany(i => i.items);
            if (!v.Any(i=>matchedSquares.Contains(i)))
            {
                matches.Add(new Matches {items = matchedSquares.ToArray()});
            }
        }

        /// <summary>
        /// Destroy sprite event for target counter
        /// </summary>
        /// <param name="sprite">exploded sprite</param>
        /// <param name="pos">position</param>
        /// <param name="item">destroyed item reference</param>
        /// <param name="callback"></param>
        public void DestroySpriteEvent(Sprite sprite, Vector2 pos, Item item, Action<bool> callback, bool isCreateSpriteTarget)
        {
            OnDestroySprite?.Invoke(sprite, pos, item, callback, isCreateSpriteTarget);
        }
        
        
        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                if (gameState == GameState.Win || gameState == GameState.PreWin || gameState == GameState.PreWinAnimation)
                {
                    return;
                }
                PlayerPrefs.SetInt("DropLevel", 1);
            }
            else
            {
                PlayerPrefs.SetInt("DropLevel", 0);
            }
        }

        void OnApplicationQuit()
        {
            if (gameState == GameState.Win || gameState == GameState.PreWin || gameState == GameState.PreWinAnimation)
            {
                return;
            }
            PlayerPrefs.SetInt("DropLevel", 1);
        }
    }

    [System.Serializable]
    public class Matches
    {
        public Item[] items;
    }

    public enum GameState
    {
        Prepare,
        Playing,
        GameOver,
        Win,
        Pause,
        Prefailed,
        PreWin,
        PreWinAnimation,
        Tutorial,
        Regen,
        PrepareTutorial,
        CameraAnimation,
        SwitchTutorial
    }
}